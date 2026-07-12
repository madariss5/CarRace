using CarXStreet.Core.DI;
using CarXStreet.Core.Interfaces;
using CarXStreet.Racing.Data;

namespace CarXStreet.Racing
{
    /// <summary>
    /// Applies cash, XP, reputation, unlocks, and race records after a successful race.
    /// </summary>
    public static class RaceRewardService
    {
        public static void GrantRewards(RaceResultsData results)
        {
            if (!results.Success)
            {
                return;
            }

            if (!ServiceLocator.TryGet<ISaveService>(out var save) || save.Data == null)
            {
                return;
            }

            save.Data.Currency += results.CashReward;
            save.AddXp(results.XpReward);
            save.AddReputation(results.ReputationReward);
            save.ApplyRaceResult(results.RaceId, true, results.RaceTimeSeconds, results.DriftScore, results.StarsEarned, results.FinishPosition);

            if (results.UnlockedCarIds != null)
            {
                foreach (var carId in results.UnlockedCarIds)
                {
                    save.UnlockCar(carId);
                }
            }

            if (results.UnlockedPartIds != null)
            {
                foreach (var partId in results.UnlockedPartIds)
                {
                    save.UnlockPart(partId);
                }
            }

            save.Save();
        }
    }
}
