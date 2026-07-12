using CarXStreet.World.Data;
using UnityEngine;

namespace CarXStreet.World.ScriptableObjects
{
    /// <summary>
    /// Describes one addressable environment chunk in the open world grid.
    /// </summary>
    [CreateAssetMenu(fileName = "WorldChunkDescriptor", menuName = "CarXStreet/World/Chunk Descriptor")]
    public sealed class WorldChunkDescriptor : ScriptableObject
    {
        [SerializeField] string _chunkId;
        [SerializeField] Vector2Int _gridCoordinate;
        [SerializeField] WorldDistrictType _district = WorldDistrictType.CityDowntown;
        [SerializeField] string _addressableKey;
        [SerializeField] bool _preloadOnStart;

        public string ChunkId => _chunkId;
        public Vector2Int GridCoordinate => _gridCoordinate;
        public WorldDistrictType District => _district;
        public string AddressableKey => string.IsNullOrEmpty(_addressableKey)
            ? Utilities.Constants.AddressableKeys.EnvironmentChunk(_chunkId)
            : _addressableKey;
        public bool PreloadOnStart => _preloadOnStart;
    }
}
