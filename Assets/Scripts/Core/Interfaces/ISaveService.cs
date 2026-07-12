using System;
using CarXStreet.Core.Data;

namespace CarXStreet.Core.Interfaces
{
    /// <summary>
    /// Persistence contract for player profile, garage ownership, career, and per-car customization.
    /// </summary>
    public interface ISaveService : IGameService
    {
        PlayerSaveData Data { get; }
        bool IsLoaded { get; }

        void Load();
        void Save();

        bool OwnsCar(string carId);
        bool TryPurchaseCar(string carId, int price, out string error);
        bool CanAfford(int price);

        CarCustomizationSaveData GetOrCreateCustomization(string carId);
        void SetSelectedCar(string carId);
        string GetSelectedCarId();

        CareerSaveData Career { get; }
        void AddXp(int amount);
        void AddReputation(int amount);
        void UnlockCar(string carId);
        void UnlockPart(string partId);
        void UnlockDistrict(string districtId);
        void UnlockRace(string raceId);
        bool IsMissionCompleted(string missionId);
        bool IsBossDefeated(string bossId);
        bool IsDistrictUnlocked(string districtId);
        void CompleteMission(string missionId);
        RaceRecordSaveData GetOrCreateRaceRecord(string raceId);
        void ApplyRaceResult(string raceId, bool success, float raceTime, float driftScore, int stars, int position);

        event Action<PlayerSaveData> DataChanged;
    }
}
