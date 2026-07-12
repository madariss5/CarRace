using CarXStreet.Core.DI;
using CarXStreet.Core.Interfaces;
using CarXStreet.Core.Data;
using CarXStreet.Career.ScriptableObjects;
using System;
using System.Collections.Generic;
using UnityEngine;

namespace CarXStreet.Career.Services
{
    /// <summary>
    /// Daily, weekly, and persistent mission tracking with UTC date seeds.
    /// </summary>
    public sealed class MissionService : MonoBehaviour, IGameService, IInitializable
    {
        [SerializeField] CareerCatalog _catalog;

        ISaveService _save;

        public event Action MissionStateChanged;

        public void Initialize()
        {
            ServiceLocator.Registry.Register<MissionService>(this);
            _save = ServiceLocator.TryGet<ISaveService>(out var save) ? save : null;
            RefreshRotatingMissions();
        }

        void Awake() => Initialize();

        public IReadOnlyList<MissionDefinition> GetActiveDailyMissions() => ResolveMissionList(_save?.Career?.DailyMissionIds);

        public IReadOnlyList<MissionDefinition> GetActiveWeeklyMissions() => ResolveMissionList(_save?.Career?.WeeklyMissionIds);

        public MissionStatus GetMissionStatus(MissionDefinition mission)
        {
            if (mission == null || _save == null)
            {
                return MissionStatus.Locked;
            }

            if (_save.IsMissionCompleted(mission.MissionId))
            {
                return MissionStatus.Completed;
            }

            if (_save.Career.PlayerLevel < mission.RequiredPlayerLevel)
            {
                return MissionStatus.Locked;
            }

            return MissionStatus.Available;
        }

        public void CompleteMission(MissionDefinition mission)
        {
            if (mission == null || _save == null)
            {
                return;
            }

            _save.CompleteMission(mission.MissionId);
            _save.Data.Currency += mission.CashReward;
            _save.AddXp(mission.XpReward);
            _save.AddReputation(mission.ReputationReward);

            if (mission.UnlockCarIds != null)
            {
                foreach (var carId in mission.UnlockCarIds)
                {
                    _save.UnlockCar(carId);
                }
            }

            if (mission.UnlockPartIds != null)
            {
                foreach (var partId in mission.UnlockPartIds)
                {
                    _save.UnlockPart(partId);
                }
            }

            MissionStateChanged?.Invoke();
        }

        public void RefreshRotatingMissions()
        {
            if (_catalog == null || _save == null)
            {
                return;
            }

            var today = DateTime.UtcNow.ToString("yyyy-MM-dd");
            if (_save.Career.DailyMissionSeedDateUtc != today)
            {
                _save.Career.DailyMissionSeedDateUtc = today;
                _save.Career.DailyMissionIds = PickMissionIds(_catalog.DailyMissionPool, 3, today.GetHashCode());
                _save.Save();
            }

            var week = DateTime.UtcNow.ToString("yyyy-'W'ww");
            if (_save.Career.WeeklyMissionSeedDateUtc != week)
            {
                _save.Career.WeeklyMissionSeedDateUtc = week;
                _save.Career.WeeklyMissionIds = PickMissionIds(_catalog.WeeklyMissionPool, 2, week.GetHashCode());
                _save.Save();
            }
        }

        string[] PickMissionIds(MissionDefinition[] pool, int count, int seed)
        {
            if (pool == null || pool.Length == 0)
            {
                return Array.Empty<string>();
            }

            var rng = new System.Random(seed);
            var picks = new List<string>();
            for (var i = 0; i < count; i++)
            {
                var mission = pool[rng.Next(pool.Length)];
                if (mission != null && !picks.Contains(mission.MissionId))
                {
                    picks.Add(mission.MissionId);
                }
            }

            return picks.ToArray();
        }

        List<MissionDefinition> ResolveMissionList(string[] ids)
        {
            var list = new List<MissionDefinition>();
            if (ids == null || _catalog == null)
            {
                return list;
            }

            foreach (var id in ids)
            {
                var mission = FindMission(id);
                if (mission != null)
                {
                    list.Add(mission);
                }
            }

            return list;
        }

        MissionDefinition FindMission(string missionId)
        {
            if (string.IsNullOrEmpty(missionId))
            {
                return null;
            }

            foreach (var chapter in _catalog.Chapters ?? Array.Empty<CareerChapterDefinition>())
            {
                if (chapter?.Missions == null)
                {
                    continue;
                }

                foreach (var mission in chapter.Missions)
                {
                    if (mission != null && mission.MissionId == missionId)
                    {
                        return mission;
                    }
                }
            }

            foreach (var pool in new[] { _catalog.DailyMissionPool, _catalog.WeeklyMissionPool })
            {
                if (pool == null)
                {
                    continue;
                }

                foreach (var mission in pool)
                {
                    if (mission != null && mission.MissionId == missionId)
                    {
                        return mission;
                    }
                }
            }

            return null;
        }
    }
}
