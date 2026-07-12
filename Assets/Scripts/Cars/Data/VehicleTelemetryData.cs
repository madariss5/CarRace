namespace CarXStreet.Cars.Data
{
    /// <summary>
    /// Read-only telemetry snapshot exposed to HUD, audio, and camera systems.
    /// </summary>
    public struct VehicleTelemetryData
    {
        /// <summary>Forward speed in km/h.</summary>
        public float SpeedKmh;

        /// <summary>Engine RPM used for gauge and audio pitch.</summary>
        public float EngineRpm;

        /// <summary>Current gear index. -1 = reverse, 0 = neutral, 1+ = forward gears.</summary>
        public int GearIndex;

        /// <summary>Display string for HUD (e.g. "R", "N", "3").</summary>
        public string GearDisplay;

        /// <summary>Normalized engine load 0-1 for audio blending.</summary>
        public float EngineLoad;

        /// <summary>True when rear wheels are slipping sideways (drift/skid).</summary>
        public bool IsSkidding;

        /// <summary>Normalized nitro tank fill 0-1.</summary>
        public float NitroFill;

        /// <summary>True while nitro is actively boosting.</summary>
        public bool NitroActive;

        /// <summary>True when handbrake is engaged.</summary>
        public bool HandbrakeActive;

        /// <summary>True when vehicle is in reverse gear.</summary>
        public bool IsReversing;
    }
}
