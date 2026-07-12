using System.Collections.Generic;
using UnityEngine;

namespace CarXStreet.Traffic.Lanes
{
    /// <summary>
    /// Registry of lanes in a district/chunk for spawn point selection.
    /// </summary>
    public sealed class TrafficLaneNetwork : MonoBehaviour
    {
        [SerializeField] List<TrafficLane> _lanes = new();

        public IReadOnlyList<TrafficLane> Lanes => _lanes;

        public TrafficLane GetRandomLane()
        {
            if (_lanes == null || _lanes.Count == 0)
            {
                return null;
            }

            return _lanes[Random.Range(0, _lanes.Count)];
        }

        public void RegisterLane(TrafficLane lane)
        {
            if (lane != null && !_lanes.Contains(lane))
            {
                _lanes.Add(lane);
            }
        }
    }
}
