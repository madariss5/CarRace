using System.Collections.Generic;
using CarXStreet.Core.DI;
using CarXStreet.Core.Interfaces;
using CarXStreet.Traffic.Data;
using CarXStreet.Traffic.Lanes;
using CarXStreet.Traffic.ScriptableObjects;
using CarXStreet.Traffic.Vehicles;
using UnityEngine;

namespace CarXStreet.Traffic.Spawning
{
    /// <summary>
    /// Spawns and despawns advanced pooled traffic around the player using lane networks.
    /// </summary>
    public sealed class TrafficSpawner : MonoBehaviour, IGameService, IInitializable
    {
        [SerializeField] TrafficSettings _settings;
        [SerializeField] TrafficDensityManager _densityManager;
        [SerializeField] TrafficVehiclePoolService _poolService;
        [SerializeField] Transform _playerTransform;
        [SerializeField] TrafficLaneNetwork[] _laneNetworks;

        readonly List<TrafficVehicleController> _active = new();
        float _spawnTimer;

        public IReadOnlyList<TrafficVehicleController> ActiveVehicles => _active;

        public void Initialize() => ServiceLocator.Registry.Register<TrafficSpawner>(this);

        void Awake() => Initialize();

        void Update()
        {
            if (_playerTransform == null || _settings == null || _densityManager == null || _poolService == null)
            {
                return;
            }

            DespawnDistant();
            _spawnTimer -= Time.deltaTime;
            if (_spawnTimer > 0f)
            {
                return;
            }

            _spawnTimer = _settings.SpawnInterval;
            if (_active.Count >= _densityManager.GetTargetVehicleCount())
            {
                return;
            }

            SpawnVehicle();
        }

        void SpawnVehicle()
        {
            var network = GetClosestNetwork();
            var lane = network?.GetRandomLane();
            if (lane == null || lane.WaypointCount < 2)
            {
                return;
            }

            var spawnIndex = Mathf.Clamp(1, 0, lane.WaypointCount - 1);
            var spawnPos = lane.GetPoint(spawnIndex);
            if (Vector3.Distance(spawnPos, _playerTransform.position) > _settings.SpawnRadius)
            {
                return;
            }

            var emergency = Random.value < _settings.EmergencyVehicleRatio;
            var definition = PickDefinition(emergency);
            if (definition == null)
            {
                return;
            }

            var vehicle = _poolService.Spawn(definition);
            if (vehicle == null)
            {
                return;
            }

            var forward = lane.GetForwardAt(spawnIndex);
            vehicle.transform.SetPositionAndRotation(spawnPos, Quaternion.LookRotation(forward, Vector3.up));
            vehicle.Initialize(lane, _settings, definition, emergency, _playerTransform);

            if (vehicle is EmergencyVehicleController emergencyVehicle)
            {
                emergencyVehicle.ActivateSiren(emergency);
            }

            _active.Add(vehicle);
        }

        TrafficVehicleDefinition PickDefinition(bool emergency)
        {
            var table = _settings.SpawnTable;
            if (emergency && table != null)
            {
                var emergencyDef = table.FindByType(TrafficVehicleType.Emergency)
                    ?? table.FindByType(TrafficVehicleType.Police);
                if (emergencyDef != null)
                {
                    return emergencyDef;
                }
            }

            if (table != null)
            {
                return table.PickRandom();
            }

            return null;
        }

        void DespawnDistant()
        {
            for (var i = _active.Count - 1; i >= 0; i--)
            {
                var vehicle = _active[i];
                if (vehicle == null)
                {
                    _active.RemoveAt(i);
                    continue;
                }

                if (Vector3.Distance(vehicle.transform.position, _playerTransform.position) > _settings.DespawnRadius)
                {
                    _poolService.Despawn(vehicle);
                    _active.RemoveAt(i);
                }
            }
        }

        TrafficLaneNetwork GetClosestNetwork()
        {
            if (_laneNetworks == null || _laneNetworks.Length == 0)
            {
                return null;
            }

            TrafficLaneNetwork best = null;
            var bestDist = float.MaxValue;
            foreach (var network in _laneNetworks)
            {
                if (network == null)
                {
                    continue;
                }

                var dist = Vector3.SqrMagnitude(network.transform.position - _playerTransform.position);
                if (dist < bestDist)
                {
                    bestDist = dist;
                    best = network;
                }
            }

            return best;
        }

        public void SetPlayerTransform(Transform player) => _playerTransform = player;
    }
}
