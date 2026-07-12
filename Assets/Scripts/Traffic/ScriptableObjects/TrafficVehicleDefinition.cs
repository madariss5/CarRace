using CarXStreet.Core.Pooling;
using CarXStreet.Traffic.Data;
using UnityEngine;

namespace CarXStreet.Traffic.ScriptableObjects
{
    /// <summary>
    /// Designer-authored stats for a single traffic vehicle archetype.
    /// </summary>
    [CreateAssetMenu(fileName = "TrafficVehicleDefinition", menuName = "CarXStreet/Traffic/Vehicle Definition")]
    public sealed class TrafficVehicleDefinition : ScriptableObject
    {
        [Header("Identity")]
        [SerializeField] string _vehicleId = "car_sedan";
        [SerializeField] TrafficVehicleType _vehicleType = TrafficVehicleType.Car;
        [SerializeField] string _displayName = "Sedan";

        [Header("Physics")]
        [SerializeField] float _maxSpeedKmh = 50f;
        [SerializeField] float _acceleration = 12f;
        [SerializeField] float _brakeForce = 18f;
        [SerializeField] float _lengthMeters = 4.5f;
        [SerializeField] float _widthMeters = 1.9f;

        [Header("AI Behavior")]
        [SerializeField, Range(0f, 1f)] float _overtakeAggression = 0.55f;
        [SerializeField, Range(0f, 1f)] float _laneChangeProbability = 0.4f;
        [SerializeField] float _followDistanceMultiplier = 1f;
        [SerializeField] bool _ignoresTrafficLights;
        [SerializeField] bool _clearsLanesForEmergency;

        [Header("Spawn")]
        [SerializeField, Min(0f)] float _spawnWeight = 1f;
        [SerializeField] PoolConfig _poolConfig;
        [SerializeField] string _addressableKey;

        public string VehicleId => _vehicleId;
        public TrafficVehicleType VehicleType => _vehicleType;
        public string DisplayName => _displayName;
        public float MaxSpeedKmh => _maxSpeedKmh;
        public float Acceleration => _acceleration;
        public float BrakeForce => _brakeForce;
        public float LengthMeters => _lengthMeters;
        public float WidthMeters => _widthMeters;
        public float OvertakeAggression => _overtakeAggression;
        public float LaneChangeProbability => _laneChangeProbability;
        public float FollowDistanceMultiplier => _followDistanceMultiplier;
        public bool IgnoresTrafficLights => _ignoresTrafficLights || _vehicleType == TrafficVehicleType.Emergency || _vehicleType == TrafficVehicleType.Police;
        public bool ClearsLanesForEmergency => _clearsLanesForEmergency || _vehicleType == TrafficVehicleType.Emergency;
        public float SpawnWeight => _spawnWeight;
        public PoolConfig PoolConfig => _poolConfig;
        public string AddressableKey => string.IsNullOrEmpty(_addressableKey)
            ? CarXStreet.Utilities.Constants.AddressableKeys.TrafficVehicle(_vehicleId)
            : _addressableKey;
    }
}
