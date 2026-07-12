using UnityEngine;

namespace CarXStreet.Traffic.Lanes
{
    /// <summary>
    /// Intersection controller linking stop lines and traffic lights for lane queries.
    /// </summary>
    public sealed class TrafficIntersection : MonoBehaviour
    {
        [SerializeField] TrafficLightController _trafficLight;
        [SerializeField] TrafficLane[] _controlledLanes;
        [SerializeField] bool _allowEmergencyOnRed = true;

        public TrafficLightController TrafficLight => _trafficLight;
        public TrafficLane[] ControlledLanes => _controlledLanes;

        public bool AllowsTraffic(bool isEmergencyVehicle)
        {
            if (_trafficLight == null)
            {
                return true;
            }

            if (isEmergencyVehicle && _allowEmergencyOnRed)
            {
                return true;
            }

            return _trafficLight.AllowsTraffic;
        }

        public bool IsApproachingStop(TrafficLane lane, Vector3 vehiclePosition, float stopDistance)
        {
            if (lane == null || lane.Intersection != this)
            {
                return false;
            }

            var stop = lane.GetStopLinePosition();
            var flat = vehiclePosition - stop;
            flat.y = 0f;
            return flat.sqrMagnitude <= stopDistance * stopDistance;
        }

        void OnValidate()
        {
            if (_trafficLight == null)
            {
                _trafficLight = GetComponentInChildren<TrafficLightController>();
            }
        }

        void OnDrawGizmosSelected()
        {
            Gizmos.color = Color.cyan;
            Gizmos.DrawWireSphere(transform.position, 2f);
        }
    }
}
