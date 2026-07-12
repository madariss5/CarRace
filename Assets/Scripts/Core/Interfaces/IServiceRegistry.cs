using System;

namespace CarXStreet.Core.Interfaces
{
    /// <summary>
    /// Lightweight service registry abstraction. Swap implementation for VContainer, Zenject, etc.
    /// </summary>
    public interface IServiceRegistry
    {
        void Register<TService>(TService instance) where TService : class;
        void RegisterFactory<TService>(Func<TService> factory) where TService : class;
        TService Resolve<TService>() where TService : class;
        bool TryResolve<TService>(out TService service) where TService : class;
        void Clear();
    }
}
