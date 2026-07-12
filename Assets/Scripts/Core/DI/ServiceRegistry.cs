using System;
using System.Collections.Generic;

namespace CarXStreet.Core.DI
{
    /// <summary>
    /// Default in-project service registry. Optional DI — replace with a third-party container later.
    /// </summary>
    public sealed class ServiceRegistry : Interfaces.IServiceRegistry
    {
        readonly Dictionary<Type, object> _instances = new();
        readonly Dictionary<Type, Func<object>> _factories = new();

        public void Register<TService>(TService instance) where TService : class
        {
            if (instance == null)
            {
                throw new ArgumentNullException(nameof(instance));
            }

            _instances[typeof(TService)] = instance;
        }

        public void RegisterFactory<TService>(Func<TService> factory) where TService : class
        {
            if (factory == null)
            {
                throw new ArgumentNullException(nameof(factory));
            }

            _factories[typeof(TService)] = () => factory();
        }

        public TService Resolve<TService>() where TService : class
        {
            if (TryResolve<TService>(out var service))
            {
                return service;
            }

            throw new InvalidOperationException($"Service not registered: {typeof(TService).Name}");
        }

        public bool TryResolve<TService>(out TService service) where TService : class
        {
            var type = typeof(TService);

            if (_instances.TryGetValue(type, out var instance))
            {
                service = (TService)instance;
                return true;
            }

            if (_factories.TryGetValue(type, out var factory))
            {
                var created = (TService)factory();
                _instances[type] = created;
                service = created;
                return true;
            }

            service = null;
            return false;
        }

        public void Clear()
        {
            _instances.Clear();
            _factories.Clear();
        }
    }
}
