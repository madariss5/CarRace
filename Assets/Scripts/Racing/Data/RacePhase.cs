namespace CarXStreet.Racing.Data
{
    /// <summary>
    /// High-level race session phases for UI and flow control.
    /// </summary>
    public enum RacePhase
    {
        Idle = 0,
        GridSpawn = 1,
        Countdown = 2,
        Racing = 3,
        Paused = 4,
        Finished = 5
    }
}
