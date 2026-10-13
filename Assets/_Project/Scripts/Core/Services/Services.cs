using System;
using System.Collections.Generic;
using UnityEngine;

namespace Recreo.Core
{
    /// Registry for long-lived services. Only Installers should call Get.
    public static class Services
    {
        static readonly Dictionary<Type, object> registry = new();

        public static void Register<T>(T service) where T : class => registry[typeof(T)] = service;

        public static T Get<T>() where T : class =>
            registry.TryGetValue(typeof(T), out var service)
                ? (T)service
                : throw new InvalidOperationException(
                    $"{typeof(T).Name} is not registered. Is Resources/Systems.prefab set up?");

        public static bool TryGet<T>(out T service) where T : class
        {
            var found = registry.TryGetValue(typeof(T), out var value);
            service = found ? (T)value : null;
            return found;
        }

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
        static void Reset() => registry.Clear();
    }
}
