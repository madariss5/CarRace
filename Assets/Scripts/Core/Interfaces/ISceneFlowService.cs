using System.Threading;
using System.Threading.Tasks;

namespace CarXStreet.Core.Interfaces
{
    /// <summary>
    /// Abstraction for scene loading via Addressables or build settings.
    /// </summary>
    public interface ISceneFlowService : IGameService
    {
        void LoadMainMenu();
        void LoadGarage();
        void LoadOpenWorld();
        void LoadRace(string raceId);
        void LoadTestScene();
        Task LoadSceneAsync(string sceneName, CancellationToken cancellationToken = default);
    }
}
