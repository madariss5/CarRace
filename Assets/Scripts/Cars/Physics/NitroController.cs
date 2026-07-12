using CarXStreet.Cars.ScriptableObjects;
using UnityEngine;

namespace CarXStreet.Cars.Physics
{
    /// <summary>
    /// Manages nitro tank fill, drain, and torque multiplier while boosting.
    /// </summary>
    public sealed class NitroController
    {
        readonly CarDefinition _definition;
        float _fill = 1f;
        float _activeTimer;
        bool _active;

        public NitroController(CarDefinition definition)
        {
            _definition = definition;
        }

        public float Fill => _fill;
        public bool IsActive => _active;

        public float TorqueMultiplier
        {
            get
            {
                if (!_active)
                {
                    return 1f;
                }

                return _definition != null ? _definition.NitroTorqueMultiplier : 1f;
            }
        }

        public void Tick(float deltaTime, bool nitroPressed)
        {
            if (_definition == null)
            {
                return;
            }

            if (_active)
            {
                _activeTimer -= deltaTime;
                _fill -= _definition.NitroDrainRate * deltaTime;
                if (_activeTimer <= 0f || _fill <= 0f)
                {
                    _active = false;
                    _fill = Mathf.Max(0f, _fill);
                }

                return;
            }

            _fill = Mathf.Min(1f, _fill + _definition.NitroRechargeRate * deltaTime);

            if (nitroPressed && _fill > 0.05f)
            {
                _active = true;
                _activeTimer = _definition.NitroDuration;
            }
        }
    }
}
