using UnityEngine;

namespace CarXStreet.Traffic.ScriptableObjects
{
    /// <summary>
    /// Advanced AI tuning profile — keeps TrafficSettings lean while allowing behavior presets.
    /// </summary>
    [CreateAssetMenu(fileName = "TrafficBehaviorProfile", menuName = "CarXStreet/Traffic/Behavior Profile")]
    public sealed class TrafficBehaviorProfile : ScriptableObject
    {
        [Header("Sensors (mobile-friendly)")]
        [SerializeField] float _forwardSensorDistance = 28f;
        [SerializeField] float _lateralSensorDistance = 12f;
        [SerializeField] float _sensorHeight = 0.8f;
        [SerializeField, Min(1)] int _sensorUpdateInterval = 2;

        [Header("Following")]
        [SerializeField] float _followDistance = 10f;
        [SerializeField] float _emergencyBrakeDistance = 4.5f;
        [SerializeField] float _stopLineDistance = 6f;
        [SerializeField] float _waypointReachDistance = 4f;

        [Header("Lane Change / Overtake")]
        [SerializeField] float _laneChangeDuration = 1.8f;
        [SerializeField] float _overtakeClearDistance = 16f;
        [SerializeField] float _mergeBackDelay = 3f;
        [SerializeField] float _minGapForLaneChange = 8f;

        [Header("Reverse / Stuck")]
        [SerializeField] float _stuckSpeedThresholdMs = 0.6f;
        [SerializeField] float _stuckTimeBeforeReverse = 2.5f;
        [SerializeField] float _reverseDuration = 1.6f;
        [SerializeField] float _reverseSpeedKmh = 8f;

        [Header("Mobile LOD")]
        [SerializeField] float _reducedSimulationDistance = 90f;
        [SerializeField, Min(1)] int _reducedSimulationInterval = 3;

        public float ForwardSensorDistance => _forwardSensorDistance;
        public float LateralSensorDistance => _lateralSensorDistance;
        public float SensorHeight => _sensorHeight;
        public int SensorUpdateInterval => _sensorUpdateInterval;
        public float FollowDistance => _followDistance;
        public float EmergencyBrakeDistance => _emergencyBrakeDistance;
        public float StopLineDistance => _stopLineDistance;
        public float WaypointReachDistance => _waypointReachDistance;
        public float LaneChangeDuration => _laneChangeDuration;
        public float OvertakeClearDistance => _overtakeClearDistance;
        public float MergeBackDelay => _mergeBackDelay;
        public float MinGapForLaneChange => _minGapForLaneChange;
        public float StuckSpeedThresholdMs => _stuckSpeedThresholdMs;
        public float StuckTimeBeforeReverse => _stuckTimeBeforeReverse;
        public float ReverseDuration => _reverseDuration;
        public float ReverseSpeedKmh => _reverseSpeedKmh;
        public float ReducedSimulationDistance => _reducedSimulationDistance;
        public int ReducedSimulationInterval => _reducedSimulationInterval;
    }
}
