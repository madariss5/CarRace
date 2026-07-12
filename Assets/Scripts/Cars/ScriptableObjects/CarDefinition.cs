using CarXStreet.Cars.Data;
using UnityEngine;

namespace CarXStreet.Cars.ScriptableObjects
{
    /// <summary>
    /// Designer-tunable vehicle specification. Assign per car prefab — no hardcoded tuning in code.
    /// </summary>
    [CreateAssetMenu(fileName = "CarDefinition", menuName = "CarXStreet/Cars/Car Definition")]
    public sealed class CarDefinition : ScriptableObject
    {
        [Header("Identity")]
        [SerializeField] string _displayName = "Sport Car";
        [SerializeField] DriveType _driveType = DriveType.RearWheelDrive;

        [Header("Engine")]
        [SerializeField, Min(50f)] float _maxMotorTorque = 2200f;
        [SerializeField, Min(500f)] float _maxRpm = 7500f;
        [SerializeField, Min(500f)] float _idleRpm = 900f;
        [SerializeField, Min(1f)] float _engineBraking = 120f;

        [Header("Transmission")]
        [SerializeField] TransmissionMode _defaultTransmission = TransmissionMode.Automatic;
        [SerializeField] float[] _forwardGearRatios = { 3.2f, 2.1f, 1.5f, 1.1f, 0.9f, 0.75f };
        [SerializeField, Min(0.1f)] float _reverseGearRatio = 3.0f;
        [SerializeField, Min(0.1f)] float _finalDriveRatio = 3.7f;
        [SerializeField, Min(100f)] float _autoShiftUpRpm = 6500f;
        [SerializeField, Min(100f)] float _autoShiftDownRpm = 2800f;
        [SerializeField, Min(0.05f)] float _shiftDelay = 0.25f;

        [Header("Steering")]
        [SerializeField, Range(10f, 45f)] float _maxSteerAngleLowSpeed = 35f;
        [SerializeField, Range(5f, 25f)] float _maxSteerAngleHighSpeed = 12f;
        [SerializeField, Min(10f)] float _steerSpeedReferenceKmh = 120f;
        [SerializeField, Min(1f)] float _steerResponse = 8f;

        [Header("Brakes")]
        [SerializeField, Min(100f)] float _brakeTorque = 3200f;
        [SerializeField, Min(100f)] float _handbrakeTorque = 4500f;
        [SerializeField, Min(1f)] float _reverseEngageSpeedKmh = 5f;

        [Header("Nitro")]
        [SerializeField, Min(1f)] float _nitroTorqueMultiplier = 1.65f;
        [SerializeField, Min(0.5f)] float _nitroDuration = 3f;
        [SerializeField, Min(1f)] float _nitroRechargeRate = 0.2f;
        [SerializeField, Min(0f)] float _nitroDrainRate = 1f;

        [Header("Drift")]
        [SerializeField, Range(0.1f, 1f)] float _normalSidewaysFriction = 1f;
        [SerializeField, Range(0.05f, 1f)] float _driftSidewaysFriction = 0.45f;
        [SerializeField, Range(0.1f, 1f)] float _handbrakeFrictionMultiplier = 0.35f;
        [SerializeField, Min(0.5f)] float _driftSlipThreshold = 0.35f;

        [Header("Wheels — Motor & Brake")]
        [SerializeField, Min(0.1f)] float _wheelRadius = 0.34f;
        [SerializeField, Min(0.1f)] float _wheelMass = 20f;
        [SerializeField, Min(0.1f)] float _suspensionDistance = 0.18f;
        [SerializeField, Min(1000f)] float _suspensionSpring = 35000f;
        [SerializeField, Min(100f)] float _suspensionDamper = 4500f;

        [Header("Body")]
        [SerializeField, Min(100f)] float _vehicleMass = 1350f;
        [SerializeField] Vector3 _centerOfMassOffset = new(0f, -0.35f, 0.1f);
        [SerializeField, Range(0f, 1f)] float _downforceCoefficient = 0.08f;

        public string DisplayName => _displayName;
        public DriveType DriveType => _driveType;
        public float MaxMotorTorque => _maxMotorTorque;
        public float MaxRpm => _maxRpm;
        public float IdleRpm => _idleRpm;
        public float EngineBraking => _engineBraking;
        public TransmissionMode DefaultTransmission => _defaultTransmission;
        public float[] ForwardGearRatios => _forwardGearRatios;
        public float ReverseGearRatio => _reverseGearRatio;
        public float FinalDriveRatio => _finalDriveRatio;
        public float AutoShiftUpRpm => _autoShiftUpRpm;
        public float AutoShiftDownRpm => _autoShiftDownRpm;
        public float ShiftDelay => _shiftDelay;
        public float MaxSteerAngleLowSpeed => _maxSteerAngleLowSpeed;
        public float MaxSteerAngleHighSpeed => _maxSteerAngleHighSpeed;
        public float SteerSpeedReferenceKmh => _steerSpeedReferenceKmh;
        public float SteerResponse => _steerResponse;
        public float BrakeTorque => _brakeTorque;
        public float HandbrakeTorque => _handbrakeTorque;
        public float ReverseEngageSpeedKmh => _reverseEngageSpeedKmh;
        public float NitroTorqueMultiplier => _nitroTorqueMultiplier;
        public float NitroDuration => _nitroDuration;
        public float NitroRechargeRate => _nitroRechargeRate;
        public float NitroDrainRate => _nitroDrainRate;
        public float NormalSidewaysFriction => _normalSidewaysFriction;
        public float DriftSidewaysFriction => _driftSidewaysFriction;
        public float HandbrakeFrictionMultiplier => _handbrakeFrictionMultiplier;
        public float DriftSlipThreshold => _driftSlipThreshold;
        public float WheelRadius => _wheelRadius;
        public float WheelMass => _wheelMass;
        public float SuspensionDistance => _suspensionDistance;
        public float SuspensionSpring => _suspensionSpring;
        public float SuspensionDamper => _suspensionDamper;
        public float VehicleMass => _vehicleMass;
        public Vector3 CenterOfMassOffset => _centerOfMassOffset;
        public float DownforceCoefficient => _downforceCoefficient;
    }
}
