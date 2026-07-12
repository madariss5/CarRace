using CarXStreet.Cars.Data;
using CarXStreet.Cars.Interfaces;
using CarXStreet.Cars.ScriptableObjects;
using UnityEngine;

namespace CarXStreet.Cars.Physics
{
    /// <summary>
    /// WheelCollider-based arcade street racing motor. Mobile-optimized with cached references.
    /// </summary>
    [DisallowMultipleComponent]
    [RequireComponent(typeof(Rigidbody))]
    public sealed class WheelColliderVehicleMotor : MonoBehaviour, IVehicleController
    {
        [Header("Configuration")]
        [SerializeField] CarDefinition _carDefinition;
        [SerializeField] VehicleWheel[] _wheels;

        [Header("Runtime")]
        [SerializeField] TransmissionMode _transmissionMode = TransmissionMode.Automatic;

        Rigidbody _rigidbody;
        TransmissionController _transmission;
        NitroController _nitro;
        DrivingInputState _input;
        VehicleTelemetryData _telemetry;
        float _currentSteerAngle;
        float _averageDriveWheelRpm;
        float _maxSlip;

        public VehicleTelemetryData Telemetry => _telemetry;
        public TransmissionMode TransmissionMode => _transmissionMode;
        public Transform Transform => transform;
        public Rigidbody Rigidbody => _rigidbody;
        public VehicleWheel[] Wheels => _wheels;

        void Awake()
        {
            _rigidbody = GetComponent<Rigidbody>();
            ApplyBodySettings();
            InitializeControllers();
            CacheWheels();
        }

        void FixedUpdate()
        {
            if (_carDefinition == null || _wheels == null || _wheels.Length == 0)
            {
                return;
            }

            var deltaTime = Time.fixedDeltaTime;
            var speedKmh = GetSpeedKmh();

            _averageDriveWheelRpm = CalculateDriveWheelRpm();
            _transmission.Tick(deltaTime, _averageDriveWheelRpm, in _input, speedKmh);
            _nitro.Tick(deltaTime, _input.Nitro);

            ApplySteering(speedKmh, deltaTime);
            ApplyMotorTorque();
            ApplyBrakes();
            ApplyDriftFriction();
            ApplyDownforce(speedKmh);
            UpdateWheelVisuals();
            UpdateTelemetry(speedKmh);
        }

        public void ApplyInput(in DrivingInputState input) => _input = input;

        public void SetTransmissionMode(TransmissionMode mode)
        {
            _transmissionMode = mode;
            _transmission?.SetMode(mode);
        }

        /// <summary>Inject definition at runtime (e.g. from garage customization).</summary>
        public void SetCarDefinition(CarDefinition definition)
        {
            _carDefinition = definition;
            ApplyBodySettings();
            InitializeControllers();
        }

        void ApplyBodySettings()
        {
            if (_carDefinition == null || _rigidbody == null)
            {
                return;
            }

            _rigidbody.mass = _carDefinition.VehicleMass;
            _rigidbody.centerOfMass = _carDefinition.CenterOfMassOffset;
            _rigidbody.interpolation = RigidbodyInterpolation.Interpolate;
            _rigidbody.collisionDetectionMode = CollisionDetectionMode.ContinuousDynamic;
        }

        void InitializeControllers()
        {
            if (_carDefinition == null)
            {
                return;
            }

            _transmission = new TransmissionController(_carDefinition);
            _transmission.SetMode(_transmissionMode);
            _nitro = new NitroController(_carDefinition);
        }

        void CacheWheels()
        {
            if (_wheels == null)
            {
                return;
            }

            foreach (var wheel in _wheels)
            {
                wheel?.CacheDefaults();
            }
        }

        void ApplySteering(float speedKmh, float deltaTime)
        {
            var speedFactor = Mathf.Clamp01(speedKmh / _carDefinition.SteerSpeedReferenceKmh);
            var maxAngle = Mathf.Lerp(
                _carDefinition.MaxSteerAngleLowSpeed,
                _carDefinition.MaxSteerAngleHighSpeed,
                speedFactor);

            var targetAngle = _input.Steer * maxAngle;
            _currentSteerAngle = Mathf.Lerp(
                _currentSteerAngle,
                targetAngle,
                deltaTime * _carDefinition.SteerResponse);

            foreach (var wheel in _wheels)
            {
                if (wheel != null && wheel.IsSteer && wheel.Collider != null)
                {
                    wheel.Collider.steerAngle = _currentSteerAngle;
                }
            }
        }

