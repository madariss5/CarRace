using CarXStreet.Cars.Data;
using CarXStreet.Cars.ScriptableObjects;
using UnityEngine;

namespace CarXStreet.Cars.Physics
{
    /// <summary>
    /// Handles automatic and manual gear selection with RPM-based shift logic.
    /// </summary>
    public sealed class TransmissionController
    {
        readonly CarDefinition _definition;
        TransmissionMode _mode;
        int _gearIndex;
        float _shiftTimer;
        float _wheelRpm;

        public TransmissionController(CarDefinition definition)
        {
            _definition = definition;
            _mode = definition != null ? definition.DefaultTransmission : TransmissionMode.Automatic;
            _gearIndex = 1;
        }

        public TransmissionMode Mode => _mode;
        public int GearIndex => _gearIndex;
        public bool IsShifting => _shiftTimer > 0f;

        public void SetMode(TransmissionMode mode) => _mode = mode;

        /// <summary>Update gear state from wheel RPM and driver shift requests.</summary>
        public void Tick(float deltaTime, float wheelRpm, in DrivingInputState input, float speedKmh)
        {
            _wheelRpm = Mathf.Abs(wheelRpm);
            _shiftTimer = Mathf.Max(0f, _shiftTimer - deltaTime);

            if (input.Reverse && speedKmh <= _definition.ReverseEngageSpeedKmh)
            {
                _gearIndex = -1;
                return;
            }

            if (_gearIndex < 0 && input.Throttle > 0.1f && !input.Reverse)
            {
                _gearIndex = 1;
            }

            if (_mode == TransmissionMode.Manual)
            {
                HandleManualShift(input);
            }
            else
            {
                HandleAutomaticShift();
            }
        }

        void HandleManualShift(in DrivingInputState input)
        {
            if (_shiftTimer > 0f)
            {
                return;
            }

            var maxGear = _definition.ForwardGearRatios.Length;
            if (input.ShiftUp && _gearIndex > 0 && _gearIndex < maxGear)
            {
                _gearIndex++;
                _shiftTimer = _definition.ShiftDelay;
            }
            else if (input.ShiftDown && _gearIndex > 1)
            {
                _gearIndex--;
                _shiftTimer = _definition.ShiftDelay;
            }
        }

        void HandleAutomaticShift()
        {
            if (_shiftTimer > 0f || _gearIndex <= 0)
            {
                return;
            }

            var engineRpm = CalculateEngineRpm();
            var maxGear = _definition.ForwardGearRatios.Length;

            if (engineRpm > _definition.AutoShiftUpRpm && _gearIndex < maxGear)
            {
                _gearIndex++;
                _shiftTimer = _definition.ShiftDelay;
            }
            else if (engineRpm < _definition.AutoShiftDownRpm && _gearIndex > 1)
            {
                _gearIndex--;
                _shiftTimer = _definition.ShiftDelay;
            }
        }

        /// <summary>Current gear ratio including final drive. Returns negative for reverse.</summary>
        public float GetCurrentRatio()
        {
            if (_gearIndex < 0)
            {
                return -_definition.ReverseGearRatio * _definition.FinalDriveRatio;
            }

            if (_gearIndex == 0)
            {
                return 0f;
            }

            var index = Mathf.Clamp(_gearIndex - 1, 0, _definition.ForwardGearRatios.Length - 1);
            return _definition.ForwardGearRatios[index] * _definition.FinalDriveRatio;
        }

        public float CalculateEngineRpm()
        {
            if (_gearIndex == 0)
            {
                return _definition.IdleRpm;
            }

            var ratio = Mathf.Abs(GetCurrentRatio());
            if (ratio <= 0.001f)
            {
                return _definition.IdleRpm;
            }

            return Mathf.Clamp(_wheelRpm * ratio, _definition.IdleRpm, _definition.MaxRpm);
        }

        public string GetGearDisplay()
        {
            return _gearIndex switch
            {
                -1 => "R",
                0 => "N",
                _ => _gearIndex.ToString()
            };
        }
    }
}
