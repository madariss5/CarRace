using System;
using CarXStreet.Racing.Data;

namespace CarXStreet.Racing.Data
{
    /// <summary>
    /// Immutable race outcome payload for UI, save, and career progression.
    /// </summary>
    [Serializable]
    public struct RaceResultsData
    {
        public string RaceId;
        public RaceType RaceType;
        public bool Success;
        public int FinishPosition;
        public float RaceTimeSeconds;
        public float DriftScore;
        public int StarsEarned;
        public int CashReward;
        public int XpReward;
        public int ReputationReward;
        public string[] UnlockedCarIds;
        public string[] UnlockedPartIds;
        public bool IsNewBestTime;
        public bool IsNewBestDrift;
    }
}
