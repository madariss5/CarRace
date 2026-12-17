using System.Collections.Generic;
using System.Threading.Tasks;
using CarXStreet.Core.DI;
using CarXStreet.Core.Events;
using CarXStreet.Core.Interfaces;
using CarXStreet.Utilities.Constants;
using CarXStreet.World.ScriptableObjects;
using UnityEngine;
using UnityEngine.AddressableAssets;
using UnityEngine.ResourceManagement.AsyncOperations;

namespace CarXStreet.World.Streaming
{
    /// <summary>
    /// Addressables-driven world chunk streaming around the player transform.
    /// Mobile-optimized with async load limits and ring-based unload.
    /// </summary>
    public sealed class WorldStreamingService : MonoBehaviour, IGameService, IInitializable
    {
        [Header("Configuration")]
        [SerializeField] WorldMapDefinition _worldMap;
        [SerializeField] WorldStreamingSettings _settings;
        [SerializeField] Transform _playerTransform;
        [SerializeField] Transform _chunkRoot;
        [SerializeField] ChunkLoadedEvent _chunkLoadedEvent;

        readonly Dictionary<Vector2Int, AsyncOperationHandle<GameObject>> _loadedChunks = new();
        readonly Dictionary<Vector2Int, GameObject> _placeholderChunks = new();
        readonly HashSet<Vector2Int> _loading = new();
        float _updateTimer;
        bool _destroyed;
        readonly List<Vector2Int> _unloadScratch = new();

        public WorldMapDefinition WorldMap => _worldMap;

        public void Initialize()
        {
            ServiceLocator.Registry.Register<WorldStreamingService>(this);
            if (_chunkRoot == null)
            {
                _chunkRoot = transform;
            }
        }

        bool _addressablesReady;
        AsyncOperationHandle<UnityEngine.AddressableAssets.ResourceLocators.IResourceLocator> _initialization;

        async void Awake()
        {
            Initialize();
            _initialization = Addressables.InitializeAsync(false);
            try
            {
                await _initialization.Task;
                if (!_destroyed)
                    _addressablesReady = _initialization.Status == AsyncOperationStatus.Succeeded;
            }
            catch (System.Exception ex) { Debug.LogError("[World] Addressables initialization: " + ex.Message); }
            finally
            {
                if (_initialization.IsValid()) Addressables.Release(_initialization);
            }
        }

        void Update()
        {
            if (!_addressablesReady || _playerTransform == null || _worldMap == null || _settings == null)
            {
                return;
            }

            _updateTimer -= Time.deltaTime;
            if (_updateTimer > 0f)
            {
                return;
            }

            _updateTimer = _settings.StreamingUpdateInterval;
            TickStreaming();
        }

        public void SetPlayerTransform(Transform player) => _playerTransform = player;

        /// <summary>
        /// Resolves the district type for a world position using the active world map grid.
        /// </summary>
        public World.Data.WorldDistrictType GetDistrictAtPosition(Vector3 worldPosition)
        {
            var descriptor = FindDescriptor(WorldToCell(worldPosition));
            return descriptor != null ? descriptor.District : World.Data.WorldDistrictType.CityDowntown;
        }

        void TickStreaming()
        {
            var cell = WorldToCell(_playerTransform.position);
            var desired = BuildDesiredCells(cell, _settings.LoadRadius);
            var unload = BuildDesiredCells(cell, _settings.UnloadRadius);
            _unloadScratch.Clear();
            foreach (var loaded in _loadedChunks.Keys)
                if (!unload.Contains(loaded)) _unloadScratch.Add(loaded);
            foreach (var loaded in _placeholderChunks.Keys)
                if (!unload.Contains(loaded)) _unloadScratch.Add(loaded);
            foreach (var loaded in _unloadScratch) UnloadCell(loaded);

            var loadsStarted = _loading.Count;
            var ordered = new List<Vector2Int>(desired);
            ordered.Sort((a, b) => (a - cell).sqrMagnitude.CompareTo((b - cell).sqrMagnitude));
            foreach (var target in ordered)
            {
                if (_loadedChunks.ContainsKey(target) || _placeholderChunks.ContainsKey(target) || _loading.Contains(target))
                {
                    continue;
                }

                if (loadsStarted >= _settings.MaxConcurrentLoads)
                {
                    break;
                }

                var descriptor = FindDescriptor(target);
                if (descriptor != null)
                {
                    _ = LoadChunkAsync(descriptor, target);
                    loadsStarted++;
                }
            }
        }

