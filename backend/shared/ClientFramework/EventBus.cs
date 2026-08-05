using System;
using System.Collections.Concurrent;
using System.Collections.Generic;

namespace ProjectEclipse.ClientFramework
{
    /// <summary>
    /// Simple in-process typed event bus.
    /// Supports Publish, Subscribe and Unsubscribe via returned IDisposable.
    /// Thread-safe for typical usage.
    /// </summary>
    public class EventBus
    {
        private readonly ConcurrentDictionary<Type, List<Delegate>> _subscribers = new();

        public IDisposable Subscribe<T>(Action<T> handler)
        {
            var list = _subscribers.GetOrAdd(typeof(T), _ => new List<Delegate>());
            lock (list)
            {
                list.Add(handler);
            }

            return new Unsubscriber<T>(this, handler);
        }

        public void Publish<T>(T evt)
        {
            if (_subscribers.TryGetValue(typeof(T), out var list))
            {
                Delegate[] handlers;
                lock (list)
                {
                    handlers = list.ToArray();
                }

                foreach (var d in handlers)
                {
                    try
                    {
                        ((Action<T>)d).Invoke(evt);
                    }
                    catch
                    {
                        // Swallow exceptions - event handlers are isolated. Consider logging in a real runtime.
                    }
                }
            }
        }

        private void Unsubscribe<T>(Action<T> handler)
        {
            if (_subscribers.TryGetValue(typeof(T), out var list))
            {
                lock (list)
                {
                    list.Remove(handler);
                }
            }
        }

        private sealed class Unsubscriber<T> : IDisposable
        {
            private readonly EventBus _bus;
            private readonly Action<T> _handler;
            private bool _disposed;

            public Unsubscriber(EventBus bus, Action<T> handler)
            {
                _bus = bus;
                _handler = handler;
            }

            public void Dispose()
            {
                if (_disposed) return;
                _disposed = true;
                _bus.Unsubscribe(_handler);
            }
        }
    }
}
