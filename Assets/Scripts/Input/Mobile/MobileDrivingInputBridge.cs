using CarXStreet.Cars.Data;
using CarXStreet.Input.Interfaces;
using UnityEngine;

namespace CarXStreet.Input.Mobile
{
    /// <summary>
    /// Touch-driven input bridge. UI buttons call public setters via UnityEvents — no code coupling to UI assembly.
    /// </summary>
    [DisallowMultipleComponent]
    public sealed class MobileDrivingInputBridge : MonoBehaviour, IDrivingInputSource
    {
        [SerializeField] int _priority = 50;
        [SerializeField] bool _autoDetectMobile = true;

        float _steer;
        float _throttle;
        float _brake;
        bool _handbrake;
        bool _reverse;
        bool _nitro;
        bool _shiftUp;
        bool _shiftDown;
        bool _switchCamera;
        bool _enabledOnMobile;

        public int Priority => _priority;

        void Awake()
        {
            _enabledOnMobile = !_autoDetectMobile || Application.isMobilePlatform;
        }

        public DrivingInputState ReadInput()
        {
            if (!_enabledOnMobile)
            {
                return DrivingInputState.Zero;
            }

            var state = new DrivingInputState
            {
                Steer = Mathf.Clamp(_steer, -1f, 1f),
                Throttle = Mathf.Clamp01(_throttle),
                Brake = Mathf.Clamp01(_brake),
                Handbrake = _handbrake,
                Reverse = _reverse,
                Nitro = _nitro,
                ShiftUp = _shiftUp,
                ShiftDown = _shiftDown,
                SwitchCamera = _switchCamera
            };

            _shiftUp = false;
            _shiftDown = false;
            _switchCamera = false;
            return state;
        }

        public void SetSteer(float value) => _steer = value;
        public void SetThrottle(float value) => _throttle = value;
        public void SetBrake(float value) => _brake = value;
        public void SetHandbrake(bool value) => _handbrake = value;
        public void SetReverse(bool value) => _reverse = value;
        public void SetNitro(bool value) => _nitro = value;
        public void OnShiftUp() => _shiftUp = true;
        public void OnShiftDown() => _shiftDown = true;
        public void OnSwitchCamera() => _switchCamera = true;
    }
}
