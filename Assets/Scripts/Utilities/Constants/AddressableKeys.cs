namespace CarXStreet.Utilities.Constants
{
    /// <summary>
    /// Addressable asset addresses. Keep in sync with Addressables groups.
    /// </summary>
    public static class AddressableKeys
    {
        public const string ScenesGroup = "Scenes";
        public const string CarsGroup = "Cars";
        public const string EnvironmentGroup = "Environment";
        public const string UIGroup = "UI";
        public const string AudioGroup = "Audio";

        public static string Scene(string sceneName) => $"Scenes/{sceneName}";
        public static string Car(string carId) => $"Cars/{carId}";
        public static string EnvironmentChunk(string chunkId) => $"Environment/{chunkId}";
        public static string TrafficVehicle(string vehicleId) => $"Traffic/{vehicleId}";
        public static string PoliceVehicle(string vehicleId) => $"Police/{vehicleId}";
        public static string WorldPoi(string poiId) => $"World/POI/{poiId}";
    }
}