        void ApplyMotorTorque()
        {
            var throttle = Mathf.Clamp01(_input.Throttle);
            var torque = 0f;

            if (!_transmission.IsShifting)
            {
                var ratio = _transmission.GetCurrentRatio();
                if (!Mathf.Approximately(ratio, 0f))
                {
                    torque = _carDefinition.MaxMotorTorque * throttle * _nitro.TorqueMultiplier;
                    if (_transmission.GearIndex < 0)
                    {
                        torque = -torque;
                    }
                }
            }

            foreach (var wheel in _wheels)
            {
                if (wheel != null && wheel.IsMotor && wheel.Collider != null && ShouldDriveWheel(wheel))
                {
                    wheel.Collider.motorTorque = torque;
                }
            }
        }

        bool ShouldDriveWheel(VehicleWheel wheel)
        {
            if (!wheel.IsMotor)
            {
                return false;
            }

            return _carDefinition.DriveType switch
            {
                DriveType.AllWheelDrive => true,
                DriveType.RearWheelDrive => wheel.IsHandbrake,
                DriveType.FrontWheelDrive => wheel.IsSteer,
                _ => true
            };
        }

        void ApplyBrakes()
        {
            var brakeInput = Mathf.Clamp01(_input.Brake);
            var handbrake = _input.Handbrake;
            var engineBrake = _carDefinition.EngineBraking * (1f - Mathf.Clamp01(_input.Throttle));

            foreach (var wheel in _wheels)
            {
                if (wheel?.Collider == null || !wheel.IsBrake)
                {
                    continue;
                }

                var torque = brakeInput * _carDefinition.BrakeTorque + engineBrake;
                if (handbrake && wheel.IsHandbrake)
                {
                    torque = Mathf.Max(torque, _carDefinition.HandbrakeTorque);
                }

                wheel.Collider.brakeTorque = torque;
            }
        }

        void ApplyDriftFriction()
        {
            _maxSlip = 0f;
            var drifting = _input.Handbrake || Mathf.Abs(_input.Steer) > 0.35f;
            var friction = drifting
                ? _carDefinition.DriftSidewaysFriction
                : _carDefinition.NormalSidewaysFriction;

            if (_input.Handbrake)
            {
                friction *= _carDefinition.HandbrakeFrictionMultiplier;
            }

            foreach (var wheel in _wheels)
            {
                if (wheel?.Collider == null)
                {
                    continue;
                }

                wheel.SetSidewaysFrictionMultiplier(friction);
                wheel.Collider.GetGroundHit(out var hit);
                _maxSlip = Mathf.Max(_maxSlip, Mathf.Abs(hit.sidewaysSlip));
            }
        }

        void ApplyDownforce(float speedKmh)
        {
            if (speedKmh <= 1f)
            {
                return;
            }

            var force = _carDefinition.DownforceCoefficient * speedKmh * speedKmh;
            _rigidbody.AddForce(-transform.up * force, ForceMode.Force);
        }

        void UpdateWheelVisuals()
        {
            foreach (var wheel in _wheels)
            {
                wheel?.UpdateVisual();
            }
        }

        float CalculateDriveWheelRpm()
        {
            var rpmSum = 0f;
            var count = 0;

            foreach (var wheel in _wheels)
            {
                if (wheel?.Collider == null || !wheel.IsMotor)
                {
                    continue;
                }

                rpmSum += wheel.Collider.rpm;
                count++;
            }

            return count > 0 ? rpmSum / count : 0f;
        }

        float GetSpeedKmh() => _rigidbody.linearVelocity.magnitude * 3.6f;

        void UpdateTelemetry(float speedKmh)
        {
            var engineRpm = _transmission.CalculateEngineRpm();
            _telemetry = new VehicleTelemetryData
            {
                SpeedKmh = speedKmh,
                EngineRpm = engineRpm,
                GearIndex = _transmission.GearIndex,
                GearDisplay = _transmission.GetGearDisplay(),
                EngineLoad = Mathf.Clamp01(_input.Throttle + (_transmission.IsShifting ? 0.2f : 0f)),
                IsSkidding = _maxSlip > _carDefinition.DriftSlipThreshold,
                NitroFill = _nitro.Fill,
                NitroActive = _nitro.IsActive,
                HandbrakeActive = _input.Handbrake,
                IsReversing = _transmission.GearIndex < 0
            };
        }
    }
}
