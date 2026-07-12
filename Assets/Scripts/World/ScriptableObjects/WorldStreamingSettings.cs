using UnityEngine;

namespace CarXStreet.World.ScriptableObjects
{
    /// <summary>
    /// Global open-world streaming and performance tuning.
    /// </summary>
    [CreateAssetMenu(fileName = "WorldStreamingSettings", menuName = "CarXStreet/World/Streaming Settings")]
    public sealed class WorldStreamingSettings : ScriptableObject
    {
        [Header("Grid")]
        [SerializeField, Min(64f)] float _cellSize = 256f;
        [SerializeField, Min(1)] int _loadRadius = 2;
        [SerializeField, Min(1)] int _unloadRadius = 3;
        [SerializeField, Min(1)] int _maxConcurrentLoads = 2;

        [Header("Mobile")]
        [SerializeField] bool _useAsyncInstantiation = true;
        [SerializeField, Min(0.05f)] float _streamingUpdateInterval = 0.35f;
        [SerializeField] bool _enableOcclusionCullingHints = true;

        public float CellSize => _cellSize;
        public int LoadRadius => _loadRadius;
        public int UnloadRadius => _unloadRadius;
        public int MaxConcurrentLoads => _maxConcurrentLoads;
        public bool UseAsyncInstantiation => _useAsyncInstantiation;
        public float StreamingUpdateInterval => _streamingUpdateInterval;
        public bool EnableOcclusionCullingHints => _enableOcclusionCullingHints;
    }
}
