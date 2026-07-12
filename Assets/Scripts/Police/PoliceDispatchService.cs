using CarXStreet.AI.Police;
using CarXStreet.Core.DI;
using CarXStreet.Core.Interfaces;
using CarXStreet.Traffic.Data;
using CarXStreet.Traffic.ScriptableObjects;
using CarXStreet.Traffic.Spawning;
using CarXStreet.Traffic.Vehicles;
using UnityEngine;

namespace CarXStreet.Police
{
    /// <summary>
    /// Spawns pursuit units and roadblocks based on wanted level.
    /// </summary>
    public sealed class PoliceDispatchService : MonoBehaviour, IGameService, IInitializable
    {
        [SerializeField] TrafficSettings _trafficSettings;
        [SerializeField] TrafficVehiclePoolService _poolService;
        [SerializeField] Transform _playerTransform;
        [SerializeField] RoadBlockController _roadBlockPrefab;
        [SerializeField] int _maxUnits = 4;

        int _activeUnits;

        public void Initialize() => ServiceLocator.Registry.Register<PoliceDispatchService>(this);

        void Awake() => Initialize();

        public void SetPlayerTransform(Transform player) => _playerTransform = player;

        public void OnWantedLevelChanged(int wantedLevel)
        {
            if (wantedLevel <= 0)
            {
                _activeUnits = 0;
                return;
            }

            var toSpawn = Mathf.Min(_maxUnits, wantedLevel);
            for (var i = _activeUnits; i < toSpawn; i++)
            {
                SpawnPursuitUnit();
            }

            _activeUnits = toSpawn;

            if (wantedLevel >= 3 && _roadBlockPrefab != null && _playerTransform != null)
            {
                var ahead = _playerTransform.position + _playerTransform.forward * 80f;
                Instantiate(_roadBlockPrefab, ahead, _playerTransform.rotation);
            }
        }

        void SpawnPursuitUnit()
        {
            if (_playerTransform == null || _trafficSettings == null)
            {
                return;
            }

            _poolService ??= FindFirstObjectByType<TrafficVehiclePoolService>();
            var definition = _trafficSettings.SpawnTable != null
                ? _trafficSettings.SpawnTable.FindByType(TrafficVehicleType.Police)
                : null;

            TrafficVehicleController unit = null;
            if (_poolService != null && definition != null)
            {
                unit = _poolService.Spawn(definition);
            }

            if (unit == null)
            {
                return;
            }

            var spawnPos = _playerTransform.position - _playerTransform.forward * 40f
                + _playerTransform.right * Random.Range(-8f, 8f);
            unit.transform.SetPositionAndRotation(spawnPos, Quaternion.LookRotation(_playerTransform.forward));
            unit.Initialize(null, _trafficSettings, definition, true, _playerTransform);

            var chase = unit.GetComponent<PoliceChaseAI>() ?? unit.gameObject.AddComponent<PoliceChaseAI>();
            chase.SetTarget(_playerTransform);
        }
    }
}
