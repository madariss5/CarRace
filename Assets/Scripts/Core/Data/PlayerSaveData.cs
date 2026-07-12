using System;

namespace CarXStreet.Core.Data
{
    /// <summary>
    /// Root player profile saved as JSON under persistent data path.
    /// </summary>
    [Serializable]
    public sealed class PlayerSaveData
    {
        public int Currency = 75000;
        public string SelectedCarId = "sport_01";
        public string[] OwnedCarIds = { "sport_01" };
        public CarCustomizationSaveData[] CarCustomizations = Array.Empty<CarCustomizationSaveData>();
        public string[] DiscoveredFastTravelIds = { "garage", "city_center" };
        public float LastSpawnX;
        public float LastSpawnY;
        public float LastSpawnZ;
        public float LastSpawnYaw;
        public CareerSaveData Career = new();

        public static PlayerSaveData CreateDefault() => new();
    }
}