        async Task LoadChunkAsync(WorldChunkDescriptor descriptor, Vector2Int cell)
        {
            _loading.Add(cell);
            var key = descriptor.AddressableKey;
            var position = CellToWorld(cell);

            AsyncOperationHandle<GameObject> handle;
            if (AddressableExists(key))
            {
                handle = Addressables.InstantiateAsync(key, position, Quaternion.identity, _chunkRoot);
            }
            else
            {
                // Fallback placeholder chunk for editor/dev when addressables are not built yet.
                var placeholder = CreatePlaceholderChunk(descriptor, position);
                _placeholderChunks[cell] = placeholder;
                _loading.Remove(cell);
                _chunkLoadedEvent?.Raise();
                return;
            }

            try { await handle.Task; }
            catch (System.Exception ex) { Debug.LogWarning(ex.Message); }
            _loading.Remove(cell);
            if (_destroyed || _playerTransform == null || !BuildDesiredCells(WorldToCell(_playerTransform.position), _settings.UnloadRadius).Contains(cell))
            {
                if (handle.IsValid())
                {
                    if (handle.Status == AsyncOperationStatus.Succeeded) Addressables.ReleaseInstance(handle);
                    else Addressables.Release(handle);
                }
                return;
            }
            if (handle.Status == AsyncOperationStatus.Succeeded)
            {
                _loadedChunks[cell] = handle;
                ApplyOptimizationHints(handle.Result);
                _chunkLoadedEvent?.Raise();
            }
            else if (handle.IsValid()) Addressables.Release(handle);
        }

        void OnDestroy()
        {
            _destroyed = true;
            _unloadScratch.Clear();
            _unloadScratch.AddRange(_loadedChunks.Keys);
            _unloadScratch.AddRange(_placeholderChunks.Keys);
            foreach (var cell in _unloadScratch) UnloadCell(cell);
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

        GameObject CreatePlaceholderChunk(WorldChunkDescriptor descriptor, Vector3 position)
        {
            var chunk = GameObject.CreatePrimitive(PrimitiveType.Cube);
            chunk.name = $"Chunk_{descriptor.ChunkId}";
            chunk.transform.SetParent(_chunkRoot, false);
            chunk.transform.position = position + new Vector3(_settings.CellSize * .5f, -0.5f, _settings.CellSize * .5f);
            chunk.transform.localScale = new Vector3(_settings.CellSize, 1f, _settings.CellSize);
            chunk.isStatic = true;
            chunk.layer = LayerMask.NameToLayer(GameLayers.Ground);
            return chunk;
        }

        void UnloadCell(Vector2Int cell)
        {
            if (_placeholderChunks.TryGetValue(cell, out var placeholder))
            {
                if (placeholder != null)
                {
                    Destroy(placeholder);
                }

                _placeholderChunks.Remove(cell);
                return;
            }

            if (!_loadedChunks.TryGetValue(cell, out var handle))
            {
                return;
            }

            if (handle.IsValid())
            {
                Addressables.ReleaseInstance(handle);
            }

            _loadedChunks.Remove(cell);
        }

        void ApplyOptimizationHints(GameObject chunkRoot)
        {
            if (!_settings.EnableOcclusionCullingHints || chunkRoot == null)
            {
                return;
            }

            foreach (var renderer in chunkRoot.GetComponentsInChildren<MeshRenderer>())
            {
                renderer.allowOcclusionWhenDynamic = false;
            }
        }

        WorldChunkDescriptor FindDescriptor(Vector2Int cell)
        {
            if (_worldMap?.Chunks == null)
            {
                return null;
            }

            foreach (var chunk in _worldMap.Chunks)
            {
                if (chunk != null && chunk.GridCoordinate == cell)
                {
                    return chunk;
                }
            }

            return null;
        }

        HashSet<Vector2Int> BuildDesiredCells(Vector2Int center, int radius)
        {
            var set = new HashSet<Vector2Int>();
            for (var x = -radius; x <= radius; x++)
            {
                for (var y = -radius; y <= radius; y++)
                {
                    set.Add(new Vector2Int(center.x + x, center.y + y));
                }
            }

            return set;
        }

        Vector2Int WorldToCell(Vector3 worldPosition)
        {
            var size = _settings.CellSize;
            return new Vector2Int(
                Mathf.FloorToInt(worldPosition.x / size),
                Mathf.FloorToInt(worldPosition.z / size));
        }

        Vector3 CellToWorld(Vector2Int cell)
        {
            var size = _settings.CellSize;
            return new Vector3(cell.x * size, 0f, cell.y * size);
        }
    }
}

