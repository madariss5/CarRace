using UnityEngine;

namespace CarXStreet.Utilities.Constants
{
    /// <summary>
    /// Layer indices matching Project Settings → Tags and Layers.
    /// Use with LayerMask.GetMask() or gameObject.layer assignment.
    /// </summary>
    public static class GameLayers
    {
        public const string Default = "Default";
        public const string Player = "Player";
        public const string PlayerVehicle = "PlayerVehicle";
        public const string AIVehicle = "AIVehicle";
        public const string Traffic = "Traffic";
        public const string Environment = "Environment";
        public const string Road = "Road";
        public const string Building = "Building";
        public const string Ground = "Ground";
        public const string Obstacle = "Obstacle";
        public const string Pickup = "Pickup";
        public const string Trigger = "Trigger";
        public const string Minimap = "Minimap";
        public const string VFX = "VFX";
        public const string Police = "Police";
        public const string Pedestrian = "Pedestrian";

        public static int PlayerMask => LayerMask.GetMask(Player);
        public static int VehicleMask => LayerMask.GetMask(PlayerVehicle, AIVehicle, Traffic);
        public static int WorldMask => LayerMask.GetMask(Environment, Road, Building, Ground, Obstacle);
    }
}
