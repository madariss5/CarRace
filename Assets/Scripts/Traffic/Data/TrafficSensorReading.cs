using UnityEngine;

namespace CarXStreet.Traffic.Data
{
    /// <summary>
    /// Cached sensor raycast result for one frame.
    /// </summary>
    public struct TrafficSensorReading
    {
        public bool HasHit;
        public float Distance;
        public Collider HitCollider;
        public Vector3 HitPoint;
        public bool IsTrafficVehicle;

        public static TrafficSensorReading Clear(float maxDistance)
        {
            return new TrafficSensorReading
            {
                HasHit = false,
                Distance = maxDistance
            };
        }
    }
}
