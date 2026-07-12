using System.Threading;
using System.Threading.Tasks;
using CarXStreet.Core.DI;
using CarXStreet.Core.Interfaces;
using CarXStreet.Utilities.Constants;
using UnityEngine;
using UnityEngine.AddressableAssets;
using UnityEngine.ResourceManagement.ResourceProviders;
using UnityEngine.SceneManagement;

namespace CarXStreet.Managers
{
    /// <summary>
    /// Centralized scene flow. Uses Addressables when available, falls back to build settings.
    /// </summary>
    public sealed class SceneFlowManager : MonoBehaviour, ISceneFlowService, IInitializable
    {
        [SerializeField] bool _registerOnAwake = true;

        public void Initialize()
        {
            if (_registerOnAwake)
            {
                ServiceLocator.Registry.Register<ISceneFlowService>(this);
            }
        }

        void Awake() => Initialize();

        public void LoadMainMenu() => _ = LoadSceneAsync(SceneNames.MainMenu);
        public void LoadGarage() => _ = LoadSceneAsync(SceneNames.Garage);
        public void LoadOpenWorld() => _ = LoadSceneAsync(SceneNames.OpenWorld);
        public void LoadTestScene() => _ = LoadSceneAsync(SceneNames.Test);

        public void LoadRace(string raceId)
        {
            var sceneName = raceId switch
            {
                "01" or "Race01" => SceneNames.Race01,
                "02" or "Race02" => SceneNames.Race02,
                _ => SceneNames.Race01
            };

            _ = LoadSceneAsync(sceneName);
        }

        public async Task LoadSceneAsync(string sceneName, CancellationToken cancellationToken = default)
        {
            if (string.IsNullOrWhiteSpace(sceneName))
            {
                Debug.LogError("[SceneFlow] Scene name is empty.");
                return;
            }

            var address = AddressableKeys.Scene(sceneName);
            if (AddressableSceneExists(address))
            {
                var handle = Addressables.LoadSceneAsync(address, LoadSceneMode.Single);
                while (!handle.IsDone)
                {
                    cancellationToken.ThrowIfCancellationRequested();
                    await Task.Yield();
                }

                return;
            }

            var asyncOp = SceneManager.LoadSceneAsync(sceneName, LoadSceneMode.Single);
            while (asyncOp != null && !asyncOp.isDone)
            {
                cancellationToken.ThrowIfCancellationRequested();
                await Task.Yield();
            }
        }

        static bool AddressableSceneExists(string key)
        {
            foreach (var locator in Addressables.ResourceLocators)
            {
                if (locator.Locate(key, typeof(SceneInstance), out _))
                {
                    return true;
                }
            }

            return false;
        }
    }
}
