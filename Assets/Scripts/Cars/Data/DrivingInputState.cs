namespace CarXStreet.Cars.Data
{
    /// <summary>
    /// Normalized driving commands produced by input providers (keyboard, gamepad, mobile).
    /// All scalar values are in range [-1, 1] unless noted otherwise.
    /// </summary>
    public struct DrivingInputState
    {
        /// <summary>Steering axis. -1 = full left, +1 = full right.</summary>
        public float Steer;

        /// <summary>Throttle axis. 0 = none, 1 = full accelerator.</summary>
        public float Throttle;

        /// <summary>Brake axis. 0 = none, 1 = full brake pedal.</summary>
        public float Brake;

        /// <summary>Handbrake held — enables drift and rear-wheel lock.</summary>
        public bool Handbrake;

        /// <summary>Reverse intent — shifts to reverse gear or applies reverse torque.</summary>
        public bool Reverse;

        /// <summary>Nitro boost activation.</summary>
        public bool Nitro;

        /// <summary>Manual transmission — request upshift this frame.</summary>
        public bool ShiftUp;

        /// <summary>Manual transmission — request downshift this frame.</summary>
        public bool ShiftDown;

        /// <summary>Cycle camera view (Follow → Hood → Cockpit).</summary>
        public bool SwitchCamera;

        /// <summary>Toggle automatic/manual transmission.</summary>
        public bool ToggleTransmission;

        public static DrivingInputState Zero => default;
    }
}
