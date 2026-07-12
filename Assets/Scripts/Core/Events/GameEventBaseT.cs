using System;
using System.Collections.Generic;
using UnityEngine;

namespace CarXStreet.Core.Events
{
    /// <summary>
    /// Typed ScriptableObject event channel for payload-driven decoupling.
    /// </summary>
    public abstract class GameEventBase<T> : ScriptableObject
    {
        readonly List<Action<T>> _listeners = new();

        public void Raise(T payload)
        {
            for (var i = _listeners.Count - 1; i >= 0; i--)
            {
                _listeners[i]?.Invoke(payload);
            }
        }

        public void RegisterListener(Action<T> listener)
        {
            if (!_listeners.Contains(listener))
            {
                _listeners.Add(listener);
            }
        }

        public void UnregisterListener(Action<T> listener) => _listeners.Remove(listener);
    }
}
