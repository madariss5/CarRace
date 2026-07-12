using CarXStreet.Traffic.Data;
using CarXStreet.Traffic.ScriptableObjects;
using CarXStreet.Utilities.Constants;
using UnityEngine;

namespace CarXStreet.Traffic.AI
{
    /// <summary>
    /// Multi-ray sensor suite for forward and lateral obstacle detection.
    /// Throttled for mobile performance.
    /// </summary>
    public sealed class TrafficSensorSuite : MonoBehaviour
    {
        [SerializeField] LayerMask _obstacleMask;

        TrafficBehaviorProfile _profile;
        int _frameCounter;
        TrafficSensorReading _forward;
        TrafficSensorReading _left;
        TrafficSensorReading _right;

        public TrafficSensorReading Forward => _forward;
        public TrafficSensorReading Left => _left;
        public TrafficSensorReading Right => _right;

        void Awake()
        {
            if (_obstacleMask.value == 0)
            {
                _obstacleMask = LayerMask.GetMask(
                    GameLayers.Traffic,
                    GameLayers.PlayerVehicle,
                    GameLayers.AIVehicle,
                    GameLayers.Obstacle,
                    GameLayers.Road);
            }
        }

        public void Configure(TrafficBehaviorProfile profile) => _profile = profile;

        public void Tick(Transform vehicleTransform, bool useReducedRate)
        {
            if (_profile == null)
            {
                return;
            }

            var interval = useReducedRate
                ? _profile.ReducedSimulationInterval
                : _profile.SensorUpdateInterval;

            _frameCounter++;
            if (_frameCounter % interval != 0)
            {
                return;
            }

            var origin = vehicleTransform.position + Vector3.up * _profile.SensorHeight;
            _forward = Cast(origin, vehicleTransform.forward, _profile.ForwardSensorDistance);
            _left = Cast(origin, -vehicleTransform.right, _profile.LateralSensorDistance);
            _right = Cast(origin, vehicleTransform.right, _profile.LateralSensorDistance);
        }

        TrafficSensorReading Cast(Vector3 origin, Vector3 direction, float distance)
        {
            if (Physics.Raycast(origin, direction, out var hit, distance, _obstacleMask, QueryTriggerInteraction.Ignore))
            {
                return new TrafficSensorReading
                {
                    HasHit = true,
                    Distance = hit.distance,
                    HitCollider = hit.collider,
                    HitPoint = hit.point,
                    IsTrafficVehicle = hit.collider.CompareTag(GameTags.TrafficVehicle)
                };
            }

            return TrafficSensorReading.Clear(distance);
        }
    }
}
