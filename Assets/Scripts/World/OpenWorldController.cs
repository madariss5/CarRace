using CarXStreet.Core.DI;
using CarXStreet.Core.Interfaces;
using CarXStreet.Managers;
using CarXStreet.World.Environment;
using CarXStreet.World.Player;
using CarXStreet.World.Streaming;
using CarXStreet.World.Travel;
using UnityEngine;

namespace CarXStreet.World
{
    /// <summary>
    /// Open world scene orchestrator. Wires streaming, weather, respawn, fast travel, and game state.
    /// </summary>
    public sealed class OpenWorldController : MonoBehaviour, IInitializable
    {
        [Header("Configuration")]
        [SerializeField] ScriptableObjects.WorldMapDefinition _worldMap;

        [Header("Services")]
        [SerializeField] WorldStreamingService _streamingService;
        [SerializeField] DayNightCycleController _dayNightCycle;
        [SerializeField] WeatherController _weatherController;
        [SerializeField] FastTravelService _fastTravelService;
        [SerializeField] RespawnService _respawnService;
        [SerializeField] GameStateMachine _gameStateMachine;

        [Header("Player")]
        [SerializeField] Transform _playerSpawnPoint;
        [SerializeField] Transform _playerTransform;

        public void Initialize()
        {
            _gameStateMachine?.SetState(GameState.OpenWorld);

            if (_playerTransform == null && _playerSpawnPoint != null)
            {
                _playerTransform = _playerSpawnPoint;
            }

            BindPlayerToServices(_playerTransform);
            ServiceLocator.Registry.Register<OpenWorldController>(this);
        }

        void Awake() => Initialize();

        public void RegisterPlayer(Transform playerTransform)
        {
            _playerTransform = playerTransform;
            BindPlayerToServices(playerTransform);
        }

        void BindPlayerToServices(Transform player)
        {
            _streamingService?.SetPlayerTransform(player);
            _fastTravelService?.SetPlayerTransform(player);
            _respawnService?.SetPlayerTransform(player);
        }

        public Vector3 GetSpawnPosition()
        {
            if (_playerSpawnPoint != null)
            {
                return _playerSpawnPoint.position;
            }

            return _worldMap != null
                ? _worldMap.DefaultOpenWorldSpawnPosition
                : Vector3.zero;
        }
    }
}
