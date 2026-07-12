using CarXStreet.Traffic.Lanes;
using CarXStreet.Traffic.ScriptableObjects;
using UnityEngine;

namespace CarXStreet.Traffic.AI
{
    /// <summary>
    /// Pure waypoint navigation helper for lane following.
    /// </summary>
    public sealed class TrafficLaneNavigator
    {
        TrafficLane _lane;
        int _waypointIndex;
        float _lateralOffset;

        public TrafficLane Lane => _lane;
        public int WaypointIndex => _waypointIndex;
        public float LateralOffset => _lateralOffset;

        public void AssignLane(TrafficLane lane, Vector3 worldPosition)
        {
            _lane = lane;
            _waypointIndex = lane != null ? lane.GetClosestWaypointIndex(worldPosition) : 0;
            _lateralOffset = 0f;
        }

        public void SetLateralOffset(float offset) => _lateralOffset = offset;

        public Vector3 GetSteeringTarget(TrafficBehaviorProfile profile)
        {
            if (_lane == null || _lane.WaypointCount == 0)
            {
                return Vector3.zero;
            }

            var target = _lane.GetPoint(_waypointIndex);
            if (_lateralOffset != 0f)
            {
                var right = Vector3.Cross(Vector3.up, _lane.GetForwardAt(_waypointIndex));
                target += right * _lateralOffset;
            }

            return target;
        }

        public void Advance(Vector3 vehiclePosition, TrafficBehaviorProfile profile)
        {
            if (_lane == null || profile == null)
            {
                return;
            }

            var target = _lane.GetPoint(_waypointIndex);
            var flat = vehiclePosition - target;
            flat.y = 0f;
            if (flat.magnitude <= profile.WaypointReachDistance)
            {
                _waypointIndex = (_waypointIndex + 1) % _lane.WaypointCount;
            }
        }

        public void SwitchLane(TrafficLane newLane, Vector3 worldPosition)
        {
            if (newLane == null)
            {
                return;
            }

            _lane = newLane;
            _waypointIndex = newLane.GetClosestWaypointIndex(worldPosition);
        }
    }
}
