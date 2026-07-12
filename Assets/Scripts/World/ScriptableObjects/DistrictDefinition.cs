using UnityEngine;

namespace CarXStreet.World.ScriptableObjects
{
    /// <summary>
    /// District metadata for ambience, traffic density multipliers, and map icons.
    /// </summary>
    [CreateAssetMenu(fileName = "DistrictDefinition", menuName = "CarXStreet/World/District Definition")]
    public sealed class DistrictDefinition : ScriptableObject
    {
        [SerializeField] Data.WorldDistrictType _districtType;
        [SerializeField] string _displayName;
        [SerializeField, Range(0f, 2f)] float _trafficDensityMultiplier = 1f;
        [SerializeField, Range(0f, 2f)] float _policePresenceMultiplier = 1f;
        [SerializeField] Color _mapColor = Color.cyan;

        public Data.WorldDistrictType DistrictType => _districtType;
        public string DisplayName => _displayName;
        public float TrafficDensityMultiplier => _trafficDensityMultiplier;
        public float PolicePresenceMultiplier => _policePresenceMultiplier;
        public Color MapColor => _mapColor;
    }
}
