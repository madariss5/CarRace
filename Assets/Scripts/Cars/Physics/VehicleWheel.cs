using UnityEngine;

namespace CarXStreet.Cars.Physics
{
    /// <summary>
    /// Wraps a single WheelCollider with cached friction curves for drift tuning.
    /// </summary>
    [System.Serializable]
    public sealed class VehicleWheel
    {
        [SerializeField] WheelCollider _collider;
        [SerializeField] Transform _visual;
        [SerializeField] bool _motor;
        [SerializeField] bool _steer;
        [SerializeField] bool _brake = true;
        [SerializeField] bool _handbrake;

        WheelFrictionCurve _defaultSideways;
        WheelFrictionCurve _defaultForward;
        bool _cachedDefaults;

        public WheelCollider Collider => _collider;
        public Transform Visual => _visual;
        public bool IsMotor => _motor;
        public bool IsSteer => _steer;
        public bool IsBrake => _brake;
        public bool IsHandbrake => _handbrake;

        /// <summary>Cache factory friction curves on first use.</summary>
        public void CacheDefaults()
        {
            if (_cachedDefaults || _collider == null)
            {
                return;
            }

            _defaultSideways = _collider.sidewaysFriction;
            _defaultForward = _collider.forwardFriction;
            _cachedDefaults = true;
        }

        /// <summary>Apply sideways friction multiplier for drift/handbrake.</summary>
        public void SetSidewaysFrictionMultiplier(float multiplier)
        {
            if (_collider == null)
            {
                return;
            }

            CacheDefaults();
            var friction = _defaultSideways;
            friction.stiffness = _defaultSideways.stiffness * multiplier;
            _collider.sidewaysFriction = friction;
        }

        /// <summary>Restore factory sideways friction.</summary>
        public void ResetSidewaysFriction()
        {
            if (_collider == null || !_cachedDefaults)
            {
                return;
            }

            _collider.sidewaysFriction = _defaultSideways;
        }

        /// <summary>Sync visual mesh rotation to wheel collider pose.</summary>
        public void UpdateVisual()
        {
            if (_collider == null || _visual == null)
            {
                return;
            }

            _collider.GetWorldPose(out var pos, out var rot);
            _visual.SetPositionAndRotation(pos, rot);
        }
    }
}
