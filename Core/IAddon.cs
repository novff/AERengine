using System;

namespace AERengine.Core;

/// <summary>
/// Interface that all addons must implement
/// </summary>
public interface IAddon
{
    /// <summary>
    /// Unique identifier for the addon
    /// </summary>
    string Id { get; }
    
    /// <summary>
    /// Display name of the addon
    /// </summary>
    string Name { get; }
    
    /// <summary>
    /// Version of the addon
    /// </summary>
    string Version { get; }
    
    /// <summary>
    /// Called when the addon is loaded
    /// </summary>
    void OnLoad(Engine engine);
    
    /// <summary>
    /// Called every frame
    /// </summary>
    void OnUpdate(float deltaTime);
    
    /// <summary>
    /// Called when the addon is unloaded
    /// </summary>
    void OnUnload();
}
