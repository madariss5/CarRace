using CarXStreet.Cars.Data;
using CarXStreet.Cars.Interfaces;
using CarXStreet.Cars.Integration;
using CarXStreet.Cars.Physics;
using CarXStreet.Core.Interfaces;
using CarXStreet.Input;
using CarXStreet.Utilities.Constants;
using UnityEngine;

namespace CarXStreet.Player
{
    /// <summary>
    /// Player-facing vehicle orchestrator. Reads input, drives IVehicleController, handles transmission/camera requests.
    /// Attach to the player vehicle root prefab alongside the motor/bridge components.
    /// </summary>
    [DisallowMultipleComponent]
    public sealed class PlayerVehicleController : MonoBehaviour, IInitializable
    {
        [Header("Vehicle")]
        [Tooltip("Primary vehicle interface — native motor or imported asset bridge.")]
        [SerializeField] MonoBehaviour _vehicleComponent;
        [SerializeField] WheelColliderVehicleMotor _motorFallback;
        [SerializeField] ImportedRacingVehicleBridge _bridgeFallback;

        [Header("Input")]
        [SerializeField] InputService _inputService;
        [SerializeField] bool _useServiceLocatorInput = true;

        [Header("Transmission")]
        [SerializeField] TransmissionMode _startingMode = TransmissionMode.Automatic;
        [SerializeField] bool _allowRuntimeModeToggle = true;

        [Header("Camera")]
        [Tooltip("Optional camera rig implementing view switching.")]
        [SerializeField] MonoBehaviour _cameraRigComponent;

        IVehicleController _vehicle;
        IPlayerCameraRig _cameraRig;
        DrivingInputState _lastInput;
        bool _toggleTransmissionRequested;

        public IVehicleController Vehicle => _vehicle;
        public DrivingInputState LastInput => _lastInput;

        public void Initialize()
        {
            ResolveVehicle();
            ResolveCamera();
            ApplyTagAndLayer();

            if (_vehicle != null)
            {
                _vehicle.SetTransmissionMode(_startingMode);
            }
        }

        void Awake() => Initialize();

        void Update()
        {
            ReadAndApplyInput();
            HandleMetaInput();
        }

        void ReadAndApplyInput()
        {
            if (_vehicle == null)
            {
                return;
            }

            _lastInput = ReadInput();
            _vehicle.ApplyInput(in _lastInput);

            if (_lastInput.SwitchCamera)
            {
                _cameraRig?.CycleView();
            }

            if (_lastInput.ToggleTransmission)
            {
                RequestTransmissionToggle();
            }
        }

        void HandleMetaInput()
        {
            if (!_allowRuntimeModeToggle || _vehicle == null)
            {
                return;
            }

            if (_toggleTransmissionRequested)
            {
                _toggleTransmissionRequested = false;
                var next = _vehicle.TransmissionMode == TransmissionMode.Automatic
                    ? TransmissionMode.Manual
                    : TransmissionMode.Automatic;
                _vehicle.SetTransmissionMode(next);
            }
        }

        DrivingInputState ReadInput()
        {
            if (_inputService != null)
            {
                return _inputService.ReadDrivingInput();
            }

            if (_useServiceLocatorInput && Core.DI.ServiceLocator.TryGet<InputService>(out var service))
            {
                return service.ReadDrivingInput();
            }

            return DrivingInputState.Zero;
        }

        void ResolveVehicle()
        {
            if (_vehicleComponent is IVehicleController fromField)
            {
                _vehicle = fromField;
                return;
            }

            _bridgeFallback ??= GetComponent<ImportedRacingVehicleBridge>();
            if (_bridgeFallback != null)
            {
                _vehicle = _bridgeFallback;
                return;
            }

            _motorFallback ??= GetComponent<WheelColliderVehicleMotor>();
            _vehicle = _motorFallback;
        }

        void ResolveCamera()
        {
            if (_cameraRigComponent is IPlayerCameraRig rig)
            {
                _cameraRig = rig;
            }
        }

        void ApplyTagAndLayer()
        {
            gameObject.tag = GameTags.PlayerVehicle;
            gameObject.layer = LayerMask.NameToLayer(GameLayers.PlayerVehicle);
        }

        /// <summary>Called from UI or input when transmission toggle is pressed.</summary>
        public void RequestTransmissionToggle() => _toggleTransmissionRequested = true;

        /// <summary>Bind a different car definition at runtime (garage flow).</summary>
        public void SetCarDefinition(Cars.ScriptableObjects.CarDefinition definition)
        {
            if (_vehicle is WheelColliderVehicleMotor motor)
            {
                motor.SetCarDefinition(definition);
            }
        }
    }
}
