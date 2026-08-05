using System;
using System.Collections.Concurrent;
using System.Collections.Generic;

namespace ProjectEclipse.ClientFramework.Analytics
{
    public interface IAnalyticsService
    {
        void EnqueueEvent(string eventName, Dictionary<string, object>? payload = null);
        void Flush();
        int QueueLength { get; }
    }

    public class LocalAnalyticsService : IAnalyticsService
    {
        private readonly ConcurrentQueue<(string, Dictionary<string, object>?)> _queue = new ConcurrentQueue<(string, Dictionary<string, object>?)>();

        public int QueueLength => _queue.Count;

        public void EnqueueEvent(string eventName, Dictionary<string, object>? payload = null)
        {
            _queue.Enqueue((eventName, payload));
        }

        public void Flush()
        {
            while (_queue.TryDequeue(out var _)) { }
        }
    }
}
