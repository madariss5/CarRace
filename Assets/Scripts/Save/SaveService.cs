using System;
using System.Collections.Generic;
using System.IO;
using CarXStreet.Core.DI;
using CarXStreet.Core.Interfaces;
using CarXStreet.Core.Data;
using UnityEngine;

namespace CarXStreet.Save
{
    /// <summary>
    /// JSON persistence for garage ownership, currency, and customization. Mobile-friendly single-file save.
    /// </summary>
    public sealed class SaveService : MonoBehaviour, ISaveService, IInitializable
    {
        const string SaveFileName = "player_profile.json";

        [SerializeField] bool _autoLoadOnInitialize = true;
        [SerializeField] bool _registerInServiceLocator = true;

        PlayerSaveData _data;
        readonly Dictionary<string, CarCustomizationSaveData> _customizationLookup = new();

        public PlayerSaveData Data => _data;
        public bool IsLoaded => _data != null;
        public event Action<PlayerSaveData> DataChanged;

        string SaveFilePath => Path.Combine(Application.persistentDataPath, SaveFileName);

        public void Initialize()
        {
            if (_registerInServiceLocator)
            {
                ServiceLocator.Registry.Register<ISaveService>(this);
            }

            if (_autoLoadOnInitialize)
            {
                Load();
            }
        }

        void Awake() => Initialize();

        public void Load()
        {
            _data = TryReadProfile(SaveFilePath) ?? TryReadProfile(SaveFilePath + ".bak");
            bool newProfile = _data == null;
            _data ??= PlayerSaveData.CreateDefault();
            RebuildCustomizationLookup();
            if (newProfile && !File.Exists(SaveFilePath) && !File.Exists(SaveFilePath + ".bak"))
                Save();
            EnsureCareerData();
            DataChanged?.Invoke(_data);
        }

        static PlayerSaveData TryReadProfile(string path)
        {
            if (!File.Exists(path)) return null;
            try { return JsonUtility.FromJson<PlayerSaveData>(File.ReadAllText(path)); }
            catch (Exception ex)
            {
                Debug.LogWarning($"[SaveService] Cannot read {Path.GetFileName(path)}: {ex.Message}");
                return null;
            }
        }

        public void Save()
        {
            if (_data == null)
            {
                return;
            }

            SyncCustomizationArray();
            var json = JsonUtility.ToJson(_data, true);
            var temp = SaveFilePath + ".tmp";
            Directory.CreateDirectory(Application.persistentDataPath);
            File.WriteAllText(temp, json);
            if (File.Exists(SaveFilePath))
                File.Replace(temp, SaveFilePath, SaveFilePath + ".bak");
            else
                File.Move(temp, SaveFilePath);
            DataChanged?.Invoke(_data);
        }

        public bool OwnsCar(string carId)
        {
            if (_data?.OwnedCarIds == null || string.IsNullOrEmpty(carId))
            {
                return false;
            }

            foreach (var owned in _data.OwnedCarIds)
            {
                if (owned == carId)
                {
                    return true;
                }
            }

            return false;
        }

        public bool CanAfford(int price) => _data != null && price >= 0 && _data.Currency >= price;

        public bool TryPurchaseCar(string carId, int price, out string error)
        {
            error = string.Empty;
            if (string.IsNullOrEmpty(carId))
            {
                error = "Invalid car.";
                return false;
            }

            if (OwnsCar(carId))
            {
                error = "Already owned.";
                return false;
            }

            if (!CanAfford(price))
            {
                error = "Not enough currency.";
                return false;
            }

            _data.Currency -= price;
            var owned = new List<string>(_data.OwnedCarIds ?? Array.Empty<string>()) { carId };
            _data.OwnedCarIds = owned.ToArray();
            GetOrCreateCustomization(carId);
            Save();
            return true;
        }

        public CarCustomizationSaveData GetOrCreateCustomization(string carId)
        {
            if (_customizationLookup.TryGetValue(carId, out var existing))
            {
                return existing;
            }

            var created = new CarCustomizationSaveData { CarId = carId };
            _customizationLookup[carId] = created;
            return created;
        }

        public void SetSelectedCar(string carId)
        {
            if (_data == null || string.IsNullOrEmpty(carId))
            {
                return;
            }

            _data.SelectedCarId = carId;
            Save();
        }

        public string GetSelectedCarId() => _data?.SelectedCarId ?? string.Empty;

        public CareerSaveData Career
        {
            get
            {
                EnsureCareerData();
                return _data.Career;
            }
        }

        public void AddXp(int amount)
        {
            EnsureCareerData();
            _data.Career.PlayerXp += Mathf.Max(0, amount);
            while (_data.Career.PlayerXp >= XpForNextLevel(_data.Career.PlayerLevel))
            {
                _data.Career.PlayerXp -= XpForNextLevel(_data.Career.PlayerLevel);
                _data.Career.PlayerLevel++;
            }

            Save();
        }

