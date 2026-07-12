using CarXStreet.Core.DI;
using CarXStreet.Core.Interfaces;
using CarXStreet.Racing.Data;
using CarXStreet.Racing.ScriptableObjects;

namespace CarXStreet.Racing
{
    /// <summary>
    /// Computes star ratings and reward bundles from race performance.
    /// </summary>
    public static class RaceRewardCalculator
    {
        public static int CalculateStars(RaceDefinition race, bool success, float raceTime, float driftScore, int position)
        {
            if (!success)
            {
                return 0;
            }

            if (position > 3)
            {
                return 1;
            }

            return race.RaceType switch
            {
                RaceType.Drift when driftScore >= race.TargetDriftScore * 1.5f => 3,
                RaceType.Drift => 2,
                RaceType.TimeTrial when race.TimeLimitSeconds > 0f && raceTime <= race.TimeLimitSeconds * 0.85f => 3,
                RaceType.TimeTrial => 2,
                _ when position == 1 => 3,
                _ when position == 2 => 2,
                _ => 1
            };
        }

        public static RaceResultsData BuildResults(
            RaceDefinition race,
            bool success,
            int position,
            float raceTime,
            float driftScore,
            int stars)
        {
            var cash = race.BaseCurrencyReward;
            var xp = race.BaseXpReward;
            var rep = race.BaseReputationReward;

            if (race.RewardTable != null && stars > 0)
            {
                var tier = race.RewardTable.GetTier(stars);
                cash += tier.BonusCash;
                xp += tier.BonusXp;
                rep += tier.BonusReputation;
            }

            var isNewBestTime = false;
            var isNewBestDrift = false;
            if (ServiceLocator.TryGet<ISaveService>(out var save))
            {
                var record = save.GetOrCreateRaceRecord(race.RaceId);
                isNewBestTime = success && raceTime > 0f && raceTime < record.BestTimeSeconds;
                isNewBestDrift = driftScore > record.BestDriftScore;
            }

            return new RaceResultsData
            {
                RaceId = race.RaceId,
                RaceType = race.RaceType,
                Success = success,
                FinishPosition = position,
                RaceTimeSeconds = raceTime,
                DriftScore = driftScore,
                StarsEarned = stars,
                CashReward = success ? cash : 0,
                XpReward = success ? xp : 0,
                ReputationReward = success ? rep : 0,
                UnlockedCarIds = success ? race.UnlockCarIds : null,
                UnlockedPartIds = success ? race.UnlockPartIds : null,
                IsNewBestTime = isNewBestTime,
                IsNewBestDrift = isNewBestDrift
            };
        }
    }
}
