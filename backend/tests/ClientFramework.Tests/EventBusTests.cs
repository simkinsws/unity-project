using System;
using Xunit;
using ProjectEclipse.ClientFramework;

namespace ProjectEclipse.ClientFramework.Tests
{
    public class EventBusTests
    {
        [Fact]
        public void SubscribeAndPublishInvokesHandler()
        {
            var bus = new EventBus();
            var called = false;
            using var sub = bus.Subscribe<string>(s => { if (s == "hello") called = true; });

            bus.Publish("hello");

            Assert.True(called);
        }

        [Fact]
        public void UnsubscribePreventsHandler()
        {
            var bus = new EventBus();
            var called = 0;
            var sub = bus.Subscribe<int>(i => { called++; });
            bus.Publish(1);
            Assert.Equal(1, called);
            sub.Dispose();
            bus.Publish(2);
            Assert.Equal(1, called);
        }
    }
}
