namespace CarXStreet.Traffic.Data
{
    /// <summary>
    /// High-level driving states for the traffic AI state machine.
    /// </summary>
    public enum TrafficDrivingState
    {
        FollowLane = 0,
        Decelerating = 1,
        EmergencyBraking = 2,
        LaneChanging = 3,
        Overtaking = 4,
        WaitingAtLight = 5,
        Reversing = 6,
        Yielding = 7
    }
}
