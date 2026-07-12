using CarXStreet.Cars.Data;

namespace CarXStreet.Input.Interfaces
{
    /// <summary>
    /// Produces normalized driving input. Keyboard, gamepad, and mobile UI implement this contract.
    /// </summary>
    public interface IDrivingInputSource
    {
        /// <summary>Priority — higher values override lower when merging sources.</summary>
        int Priority { get; }

        /// <summary>Sample input without per-frame allocations.</summary>
        DrivingInputState ReadInput();
    }
}
