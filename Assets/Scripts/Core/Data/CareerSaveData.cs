using System;

namespace CarXStreet.Core.Data
{
    [Serializable]
    public sealed class RaceRecordSaveData
    {
        public string RaceId;
        public float BestTimeSeconds = float.MaxValue;
        public float BestDriftScore;
        public int BestStars;
        public int WinCount;
        public int PlayCount;
    }

    [Serializable]
    public sealed class MissionProgressSaveData
    {
        public string MissionId;
        public MissionStatus Status = MissionStatus.Available;
        public int ProgressValue;
        public string AssignedDateUtc;
    }

    [Serializable]
    public sealed class ChampionshipSaveData
    {
        public string ChampionshipId;
        public int Points;
        public bool Completed;
    }

    [Serializable]
    public sealed class CareerSaveData
    {
        public int PlayerXp;
        public int PlayerLevel = 1;
        public int Reputation;
        public string ActiveChapterId = "chapter_01";
        public string[] CompletedChapterIds = Array.Empty<string>();
        public string[] DefeatedBossIds = Array.Empty<string>();
        public string[] UnlockedDistrictIds = { "city_downtown" };
        public string[] UnlockedRaceIds = Array.Empty<string>();
        public string[] UnlockedPartIds = Array.Empty<string>();
        public string[] CompletedMissionIds = Array.Empty<string>();
        public RaceRecordSaveData[] RaceRecords = Array.Empty<RaceRecordSaveData>();
        public MissionProgressSaveData[] ActiveMissions = Array.Empty<MissionProgressSaveData>();
        public ChampionshipSaveData[] Championships = Array.Empty<ChampionshipSaveData>();
        public string DailyMissionSeedDateUtc;
        public string WeeklyMissionSeedDateUtc;
        public string[] DailyMissionIds = Array.Empty<string>();
        public string[] WeeklyMissionIds = Array.Empty<string>();
    }
}
