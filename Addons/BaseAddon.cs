using System;
using AERengine.Core;

namespace AERengine.Addons;

/// <summary>
/// Base class for addons providing common functionality
/// </summary>
public abstract class BaseAddon : IAddon
{
    public abstract string Id { get; }
    public abstract string Name { get; }
    public abstract string Version { get; }

    protected Engine? Engine { get; private set; }

    public virtual void OnLoad(Engine engine)
    {
        Engine = engine;
        Console.WriteLine($"[{Name}] Addon loaded");
    }

    public virtual void OnUpdate(float deltaTime)
    {
        // Override in derived classes if needed
    }

    public virtual void OnUnload()
    {
        Console.WriteLine($"[{Name}] Addon unloaded");
    }

    protected void SubscribeToEvent(string eventType, Action<GameEvent> handler)
    {
        Engine?.Events.Subscribe(eventType, handler);
    }

    protected void TriggerEvent(GameEvent gameEvent)
    {
        Engine?.Events.Trigger(gameEvent);
    }
}
