using CarXStreet.Racing.Data;
using CarXStreet.Racing.ScriptableObjects;
using UnityEngine;

namespace CarXStreet.Career.ScriptableObjects
{
    /// <summary>
    /// Boss race wrapper with progressive difficulty and district unlock.
    /// </summary>
    [CreateAssetMenu(fileName = "BossRace", menuName = "CarXStreet/Career/Boss Race Definition")]
    public sealed class BossRaceDefinition : ScriptableObject
    {
        [SerializeField] string _bossId;
        [SerializeField] string _bossName;
        [SerializeField] RaceDefinition _raceDefinition;
        [SerializeField] RaceDifficulty _difficulty = RaceDifficulty.Boss;
        [SerializeField] int _bonusCashReward = 10000;
        [SerializeField] int _bonusXpReward = 500;
        [SerializeField] int _bonusReputation = 200;
        [SerializeField] string[] _unlockDistrictIds;
        [SerializeField] string[] _unlockCarIds;

        public string BossId => _bossId;
        public string BossName => _bossName;
        public RaceDefinition RaceDefinition => _raceDefinition;
        public RaceDifficulty Difficulty => _difficulty;
        public int BonusCashReward => _bonusCashReward;
        public int BonusXpReward => _bonusXpReward;
        public int BonusReputation => _bonusReputation;
        public string[] UnlockDistrictIds => _unlockDistrictIds;
        public string[] UnlockCarIds => _unlockCarIds;
    }
}
