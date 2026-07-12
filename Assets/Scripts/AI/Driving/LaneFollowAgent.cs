using CarXStreet.AI.Driving;
using CarXStreet.Cars.Data;
using CarXStreet.Traffic.Lanes;
using UnityEngine;

namespace CarXStreet.AI.Driving
{
    /// <summary>
    /// Lane-following agent used by racers and police units.
    /// </summary>
    public sealed class LaneFollowAgent : MonoBehaviour
    {
        [SerializeField] float _steerSensitivity = 4f;
        [SerializeField] float _lookaheadDistance = 8f;

        TrafficLane _lane;
        int _index;

        public void SetLane(TrafficLane lane)
        {
            _lane = lane;
            _index = 0;
        }

        public DrivingInputState BuildInput(Transform vehicleTransform)
        {
            if (_lane == null || _lane.WaypointCount == 0)
            {
                return DrivingInputState.Zero;
            }

            var target = _lane.GetPoint(_index);
            var flat = target - vehicleTransform.position;
            flat.y = 0f;
            if (flat.magnitude < _lookaheadDistance)
            {
                _index = (_index + 1) % _lane.WaypointCount;
                target = _lane.GetPoint(_index);
                flat = target - vehicleTransform.position;
                flat.y = 0f;
            }

            var local = vehicleTransform.InverseTransformDirection(flat.normalized);
            return new DrivingInputState
            {
                Steer = Mathf.Clamp(local.x * _steerSensitivity, -1f, 1f),
                Throttle = 1f
            };
        }
    }
}
