using System;
using System.Numerics;
using AERengine.Voxel;
using OpenTK.Windowing.Desktop;
using OpenTK.Windowing.Common;
using OpenTK.Graphics.OpenGL;

namespace AERengine.Rendering;

/// <summary>
/// Simplified renderer using OpenGL (Vulkan integration would be more complex)
/// This provides a working foundation that can be extended to Vulkan
/// </summary>
public class VulkanRenderer
{
    private GameWindow _window;
    private int _width;
    private int _height;
    private string _title;
    
    public Camera Camera { get; private set; }
    
    private int _shaderProgram;
    private int _vao;
    private int _vbo;
    private int _ebo;

    public VulkanRenderer(int width, int height, string title)
    {
        _width = width;
        _height = height;
        _title = title;
        Camera = new Camera(new Vector3(0, 10, 0));
    }

    public void Initialize()
    {
        Console.WriteLine("Initializing renderer...");
        
        var gws = GameWindowSettings.Default;
        gws.RenderFrequency = 60;
        gws.UpdateFrequency = 60;

        var nws = NativeWindowSettings.Default;
        nws.Size = new OpenTK.Mathematics.Vector2i(_width, _height);
        nws.Title = _title;
        nws.API = ContextAPI.OpenGL;
        nws.APIVersion = new Version(4, 6);

        _window = new GameWindow(gws, nws);
        _window.Load += OnLoad;
        _window.RenderFrame += OnRenderFrame;
        
        Console.WriteLine("Renderer initialized!");
    }

    private void OnLoad()
    {
        GL.ClearColor(0.53f, 0.81f, 0.92f, 1.0f); // Sky blue
        GL.Enable(EnableCap.DepthTest);
        GL.Enable(EnableCap.CullFace);
        
        // Create shader program
        string vertexShaderSource = @"
            #version 460 core
            layout (location = 0) in vec3 aPosition;
            layout (location = 1) in vec3 aColor;
            
            out vec3 FragColor;
            
            uniform mat4 model;
            uniform mat4 view;
            uniform mat4 projection;
            
            void main()
            {
                gl_Position = projection * view * model * vec4(aPosition, 1.0);
                FragColor = aColor;
            }
        ";

        string fragmentShaderSource = @"
            #version 460 core
            in vec3 FragColor;
            out vec4 FragColorOut;
            
            void main()
            {
                FragColorOut = vec4(FragColor, 1.0);
            }
        ";

        int vertexShader = GL.CreateShader(ShaderType.VertexShader);
        GL.ShaderSource(vertexShader, vertexShaderSource);
        GL.CompileShader(vertexShader);

        int fragmentShader = GL.CreateShader(ShaderType.FragmentShader);
        GL.ShaderSource(fragmentShader, fragmentShaderSource);
        GL.CompileShader(fragmentShader);

        _shaderProgram = GL.CreateProgram();
        GL.AttachShader(_shaderProgram, vertexShader);
        GL.AttachShader(_shaderProgram, fragmentShader);
        GL.LinkProgram(_shaderProgram);

        GL.DeleteShader(vertexShader);
        GL.DeleteShader(fragmentShader);

        // Create VAO, VBO, EBO
        _vao = GL.GenVertexArray();
        _vbo = GL.GenBuffer();
        _ebo = GL.GenBuffer();
    }

    private void OnRenderFrame(FrameEventArgs args)
    {
        // This will be called by the engine's render loop
    }

    public void BeginFrame()
    {
        GL.Clear(ClearBufferMask.ColorBufferBit | ClearBufferMask.DepthBufferBit);
        GL.UseProgram(_shaderProgram);
    }

    public void RenderWorld(VoxelWorld world)
    {
        Matrix4x4 view = Camera.GetViewMatrix();
        Matrix4x4 projection = Camera.GetProjectionMatrix((float)_width / _height);
        Matrix4x4 model = Matrix4x4.Identity;

        // Set uniforms
        int modelLoc = GL.GetUniformLocation(_shaderProgram, "model");
        int viewLoc = GL.GetUniformLocation(_shaderProgram, "view");
        int projLoc = GL.GetUniformLocation(_shaderProgram, "projection");

        unsafe
        {
            GL.UniformMatrix4(modelLoc, 1, false, (float*)&model);
            GL.UniformMatrix4(viewLoc, 1, false, (float*)&view);
            GL.UniformMatrix4(projLoc, 1, false, (float*)&projection);
        }

        // Render all chunks
        foreach (var chunk in world.GetChunkManager().GetAllChunks())
        {
            float[] vertices = chunk.GetVertices();
            uint[] indices = chunk.GetIndices();

            if (vertices.Length == 0) continue;

            GL.BindVertexArray(_vao);

            GL.BindBuffer(BufferTarget.ArrayBuffer, _vbo);
            GL.BufferData(BufferTarget.ArrayBuffer, vertices.Length * sizeof(float), 
                vertices, BufferUsageHint.DynamicDraw);

            GL.BindBuffer(BufferTarget.ElementArrayBuffer, _ebo);
            GL.BufferData(BufferTarget.ElementArrayBuffer, indices.Length * sizeof(uint), 
                indices, BufferUsageHint.DynamicDraw);

            // Position attribute
            GL.VertexAttribPointer(0, 3, VertexAttribPointerType.Float, false, 6 * sizeof(float), 0);
            GL.EnableVertexAttribArray(0);

            // Color attribute
            GL.VertexAttribPointer(1, 3, VertexAttribPointerType.Float, false, 6 * sizeof(float), 3 * sizeof(float));
            GL.EnableVertexAttribArray(1);

            GL.DrawElements(PrimitiveType.Triangles, indices.Length, DrawElementsType.UnsignedInt, 0);
        }
    }

    public void EndFrame()
    {
        _window.SwapBuffers();
        _window.ProcessEvents();
    }

    public bool ShouldClose()
    {
        return _window.IsExiting;
    }

    public void Cleanup()
    {
        GL.DeleteVertexArray(_vao);
        GL.DeleteBuffer(_vbo);
        GL.DeleteBuffer(_ebo);
        GL.DeleteProgram(_shaderProgram);
        _window.Close();
    }
}
