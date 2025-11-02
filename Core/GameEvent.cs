using System;
using System.Collections.Generic;

namespace AERengine.Core;

/// <summary>
/// Event system for communication between engine and addons
/// </summary>
public class GameEvent
{
    public string EventType { get; set; }
    public Dictionary<string, object> Data { get; set; }

    public GameEvent(string eventType)
    {
        EventType = eventType;
        Data = new Dictionary<string, object>();
    }
}

public class EventManager
{
    private Dictionary<string, List<Action<GameEvent>>> _eventHandlers = new();

    public void Subscribe(string eventType, Action<GameEvent> handler)
    {
        if (!_eventHandlers.ContainsKey(eventType))
        {
            _eventHandlers[eventType] = new List<Action<GameEvent>>();
        }
        _eventHandlers[eventType].Add(handler);
    }

    public void Unsubscribe(string eventType, Action<GameEvent> handler)
    {
        if (_eventHandlers.ContainsKey(eventType))
        {
            _eventHandlers[eventType].Remove(handler);
        }
    }

    public void Trigger(GameEvent gameEvent)
    {
        if (_eventHandlers.ContainsKey(gameEvent.EventType))
        {
            foreach (var handler in _eventHandlers[gameEvent.EventType])
            {
                handler?.Invoke(gameEvent);
            }
        }
    }
}
