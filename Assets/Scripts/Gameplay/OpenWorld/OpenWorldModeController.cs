using CarXStreet.Cars.Interfaces;
using CarXStreet.Core.DI;
using CarXStreet.Core.Interfaces;
using CarXStreet.Managers;
using CarXStreet.Police;
using CarXStreet.Racing;
using CarXStreet.Traffic;
using CarXStreet.World;
using CarXStreet.World.Player;
using CarXStreet.World.Streaming;
using CarXStreet.World.Travel;
using UnityEngine;

namespace CarXStreet.Gameplay.OpenWorld
{
    /// <summary>
    /// Binds all open-world subsystems when the player enters free roam from garage or races.
    /// </summary>
    public sealed class OpenWorldModeController : MonoBehaviour
    {
        [Header("World")]
        [SerializeField] OpenWorldController _openWorldController;
        [SerializeField] WorldStreamingService _streamingService;

        [Header("Traffic")]
        [SerializeField] TrafficManager _trafficManager;

        [Header("Police")]
        [SerializeField] WantedSystem _wantedSystem;
        [SerializeField] PoliceDispatchService _policeDispatch;
        [SerializeField] OffenseDetector _offenseDetector;

        [Header("Racing")]
        [SerializeField] RaceManager _raceManager;

        [Header("Map")]
        [SerializeField] MonoBehaviour _minimap;
        [SerializeField] MonoBehaviour _gps;

        [Header("Player Services")]
        [SerializeField] RespawnService _respawnService;
        [SerializeField] FastTravelService _fastTravelService;
        [SerializeField] GameStateMachine _gameStateMachine;

        public void BindPlayer(Transform playerTransform)
        {
            _openWorldController?.RegisterPlayer(playerTransform);
            _streamingService?.SetPlayerTransform(playerTransform);
            _trafficManager?.BindPlayer(playerTransform);
            _wantedSystem?.SetPlayerTransform(playerTransform);
            _policeDispatch?.SetPlayerTransform(playerTransform);
            _respawnService?.SetPlayerTransform(playerTransform);
            _fastTravelService?.SetPlayerTransform(playerTransform);
            BindPlayerTransformReceiver(_minimap, playerTransform);
            BindPlayerTransformReceiver(_gps, playerTransform);
            _gameStateMachine?.SetState(GameState.OpenWorld);

            if (playerTransform == null)
            {
                return;
            }

            var detector = _offenseDetector;
            if (detector == null)
            {
                detector = playerTransform.GetComponent<OffenseDetector>();
                if (detector == null)
                {
                    detector = playerTransform.gameObject.AddComponent<OffenseDetector>();
                }
            }

            foreach (var component in playerTransform.GetComponents<MonoBehaviour>())
            {
                if (component is IVehicleController)
                {
                    detector.Configure(component, _wantedSystem);
                    break;
                }
            }
        }

        static void BindPlayerTransformReceiver(MonoBehaviour component, Transform playerTransform)
        {
            if (component is IPlayerTransformReceiver receiver)
            {
                receiver.SetPlayerTransform(playerTransform);
            }
        }
    }
}
