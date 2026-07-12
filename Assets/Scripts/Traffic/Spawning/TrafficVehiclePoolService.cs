using System.Collections.Generic;
using CarXStreet.Core.DI;
using CarXStreet.Core.Interfaces;
using CarXStreet.Core.Pooling;
using CarXStreet.Managers;
using CarXStreet.Traffic.ScriptableObjects;
using CarXStreet.Traffic.Vehicles;
using UnityEngine;

namespace CarXStreet.Traffic.Spawning
{
    /// <summary>
    /// Multi-pool traffic vehicle service keyed by vehicle definition / type.
    /// </summary>
    public sealed class TrafficVehiclePoolService : MonoBehaviour, IGameService, IInitializable
    {
        readonly Dictionary<string, IObjectPool<TrafficVehicleController>> _pools = new();
        readonly Dictionary<TrafficVehicleController, string> _activePoolIds = new();

        [SerializeField] PoolManager _poolManager;
        [SerializeField] TrafficAddressablePrefabCache _addressableCache;
        [SerializeField] TrafficSettings _settings;

        public void Initialize()
        {
            ServiceLocator.Registry.Register<TrafficVehiclePoolService>(this);
            _poolManager ??= FindFirstObjectByType<PoolManager>();
            _addressableCache ??= FindFirstObjectByType<TrafficAddressablePrefabCache>();
            WarmPoolsFromSpawnTable();
        }

        void Awake() => Initialize();

        public TrafficVehicleController Spawn(TrafficVehicleDefinition definition)
        {
            if (definition == null)
            {
                return null;
            }

            var pool = GetOrCreatePool(definition);
            if (pool == null)
            {
                return null;
            }

            var instance = pool.Get();
            _activePoolIds[instance] = definition.VehicleId;
            return instance;
        }

        public void Despawn(TrafficVehicleController vehicle)
        {
            if (vehicle == null)
            {
                return;
            }

            if (!_activePoolIds.TryGetValue(vehicle, out var poolId))
            {
                Destroy(vehicle.gameObject);
                return;
            }

            if (_pools.TryGetValue(poolId, out var pool))
            {
                pool.Return(vehicle);
            }
            else
            {
                Destroy(vehicle.gameObject);
            }

            _activePoolIds.Remove(vehicle);
        }

        void WarmPoolsFromSpawnTable()
        {
            var table = _settings != null ? _settings.SpawnTable : null;
            if (table?.Entries == null)
            {
                return;
            }

            foreach (var entry in table.Entries)
            {
                if (entry?.Definition != null)
                {
                    GetOrCreatePool(entry.Definition);
                }
            }
        }

        IObjectPool<TrafficVehicleController> GetOrCreatePool(TrafficVehicleDefinition definition)
        {
            if (definition == null || _poolManager == null)
            {
                return null;
            }

            if (_pools.TryGetValue(definition.VehicleId, out var existing))
            {
                return existing;
            }

            var prefab = ResolvePrefab(definition);
            if (prefab == null)
            {
                Debug.LogWarning($"[TrafficVehiclePoolService] No prefab for {definition.VehicleId}. Assign PoolConfig on definition.");
                return null;
            }

            var poolConfig = definition.PoolConfig;
            var prewarm = poolConfig != null ? poolConfig.PrewarmCount : 4;
            var pool = _poolManager.GetOrCreatePool(definition.VehicleId, prefab, prewarm);
            _pools[definition.VehicleId] = pool;
            return pool;
        }

        TrafficVehicleController ResolvePrefab(TrafficVehicleDefinition definition)
        {
            if (definition.PoolConfig != null && definition.PoolConfig.Prefab != null)
            {
                return definition.PoolConfig.Prefab.GetComponent<TrafficVehicleController>();
            }

            return null;
        }
    }
}
