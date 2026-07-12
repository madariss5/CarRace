using CarXStreet.Cars.Data;
using CarXStreet.Core.DI;
using CarXStreet.Core.Interfaces;
using CarXStreet.Input.Interfaces;
using UnityEngine;
using UnityEngine.InputSystem;

namespace CarXStreet.Input
{
    /// <summary>
    /// Reads keyboard/gamepad driving actions from a configurable InputActionAsset.
    /// </summary>
    [DisallowMultipleComponent]
    public sealed class DrivingInputReader : MonoBehaviour, IDrivingInputSource, IGameService, IInitializable
    {
        [SerializeField] InputActionAsset _inputActions;
        [SerializeField] string _actionMapName = "Driving";
        [SerializeField] bool _registerAsService = true;
        [SerializeField] int _priority = 10;

        InputActionMap _map;
        InputAction _steer;
        InputAction _throttle;
        InputAction _brake;
        InputAction _handbrake;
        InputAction _reverse;
        InputAction _nitro;
        InputAction _shiftUp;
        InputAction _shiftDown;
        InputAction _switchCamera;
        InputAction _toggleTransmission;

        public int Priority => _priority;
        public InputAction ToggleTransmissionAction => _toggleTransmission;

        public void Initialize()
        {
            BindActions();
            if (_registerAsService)
            {
                ServiceLocator.Registry.Register<IDrivingInputSource>(this);
            }
        }

        void Awake() => Initialize();

        void OnEnable()
        {
            BindActions();
            _map?.Enable();
        }

        void OnDisable() => _map?.Disable();

        void BindActions()
        {
            if (_inputActions == null)
            {
                return;
            }

            _map = _inputActions.FindActionMap(_actionMapName, true);
            _steer = _map.FindAction("Steer", true);
            _throttle = _map.FindAction("Throttle", true);
            _brake = _map.FindAction("Brake", true);
            _handbrake = _map.FindAction("Handbrake", true);
            _reverse = _map.FindAction("Reverse", true);
            _nitro = _map.FindAction("Nitro", true);
            _shiftUp = _map.FindAction("ShiftUp", true);
            _shiftDown = _map.FindAction("ShiftDown", true);
            _switchCamera = _map.FindAction("SwitchCamera", true);
            _toggleTransmission = _map.FindAction("ToggleTransmission", true);
        }

        public DrivingInputState ReadInput()
        {
            if (_map == null)
            {
                return DrivingInputState.Zero;
            }

            return new DrivingInputState
            {
                Steer = _steer.ReadValue<float>(),
                Throttle = ReadAxis01(_throttle),
                Brake = ReadAxis01(_brake),
                Handbrake = _handbrake.IsPressed(),
                Reverse = _reverse.IsPressed(),
                Nitro = _nitro.IsPressed(),
                ShiftUp = _shiftUp.WasPressedThisFrame(),
                ShiftDown = _shiftDown.WasPressedThisFrame(),
                SwitchCamera = _switchCamera.WasPressedThisFrame(),
                ToggleTransmission = _toggleTransmission.WasPressedThisFrame()
            };
        }

        static float ReadAxis01(InputAction action)
        {
            if (action == null)
            {
                return 0f;
            }

            var value = action.ReadValue<float>();
            return value > 1f ? Mathf.Clamp01(value) : (value > 0f ? 1f : 0f);
        }
    }
}
