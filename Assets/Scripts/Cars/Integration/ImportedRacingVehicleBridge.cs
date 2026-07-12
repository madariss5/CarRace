using CarXStreet.Cars.Data;
using CarXStreet.Cars.Interfaces;
using CarXStreet.Cars.Physics;
using UnityEngine;

namespace CarXStreet.Cars.Integration
{
    /// <summary>
    /// Bridge for imported third-party racing assets. Assign the external controller component;
    /// this adapter forwards input and exposes <see cref="IVehicleController"/> to the rest of the game.
    /// When no external motor is assigned, falls back to <see cref="WheelColliderVehicleMotor"/>.
    /// </summary>
    [DisallowMultipleComponent]
    public sealed class ImportedRacingVehicleBridge : MonoBehaviour, IVehicleController
    {
        [Header("Imported Asset")]
        [Tooltip("Optional MonoBehaviour from imported racing package that accepts public drive API.")]
        [SerializeField] MonoBehaviour _importedController;

        [Header("Fallback")]
        [SerializeField] WheelColliderVehicleMotor _nativeMotor;

        IVehicleController _activeController;

        public VehicleTelemetryData Telemetry => _activeController.Telemetry;
        public TransmissionMode TransmissionMode => _activeController.TransmissionMode;
        public Transform Transform => _activeController.Transform;
        public Rigidbody Rigidbody => _activeController.Rigidbody;

        void Awake()
        {
            _nativeMotor ??= GetComponent<WheelColliderVehicleMotor>();
            _activeController = ResolveController();
        }

        IVehicleController ResolveController()
        {
            if (_importedController != null && _importedController is IVehicleController importedVehicle)
            {
                return importedVehicle;
            }

            if (_nativeMotor != null)
            {
                return _nativeMotor;
            }

            Debug.LogError("[ImportedRacingVehicleBridge] No IVehicleController implementation found.", this);
            return _nativeMotor;
        }

        public void ApplyInput(in DrivingInputState input) => _activeController?.ApplyInput(in input);

        public void SetTransmissionMode(TransmissionMode mode) =>
            _activeController?.SetTransmissionMode(mode);

        /// <summary>Rebind after swapping imported prefab at runtime.</summary>
        public void RebindImportedController(MonoBehaviour importedController)
        {
            _importedController = importedController;
            _activeController = ResolveController();
        }
    }
}
