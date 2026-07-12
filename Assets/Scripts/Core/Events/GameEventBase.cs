using System;
using System.Collections.Generic;
using UnityEngine;

namespace CarXStreet.Core.Events
{
    /// <summary>
    /// Base ScriptableObject event channel for decoupled communication (Observer pattern).
    /// </summary>
    public abstract class GameEventBase : ScriptableObject
    {
        readonly List<Action> _listeners = new();

        public void Raise()
        {
            for (var i = _listeners.Count - 1; i >= 0; i--)
            {
                _listeners[i]?.Invoke();
            }
        }

        public void RegisterListener(Action listener)
        {
            if (!_listeners.Contains(listener))
            {
                _listeners.Add(listener);
            }
        }

        public void UnregisterListener(Action listener) => _listeners.Remove(listener);
    }
}
