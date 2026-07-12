using CarXStreet.Career.ScriptableObjects;
using CarXStreet.Core.DI;
using CarXStreet.Core.Interfaces;
using CarXStreet.Racing.ScriptableObjects;
using CarXStreet.Racing.Data;
using CarXStreet.World.Data;
using UnityEngine;

namespace CarXStreet.Career.Services
{
    /// <summary>
    /// Story progression: chapters, boss defeats, district unlocks, and championships.
    /// </summary>
    public sealed class CareerProgressionService : MonoBehaviour, IGameService, IInitializable
    {
        [SerializeField] CareerCatalog _catalog;

        ISaveService _save;

        public void Initialize()
        {
            ServiceLocator.Registry.Register<CareerProgressionService>(this);
            _save = ServiceLocator.TryGet<ISaveService>(out var save) ? save : null;
        }

        void Awake() => Initialize();

        public bool IsChapterUnlocked(CareerChapterDefinition chapter)
        {
            if (chapter == null || _save == null)
            {
                return false;
            }

            return _save.Career.Reputation >= chapter.RequiredReputation;
        }

        public void OnBossDefeated(BossRaceDefinition boss, RaceResultsData results)
        {
            if (boss == null || _save == null || !results.Success)
            {
                return;
            }

            if (_save.IsBossDefeated(boss.BossId))
            {
                return;
            }

            _save.Career.DefeatedBossIds = Append(_save.Career.DefeatedBossIds, boss.BossId);
            _save.Data.Currency += boss.BonusCashReward;
            _save.AddXp(boss.BonusXpReward);
            _save.AddReputation(boss.BonusReputation);

            if (boss.UnlockDistrictIds != null)
            {
                foreach (var districtId in boss.UnlockDistrictIds)
                {
                    _save.UnlockDistrict(districtId);
                }
            }

            if (boss.UnlockCarIds != null)
            {
                foreach (var carId in boss.UnlockCarIds)
                {
                    _save.UnlockCar(carId);
                }
            }

            _save.Save();
        }

        public void OnRaceCompleted(RaceDefinition race, RaceResultsData results)
        {
            if (race == null || _save == null)
            {
                return;
            }

            _save.UnlockRace(race.RaceId);
            if (results.Success && race.UnlockCarIds != null)
            {
                foreach (var carId in race.UnlockCarIds)
                {
                    _save.UnlockCar(carId);
                }
            }
        }

        public bool IsDistrictAvailable(WorldDistrictType district)
        {
            return _save != null && _save.IsDistrictUnlocked(district.ToString().ToLowerInvariant());
        }

        static string[] Append(string[] source, string value)
        {
            var list = new System.Collections.Generic.List<string>(source ?? System.Array.Empty<string>());
            if (!list.Contains(value))
            {
                list.Add(value);
            }

            return list.ToArray();
        }
    }
}
