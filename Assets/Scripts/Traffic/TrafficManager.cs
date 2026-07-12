using CarXStreet.Core.DI;
using CarXStreet.Core.Interfaces;
using UnityEngine;

namespace CarXStreet.Traffic
{
    /// <summary>
    /// Top-level traffic system entry point for open world scenes.
    /// </summary>
    public sealed class TrafficManager : MonoBehaviour, IGameService, IInitializable
    {
        [SerializeField] Spawning.TrafficSpawner _spawner;
        [SerializeField] Spawning.TrafficDensityManager _densityManager;
        [SerializeField] World.TrafficDistrictTracker _districtTracker;
        [SerializeField] bool _enabledOnStart = true;

        public void Initialize()
        {
            ServiceLocator.Registry.Register<TrafficManager>(this);
            SetTrafficEnabled(_enabledOnStart);
        }

        void Awake() => Initialize();

        public void SetTrafficEnabled(bool enabled)
        {
            if (_spawner != null)
            {
                _spawner.enabled = enabled;
            }
        }

        public void BindPlayer(Transform playerTransform)
        {
            _spawner?.SetPlayerTransform(playerTransform);
            _densityManager?.SetPlayerTransform(playerTransform);
            _districtTracker?.SetPlayerTransform(playerTransform);
        }
    }
}