        public void AddReputation(int amount)
        {
            EnsureCareerData();
            _data.Career.Reputation += Mathf.Max(0, amount);
            Save();
        }

        public void UnlockCar(string carId)
        {
            if (string.IsNullOrEmpty(carId) || OwnsCar(carId))
            {
                return;
            }

            var owned = new List<string>(_data.OwnedCarIds ?? Array.Empty<string>()) { carId };
            _data.OwnedCarIds = owned.ToArray();
            GetOrCreateCustomization(carId);
            Save();
        }

        public void UnlockPart(string partId)
        {
            if (string.IsNullOrEmpty(partId) || ContainsId(_data.Career.UnlockedPartIds, partId))
            {
                return;
            }

            _data.Career.UnlockedPartIds = AppendId(_data.Career.UnlockedPartIds, partId);
            Save();
        }

        public void UnlockDistrict(string districtId)
        {
            if (string.IsNullOrEmpty(districtId) || IsDistrictUnlocked(districtId))
            {
                return;
            }

            _data.Career.UnlockedDistrictIds = AppendId(_data.Career.UnlockedDistrictIds, districtId);
            Save();
        }

        public void UnlockRace(string raceId)
        {
            if (string.IsNullOrEmpty(raceId) || ContainsId(_data.Career.UnlockedRaceIds, raceId))
            {
                return;
            }

            _data.Career.UnlockedRaceIds = AppendId(_data.Career.UnlockedRaceIds, raceId);
            Save();
        }

        public bool IsMissionCompleted(string missionId) => ContainsId(_data?.Career?.CompletedMissionIds, missionId);

        public bool IsBossDefeated(string bossId) => ContainsId(_data?.Career?.DefeatedBossIds, bossId);

        public bool IsDistrictUnlocked(string districtId) => ContainsId(_data?.Career?.UnlockedDistrictIds, districtId);

        public void CompleteMission(string missionId)
        {
            if (string.IsNullOrEmpty(missionId) || IsMissionCompleted(missionId))
            {
                return;
            }

            EnsureCareerData();
            _data.Career.CompletedMissionIds = AppendId(_data.Career.CompletedMissionIds, missionId);
            Save();
        }

        public RaceRecordSaveData GetOrCreateRaceRecord(string raceId)
        {
            EnsureCareerData();
            if (_data.Career.RaceRecords != null)
            {
                foreach (var record in _data.Career.RaceRecords)
                {
                    if (record != null && record.RaceId == raceId)
                    {
                        return record;
                    }
                }
            }

            var created = new RaceRecordSaveData { RaceId = raceId };
            var list = new List<RaceRecordSaveData>(_data.Career.RaceRecords ?? Array.Empty<RaceRecordSaveData>()) { created };
            _data.Career.RaceRecords = list.ToArray();
            return created;
        }

        public void ApplyRaceResult(string raceId, bool success, float raceTime, float driftScore, int stars, int position)
        {
            EnsureCareerData();
            var record = GetOrCreateRaceRecord(raceId);
            record.PlayCount++;
            if (success)
            {
                record.WinCount++;
            }

            if (raceTime > 0f && raceTime < record.BestTimeSeconds)
            {
                record.BestTimeSeconds = raceTime;
            }

            if (driftScore > record.BestDriftScore)
            {
                record.BestDriftScore = driftScore;
            }

            if (stars > record.BestStars)
            {
                record.BestStars = stars;
            }

            UnlockRace(raceId);
            Save();
        }

        void EnsureCareerData()
        {
            if (_data == null)
            {
                _data = PlayerSaveData.CreateDefault();
            }

            _data.Career ??= new CareerSaveData();
        }

        static int XpForNextLevel(int level) => 500 + level * 250;

        static bool ContainsId(string[] array, string id)
        {
            if (array == null || string.IsNullOrEmpty(id))
            {
                return false;
            }

            foreach (var entry in array)
            {
                if (entry == id)
                {
                    return true;
                }
            }

            return false;
        }

        static string[] AppendId(string[] array, string id)
        {
            var list = new List<string>(array ?? Array.Empty<string>());
            if (!list.Contains(id))
            {
                list.Add(id);
            }

            return list.ToArray();
        }

        void RebuildCustomizationLookup()
        {
            _customizationLookup.Clear();
            if (_data?.CarCustomizations == null)
            {
                return;
            }

            foreach (var entry in _data.CarCustomizations)
            {
                if (entry != null && !string.IsNullOrEmpty(entry.CarId))
                {
                    _customizationLookup[entry.CarId] = entry;
                }
            }
        }

        void SyncCustomizationArray()
        {
            var list = new List<CarCustomizationSaveData>(_customizationLookup.Values);
            _data.CarCustomizations = list.ToArray();
        }
    }
}
