using UnityEngine;

namespace CarXStreet.World.ScriptableObjects
{
    /// <summary>
    /// Master world map: chunk catalog, districts, fast travel, spawn defaults.
    /// </summary>
    [CreateAssetMenu(fileName = "WorldMapDefinition", menuName = "CarXStreet/World/World Map Definition")]
    public sealed class WorldMapDefinition : ScriptableObject
    {
        [SerializeField] WorldChunkDescriptor[] _chunks;
        [SerializeField] DistrictDefinition[] _districts;
        [SerializeField] Data.FastTravelPoint[] _fastTravelPoints;
        [SerializeField] Vector3 _defaultGarageSpawnPosition;
        [SerializeField] Vector3 _defaultOpenWorldSpawnPosition = new(0f, 0.2f, 0f);

        public WorldChunkDescriptor[] Chunks => _chunks;
        public DistrictDefinition[] Districts => _districts;
        public Data.FastTravelPoint[] FastTravelPoints => _fastTravelPoints;
        public Vector3 DefaultGarageSpawnPosition => _defaultGarageSpawnPosition;
        public Vector3 DefaultOpenWorldSpawnPosition => _defaultOpenWorldSpawnPosition;

        public DistrictDefinition GetDistrict(Data.WorldDistrictType type)
        {
            if (_districts == null)
            {
                return null;
            }

            foreach (var district in _districts)
            {
                if (district != null && district.DistrictType == type)
                {
                    return district;
                }
            }

            return null;
        }
    }
}
