using System;
using System.Collections.Generic;
using OpenTK.Windowing.GraphicsLibraryFramework;

namespace AERengine.Input;

/// <summary>
/// Manages keyboard and mouse input
/// </summary>
public class InputManager
{
    private HashSet<Keys> _keysPressed = new();
    private HashSet<Keys> _keysDown = new();
    private HashSet<int> _mouseButtonsPressed = new();
    private HashSet<int> _mouseButtonsDown = new();
    
    public float MouseX { get; private set; }
    public float MouseY { get; private set; }
    public float MouseDeltaX { get; private set; }
    public float MouseDeltaY { get; private set; }

    public void Update()
    {
        _keysPressed.Clear();
        _mouseButtonsPressed.Clear();
        MouseDeltaX = 0;
        MouseDeltaY = 0;
    }

    public void OnKeyDown(Keys key)
    {
        if (!_keysDown.Contains(key))
        {
            _keysPressed.Add(key);
            _keysDown.Add(key);
        }
    }

    public void OnKeyUp(Keys key)
    {
        _keysDown.Remove(key);
    }

    public void OnMouseMove(float x, float y, float deltaX, float deltaY)
    {
        MouseX = x;
        MouseY = y;
        MouseDeltaX = deltaX;
        MouseDeltaY = deltaY;
    }

    public void OnMouseButtonDown(int button)
    {
        if (!_mouseButtonsDown.Contains(button))
        {
            _mouseButtonsPressed.Add(button);
            _mouseButtonsDown.Add(button);
        }
    }

    public void OnMouseButtonUp(int button)
    {
        _mouseButtonsDown.Remove(button);
    }

    public bool IsKeyPressed(Keys key) => _keysPressed.Contains(key);
    public bool IsKeyDown(Keys key) => _keysDown.Contains(key);
    public bool IsMouseButtonPressed(int button) => _mouseButtonsPressed.Contains(button);
    public bool IsMouseButtonDown(int button) => _mouseButtonsDown.Contains(button);
}
