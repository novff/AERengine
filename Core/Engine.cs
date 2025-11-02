using System;
using System.Diagnostics;
using AERengine.Voxel;
using AERengine.Rendering;
using AERengine.Input;
using AERengine.Addons;

namespace AERengine.Core;

/// <summary>
/// Main engine class that manages the game loop and all subsystems
/// </summary>
public class Engine
{
    public VoxelWorld World { get; private set; }
    public VulkanRenderer Renderer { get; private set; }
    public InputManager Input { get; private set; }
    public EventManager Events { get; private set; }
    public AddonManager AddonManager { get; private set; }
    
    private bool _isRunning;
    private Stopwatch _stopwatch;
    private float _deltaTime;

    public Engine()
    {
        Events = new EventManager();
        Input = new InputManager();
        AddonManager = new AddonManager(this);
    }

    public void Initialize(int width, int height, string title)
    {
        Console.WriteLine("Initializing AERengine Voxel Game...");
        
        // Initialize renderer
        Renderer = new VulkanRenderer(width, height, title);
        Renderer.Initialize();
        
        // Initialize world
        World = new VoxelWorld(Events);
        World.Initialize();
        
        // Load addons
        AddonManager.LoadAddons("./Addons");
        
        Console.WriteLine("Engine initialized successfully!");
    }

    public void Run()
    {
        _isRunning = true;
        _stopwatch = Stopwatch.StartNew();
        float lastTime = 0;

        while (_isRunning && !Renderer.ShouldClose())
        {
            float currentTime = (float)_stopwatch.Elapsed.TotalSeconds;
            _deltaTime = currentTime - lastTime;
            lastTime = currentTime;

            Update(_deltaTime);
            Render();
        }

        Shutdown();
    }

    private void Update(float deltaTime)
    {
        // Update input
        Input.Update();
        
        // Check for exit
        if (Input.IsKeyPressed(OpenTK.Windowing.GraphicsLibraryFramework.Keys.Escape))
        {
            _isRunning = false;
        }

        // Update camera
        Renderer.Camera.Update(deltaTime, Input);
        
        // Update world
        World.Update(deltaTime, Renderer.Camera);
        
        // Update addons
        AddonManager.UpdateAddons(deltaTime);
        
        // Handle voxel destruction/placement
        if (Input.IsMouseButtonPressed(0)) // Left click - destroy
        {
            var ray = Renderer.Camera.GetRay();
            World.DestroyVoxel(ray);
        }
        else if (Input.IsMouseButtonPressed(1)) // Right click - place
        {
            var ray = Renderer.Camera.GetRay();
            World.PlaceVoxel(ray, BlockType.Stone);
        }
    }

    private void Render()
    {
        Renderer.BeginFrame();
        Renderer.RenderWorld(World);
        Renderer.EndFrame();
    }

    private void Shutdown()
    {
        Console.WriteLine("Shutting down engine...");
        AddonManager.UnloadAddons();
        Renderer.Cleanup();
    }
}
