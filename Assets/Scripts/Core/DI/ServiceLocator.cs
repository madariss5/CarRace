namespace CarXStreet.Core.DI
{
    /// <summary>
    /// Static access point for the active service registry. Populated by <see cref="Bootstrap.GameBootstrapper"/>.
    /// </summary>
    public static class ServiceLocator
    {
        static Interfaces.IServiceRegistry _registry;

        public static Interfaces.IServiceRegistry Registry
        {
            get => _registry ??= new ServiceRegistry();
            set => _registry = value;
        }

        public static void Reset() => _registry = null;

        public static TService Get<TService>() where TService : class => Registry.Resolve<TService>();

        public static bool TryGet<TService>(out TService service) where TService : class =>
            Registry.TryResolve(out service);
    }
}
