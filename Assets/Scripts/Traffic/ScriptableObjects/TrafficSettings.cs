using CarXStreet.Core.Pooling;
using UnityEngine;

namespace CarXStreet.Traffic.ScriptableObjects
{
    /// <summary>
    /// Global traffic simulation tuning for mobile open world.
    /// </summary>
    [CreateAssetMenu(fileName = "TrafficSettings", menuName = "CarXStreet/Traffic/Traffic Settings")]
    public sealed class TrafficSettings : ScriptableObject
    {
        [Header("Density")]
        [SerializeField, Range(0f, 1f)] float _baseDensity = 0.65f;
        [SerializeField, Min(1)] int _maxActiveVehicles = 24;
        [SerializeField] float _spawnRadius = 120f;
        [SerializeField] float _despawnRadius = 160f;
        [SerializeField] float _spawnInterval = 0.6f;
        [SerializeField, Range(0f, 1f)] float _highSpeedDensityBoost = 0.2f;

        [Header("Behavior")]
        [SerializeField] float _cruiseSpeedKmh = 45f;
        [SerializeField] float _overtakeSpeedBonusKmh = 15f;
        [SerializeField] float _laneFollowStrength = 4f;
        [SerializeField] float _emergencyVehicleRatio = 0.08f;
        [SerializeField] TrafficBehaviorProfile _behaviorProfile;
        [SerializeField] TrafficSpawnTable _spawnTable;

        [Header("Legacy Pooling (fallback)")]
        [SerializeField] PoolConfig _trafficPoolConfig;
        [SerializeField] PoolConfig _emergencyPoolConfig;

        public float BaseDensity => _baseDensity;
        public int MaxActiveVehicles => _maxActiveVehicles;
        public float SpawnRadius => _spawnRadius;
        public float DespawnRadius => _despawnRadius;
        public float SpawnInterval => _spawnInterval;
        public float HighSpeedDensityBoost => _highSpeedDensityBoost;
        public float CruiseSpeedKmh => _cruiseSpeedKmh;
        public float OvertakeSpeedBonusKmh => _overtakeSpeedBonusKmh;
        public float LaneFollowStrength => _laneFollowStrength;
        public float EmergencyVehicleRatio => _emergencyVehicleRatio;
        public TrafficBehaviorProfile BehaviorProfile => _behaviorProfile;
        public TrafficSpawnTable SpawnTable => _spawnTable;
        public PoolConfig TrafficPoolConfig => _trafficPoolConfig;
        public PoolConfig EmergencyPoolConfig => _emergencyPoolConfig;
    }
}
