using System.Collections.Generic;
using System.Threading.Tasks;
using CarXStreet.Core.DI;
using CarXStreet.Core.Interfaces;
using CarXStreet.Core.Pooling;
using CarXStreet.Managers;
using CarXStreet.Traffic.ScriptableObjects;
using CarXStreet.Traffic.Vehicles;
using UnityEngine;
using UnityEngine.AddressableAssets;
using UnityEngine.ResourceManagement.AsyncOperations;

namespace CarXStreet.Traffic.Spawning
{
    /// <summary>
    /// Loads and caches traffic prefabs from Addressables when pool configs are absent.
    /// </summary>
    public sealed class TrafficAddressablePrefabCache : MonoBehaviour, IInitializable
    {
        readonly Dictionary<string, GameObject> _prefabs = new();
        readonly Dictionary<string, AsyncOperationHandle<GameObject>> _handles = new();

        public void Initialize() => ServiceLocator.Registry.Register<TrafficAddressablePrefabCache>(this);

        void Awake() => Initialize();

        public async Task<GameObject> LoadPrefabAsync(string addressableKey)
        {
            if (string.IsNullOrEmpty(addressableKey))
            {
                return null;
            }

            if (_prefabs.TryGetValue(addressableKey, out var cached))
            {
                return cached;
            }

            if (!AddressableExists(addressableKey))
            {
                return null;
            }

            var handle = Addressables.LoadAssetAsync<GameObject>(addressableKey);
            await handle.Task;
            if (handle.Status != AsyncOperationStatus.Succeeded || handle.Result == null)
            {
                return null;
            }

            _handles[addressableKey] = handle;
            _prefabs[addressableKey] = handle.Result;
            return handle.Result;
        }

        static bool AddressableExists(string key)
        {
            foreach (var locator in Addressables.ResourceLocators)
            {
                if (locator.Locate(key, typeof(GameObject), out _))
                {
                    return true;
                }
            }

            return false;
        }

        void OnDestroy()
        {
            foreach (var handle in _handles.Values)
            {
                if (handle.IsValid())
                {
                    Addressables.Release(handle);
                }
            }

            _handles.Clear();
            _prefabs.Clear();
        }
    }
}
