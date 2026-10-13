using System;
using System.Collections.Generic;
using UnityEngine;

namespace Recreo.Core
{
    /// Publish/subscribe for events that cross feature boundaries.
    /// Usage: EventBus<LevelCompleted>.Publish(new LevelCompleted(...));
    public static class EventBus<T> where T : struct
    {
        static Action<T> handlers;

        static EventBus() => EventBusRegistry.Register(() => handlers = null);

        public static void Subscribe(Action<T> handler) => handlers += handler;
        public static void Unsubscribe(Action<T> handler) => handlers -= handler;
        public static void Publish(T evt) => handlers?.Invoke(evt);
    }

    static class EventBusRegistry
    {
        static readonly List<Action> clearers = new();

        public static void Register(Action clear) => clearers.Add(clear);

        // Drops stale subscribers when entering Play Mode with domain reload disabled.
        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
        static void ClearAll()
        {
            foreach (var clear in clearers) clear();
        }
    }
}
