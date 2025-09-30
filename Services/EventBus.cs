using System;
using System.Collections.Concurrent;
using System.Collections.Generic;

namespace NewsFeed.Services
{
    public interface IEvent { }

    public interface IEventHandler<TEvent> where TEvent : IEvent
    {
        void Handle(TEvent @event);
    }

    public class EventBus
    {
        private readonly ConcurrentDictionary<Type, List<object>> _handlers = new();

        public void Subscribe<TEvent>(IEventHandler<TEvent> handler) where TEvent : IEvent
        {
            var handlers = _handlers.GetOrAdd(typeof(TEvent), _ => new List<object>());
            handlers.Add(handler);
        }

        public void Publish<TEvent>(TEvent @event) where TEvent : IEvent
        {
            if (_handlers.TryGetValue(typeof(TEvent), out var handlers))
            {
                foreach (var handler in handlers)
                {
                    ((IEventHandler<TEvent>)handler).Handle(@event);
                }
            }
        }
    }
}