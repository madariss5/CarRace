using System.Threading;
using System.Threading.Tasks;

namespace CarXStreet.Core.Interfaces
{
    /// <summary>
    /// Implemented by systems that require an explicit initialization step at startup.
    /// </summary>
    public interface IInitializable
    {
        void Initialize();
    }

    /// <summary>
    /// Async variant for systems that load assets or perform I/O during startup.
    /// </summary>
    public interface IAsyncInitializable
    {
        Task InitializeAsync(CancellationToken cancellationToken = default);
    }
}
