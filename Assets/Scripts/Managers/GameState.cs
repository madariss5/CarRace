namespace CarXStreet.Managers
{
    /// <summary>
    /// High-level application states. Drives UI visibility and system activation.
    /// </summary>
    public enum GameState
    {
        Bootstrapping,
        MainMenu,
        Garage,
        OpenWorld,
        Racing,
        Career,
        Paused,
        Loading
    }
}
