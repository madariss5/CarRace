using UnityEngine;

namespace CarXStreet.Traffic.Lanes
{
    /// <summary>
    /// Waypoint lane spline with adjacency links, speed limits, and intersection hooks.
    /// </summary>
    public sealed class TrafficLane : MonoBehaviour
    {
        [SerializeField] Transform[] _waypoints;
        [SerializeField] float _laneWidth = 3.5f;
        [SerializeField] float _speedLimitKmh = 50f;
        [SerializeField] TrafficLane _rightLane;
        [SerializeField] TrafficLane _leftLane;
        [SerializeField] bool _allowsOvertake = true;
        [SerializeField] TrafficIntersection _intersection;
        [SerializeField, Min(0)] int _stopLineWaypointIndex = -1;

        public Transform[] Waypoints => _waypoints;
        public float LaneWidth => _laneWidth;
        public float SpeedLimitKmh => _speedLimitKmh;
        public TrafficLane RightLane => _rightLane;
        public TrafficLane LeftLane => _leftLane;
        public bool AllowsOvertake => _allowsOvertake;
        public TrafficIntersection Intersection => _intersection;
        public int StopLineWaypointIndex => _stopLineWaypointIndex;

        public int WaypointCount => _waypoints?.Length ?? 0;

        public Vector3 GetPoint(int index)
        {
            if (_waypoints == null || _waypoints.Length == 0)
            {
                return transform.position;
            }

            index = Mathf.Clamp(index, 0, _waypoints.Length - 1);
            return _waypoints[index] != null ? _waypoints[index].position : transform.position;
        }

        public Vector3 GetForwardAt(int index)
        {
            if (WaypointCount < 2)
            {
                return transform.forward;
            }

            var next = Mathf.Clamp(index + 1, 0, WaypointCount - 1);
            var dir = GetPoint(next) - GetPoint(index);
            dir.y = 0f;
            return dir.sqrMagnitude > 0.001f ? dir.normalized : transform.forward;
        }

        /// <summary>
        /// Finds the closest waypoint index to a world position.
        /// </summary>
        public int GetClosestWaypointIndex(Vector3 worldPosition)
        {
            if (WaypointCount == 0)
            {
                return 0;
            }

            var best = 0;
            var bestDist = float.MaxValue;
            for (var i = 0; i < WaypointCount; i++)
            {
                var dist = Vector3.SqrMagnitude(GetPoint(i) - worldPosition);
                if (dist < bestDist)
                {
                    bestDist = dist;
                    best = i;
                }
            }

            return best;
        }

        public Vector3 GetStopLinePosition()
        {
            if (_stopLineWaypointIndex >= 0 && _stopLineWaypointIndex < WaypointCount)
            {
                return GetPoint(_stopLineWaypointIndex);
            }

            return WaypointCount > 0 ? GetPoint(WaypointCount - 1) : transform.position;
        }

        void OnDrawGizmosSelected()
        {
            if (_waypoints == null || _waypoints.Length < 2)
            {
                return;
            }

            Gizmos.color = Color.yellow;
            for (var i = 0; i < _waypoints.Length - 1; i++)
            {
                if (_waypoints[i] != null && _waypoints[i + 1] != null)
                {
                    Gizmos.DrawLine(_waypoints[i].position, _waypoints[i + 1].position);
                }
            }

            if (_stopLineWaypointIndex >= 0 && _stopLineWaypointIndex < _waypoints.Length)
            {
                Gizmos.color = Color.red;
                Gizmos.DrawWireSphere(GetStopLinePosition(), 1.2f);
            }
        }
    }
}
