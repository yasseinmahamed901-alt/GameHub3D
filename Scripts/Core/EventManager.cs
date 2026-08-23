using UnityEngine;
using System;
using System.Collections.Generic;

/// <summary>
/// Global event manager for game events
/// </summary>
public class EventManager : MonoBehaviour
{
    private static EventManager _instance;
    public static EventManager Instance
    {
        get
        {
            if (_instance == null)
            {
                _instance = FindObjectOfType<EventManager>();
                if (_instance == null)
                {
                    GameObject go = new GameObject("EventManager");
                    _instance = go.AddComponent<EventManager>();
                }
            }
            return _instance;
        }
    }

    // Event dictionary
    private Dictionary<string, Action> _events = new Dictionary<string, Action>();
    private Dictionary<string, Delegate> _genericEvents = new Dictionary<string, Delegate>();

    private void Awake()
    {
        if (_instance != null && _instance != this)
        {
            Destroy(gameObject);
            return;
        }

        _instance = this;
        DontDestroyOnLoad(gameObject);
    }

    /// <summary>
    /// Subscribe to an event (no parameters)
    /// </summary>
    public void Subscribe(string eventName, Action callback)
    {
        if (!_events.ContainsKey(eventName))
        {
            _events[eventName] = null;
        }

        _events[eventName] += callback;
        Debug.Log($"[EventManager] Subscribed to event: {eventName}");
    }

    /// <summary>
    /// Unsubscribe from an event (no parameters)
    /// </summary>
    public void Unsubscribe(string eventName, Action callback)
    {
        if (_events.ContainsKey(eventName))
        {
            _events[eventName] -= callback;
            Debug.Log($"[EventManager] Unsubscribed from event: {eventName}");
        }
    }

    /// <summary>
    /// Publish an event (no parameters)
    /// </summary>
    public void Publish(string eventName)
    {
        if (_events.ContainsKey(eventName))
        {
            _events[eventName]?.Invoke();
        }
    }

    /// <summary>
    /// Subscribe to an event with parameters
    /// </summary>
    public void Subscribe<T>(string eventName, Action<T> callback)
    {
        if (!_genericEvents.ContainsKey(eventName))
        {
            _genericEvents[eventName] = null;
        }

        _genericEvents[eventName] = (Action<T>)_genericEvents[eventName] + callback;
        Debug.Log($"[EventManager] Subscribed to generic event: {eventName}");
    }

    /// <summary>
    /// Publish an event with parameters
    /// </summary>
    public void Publish<T>(string eventName, T parameter)
    {
        if (_genericEvents.ContainsKey(eventName))
        {
            ((Action<T>)_genericEvents[eventName])?.Invoke(parameter);
        }
    }
}
