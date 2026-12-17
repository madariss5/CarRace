using CarXStreet.Cars.Data;
using CarXStreet.Cars.Interfaces;
using CarXStreet.Cars.Integration;
using CarXStreet.Cars.Physics;
using CarXStreet.Core.Interfaces;
using CarXStreet.Input;
using CarXStreet.Utilities.Constants;
using CarXStreet.UI.Mobile;
using UnityEngine.SceneManagement;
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
        float _touchSteering;
        bool _touchThrottle;
        bool _touchBrake;
        bool _touchHandbrake;
        bool _touchNitro;
        GameObject _touchHud;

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

        void Start()
        {
            if (_cameraRig == null)
                _cameraRig = FindFirstObjectByType<CarXStreet.Camera.VehicleCameraRig>();

            if (_vehicle == null || !Application.isMobilePlatform) return;
            // Keep a scene's authored driving UI if it has controls.
            var authoredControls = FindFirstObjectByType<MobileDrivingControlsView>();
            if (authoredControls != null && authoredControls.transform.childCount > 0) return;

            System.Action camera = _cameraRig == null ? null : _cameraRig.CycleView;
            System.Action garage = SceneUtility.GetBuildIndexByScenePath("Assets/Scenes/Garage.unity") >= 0
                ? () => SceneManager.LoadScene("Assets/Scenes/Garage")
                : null;
            _touchHud = MobileDriveHud.Create(transform,
                value => _touchSteering = value,
                value => _touchThrottle = value > 0f,
                value => _touchBrake = value > 0f,
                value => _touchHandbrake = value > 0f,
                value => _touchNitro = value > 0f,
                camera, garage);
        }

        void OnDisable()
        {
            _touchSteering = 0f;
            _touchThrottle = _touchBrake = _touchHandbrake = _touchNitro = false;
            if (_touchHud != null) _touchHud.SetActive(false);
            _lastInput = DrivingInputState.Zero;
            _vehicle?.ApplyInput(in _lastInput);
        }

        void OnEnable()
        {
            if (_touchHud != null) _touchHud.SetActive(true);
        }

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
            if (_touchHud != null)
            {
                if (Mathf.Abs(_touchSteering) > 0.01f) _lastInput.Steer = _touchSteering;
                if (_touchThrottle) _lastInput.Throttle = 1f;
                _lastInput.Handbrake |= _touchHandbrake;
                _lastInput.Nitro |= _touchNitro;

                if (_touchBrake)
                {
                    var telemetry = _vehicle.Telemetry;
                    var velocity = _vehicle.Rigidbody != null ? _vehicle.Rigidbody.linearVelocity : Vector3.zero;
                    var longitudinalSpeed = Vector3.Dot(velocity, transform.forward) * 3.6f;
                    bool canReverse = !_touchThrottle && (longitudinalSpeed < -1f || telemetry.SpeedKmh <= 2f);
                    _lastInput.Reverse = canReverse;
                    _lastInput.Throttle = canReverse ? 1f : 0f;
                    _lastInput.Brake = canReverse ? 0f : 1f;
                    _lastInput.Nitro = false;
                }
            }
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


