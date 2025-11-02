using System;
using System.Numerics;
using AERengine.Input;
using AERengine.Voxel;
using OpenTK.Windowing.GraphicsLibraryFramework;

namespace AERengine.Rendering;

/// <summary>
/// First-person camera for voxel game
/// </summary>
public class Camera
{
    public Vector3 Position { get; set; }
    public Vector3 Front { get; private set; }
    public Vector3 Up { get; private set; }
    public Vector3 Right { get; private set; }
    
    private float _yaw = -90.0f;
    private float _pitch = 0.0f;
    private float _moveSpeed = 5.0f;
    private float _mouseSensitivity = 0.1f;
    private bool _firstMouse = true;

    public Camera(Vector3 position)
    {
        Position = position;
        Up = Vector3.UnitY;
        UpdateVectors();
    }

    public void Update(float deltaTime, InputManager input)
    {
        // Mouse look
        if (input.MouseDeltaX != 0 || input.MouseDeltaY != 0)
        {
            _yaw += input.MouseDeltaX * _mouseSensitivity;
            _pitch -= input.MouseDeltaY * _mouseSensitivity;

            if (_pitch > 89.0f) _pitch = 89.0f;
            if (_pitch < -89.0f) _pitch = -89.0f;

            UpdateVectors();
        }

        // Movement
        float velocity = _moveSpeed * deltaTime;
        
        if (input.IsKeyDown(Keys.W))
            Position += Front * velocity;
        if (input.IsKeyDown(Keys.S))
            Position -= Front * velocity;
        if (input.IsKeyDown(Keys.A))
            Position -= Right * velocity;
        if (input.IsKeyDown(Keys.D))
            Position += Right * velocity;
        if (input.IsKeyDown(Keys.Space))
            Position += Up * velocity;
        if (input.IsKeyDown(Keys.LeftShift))
            Position -= Up * velocity;
    }

    private void UpdateVectors()
    {
        Vector3 front;
        front.X = MathF.Cos(ToRadians(_yaw)) * MathF.Cos(ToRadians(_pitch));
        front.Y = MathF.Sin(ToRadians(_pitch));
        front.Z = MathF.Sin(ToRadians(_yaw)) * MathF.Cos(ToRadians(_pitch));
        Front = Vector3.Normalize(front);
        
        Right = Vector3.Normalize(Vector3.Cross(Front, Vector3.UnitY));
        Up = Vector3.Normalize(Vector3.Cross(Right, Front));
    }

    public Matrix4x4 GetViewMatrix()
    {
        return Matrix4x4.CreateLookAt(Position, Position + Front, Up);
    }

    public Matrix4x4 GetProjectionMatrix(float aspectRatio)
    {
        return Matrix4x4.CreatePerspectiveFieldOfView(
            ToRadians(45.0f), aspectRatio, 0.1f, 1000.0f);
    }

    public Ray GetRay()
    {
        return new Ray(Position, Front);
    }

    private float ToRadians(float degrees) => degrees * MathF.PI / 180.0f;
}
