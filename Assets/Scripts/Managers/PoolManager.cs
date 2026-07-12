using System.Collections.Generic;
using CarXStreet.Core.Interfaces;
using CarXStreet.Core.Pooling;
using UnityEngine;

namespace CarXStreet.Managers
{
    /// <summary>
    /// Registry for named object pools. Pools are created on demand from PoolConfig assets.
    /// </summary>
    public sealed class PoolManager : MonoBehaviour, IGameService, IInitializable
    {
        readonly Dictionary<string, object> _pools = new();

        [SerializeField] Transform _poolRoot;

        public void Initialize()
        {
            if (_poolRoot == null)
            {
                _poolRoot = transform;
            }
        }

        public IObjectPool<T> GetOrCreatePool<T>(string poolId, T prefab, int prewarm = 0) where T : Component
        {
            if (_pools.TryGetValue(poolId, out var existing))
            {
                return (IObjectPool<T>)existing;
            }

            var pool = new ObjectPool<T>(prefab, _poolRoot, prewarm);
            _pools[poolId] = pool;
            return pool;
        }

        public IObjectPool<T> GetOrCreatePool<T>(PoolConfig config) where T : Component
        {
            if (config == null || config.Prefab == null)
            {
                Debug.LogError("[PoolManager] Invalid pool config.");
                return null;
            }

            var prefab = config.Prefab.GetComponent<T>();
            if (prefab == null)
            {
                Debug.LogError($"[PoolManager] Prefab missing component {typeof(T).Name}.");
                return null;
            }

            return GetOrCreatePool(config.name, prefab, config.PrewarmCount);
        }
    }
}
