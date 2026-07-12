using CarXStreet.Cars.Data;

namespace CarXStreet.Cars.Interfaces
{
    /// <summary>
    /// Contract for any drivable vehicle implementation (custom physics or imported asset adapter).
    /// </summary>
    public interface IVehicleController
    {
        /// <summary>Latest telemetry for HUD and audio.</summary>
        VehicleTelemetryData Telemetry { get; }

        /// <summary>Apply normalized driving input for the current physics frame.</summary>
        void ApplyInput(in DrivingInputState input);

        /// <summary>Toggle between automatic and manual transmission.</summary>
        void SetTransmissionMode(TransmissionMode mode);

        /// <summary>Current transmission mode.</summary>
        TransmissionMode TransmissionMode { get; }

        /// <summary>Root transform used for camera follow targets.</summary>
        UnityEngine.Transform Transform { get; }

        /// <summary>Primary rigidbody driving the vehicle.</summary>
        UnityEngine.Rigidbody Rigidbody { get; }
    }
}
