using System;
using System.Collections.Generic;

namespace CouchDuck.Core
{
    /// <summary>How features hear about the game without knowing each other. Delivery is immediate, in subscription order.</summary>
    public sealed class EventBus
    {
        readonly Dictionary<Type, Delegate> listeners = new Dictionary<Type, Delegate>();

        public void Subscribe<T>(Action<T> listener) where T : struct
        {
            listeners.TryGetValue(typeof(T), out var current);
            listeners[typeof(T)] = Delegate.Combine(current, listener);
        }

        public void Unsubscribe<T>(Action<T> listener) where T : struct
        {
            if (listeners.TryGetValue(typeof(T), out var current))
                listeners[typeof(T)] = Delegate.Remove(current, listener);
        }

        internal void Publish<T>(T happened) where T : struct
        {
            if (listeners.TryGetValue(typeof(T), out var current)) ((Action<T>)current)?.Invoke(happened);
        }
    }
}
