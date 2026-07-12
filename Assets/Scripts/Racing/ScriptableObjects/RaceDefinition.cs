using CarXStreet.Racing.Data;
using UnityEngine;

namespace CarXStreet.Racing.ScriptableObjects
{
    /// <summary>
    /// Designer-authored race configuration for all career and open-world race modes.
    /// </summary>
    [CreateAssetMenu(fileName = "RaceDefinition", menuName = "CarXStreet/Racing/Race Definition")]
    public sealed class RaceDefinition : ScriptableObject
    {
        [Header("Identity")]
        [SerializeField] string _raceId;
        [SerializeField] string _displayName;
        [SerializeField, TextArea] string _description;
        [SerializeField] RaceType _raceType = RaceType.Sprint;

        [Header("Rules")]
        [SerializeField] int _laps = 1;
        [SerializeField] float _timeLimitSeconds;
        [SerializeField] float _targetDriftScore = 5000f;
        [SerializeField] int _checkpointCount = 3;
        [SerializeField] int _opponentCount = 3;
        [SerializeField] float _highwayTargetSpeedKmh = 120f;
        [SerializeField] float _dragDistanceMeters = 402f;

        [Header("Difficulty")]
        [SerializeField] RaceDifficulty _baseDifficulty = RaceDifficulty.Normal;
        [SerializeField] RaceDifficultyProfile _difficultyProfile;

        [Header("Rewards")]
        [SerializeField] int _baseCurrencyReward = 2500;
        [SerializeField] int _baseXpReward = 150;
        [SerializeField] int _baseReputationReward = 50;
        [SerializeField] RaceRewardTable _rewardTable;
        [SerializeField] string[] _unlockCarIds;
        [SerializeField] string[] _unlockPartIds;

        [Header("Scene")]
        [SerializeField] string _dedicatedSceneId;
        [SerializeField] bool _useOpenWorldFlow = true;

        public string RaceId => _raceId;
        public string DisplayName => _displayName;
        public string Description => _description;
        public RaceType RaceType => _raceType;
        public int Laps => _laps;
        public float TimeLimitSeconds => _timeLimitSeconds;
        public float TargetDriftScore => _targetDriftScore;
        public int CheckpointCount => _checkpointCount;
        public int OpponentCount => _opponentCount;
        public float HighwayTargetSpeedKmh => _highwayTargetSpeedKmh;
        public float DragDistanceMeters => _dragDistanceMeters;
        public RaceDifficulty BaseDifficulty => _baseDifficulty;
        public RaceDifficultyProfile DifficultyProfile => _difficultyProfile;
        public int BaseCurrencyReward => _baseCurrencyReward;
        public int BaseXpReward => _baseXpReward;
        public int BaseReputationReward => _baseReputationReward;
        public RaceRewardTable RewardTable => _rewardTable;
        public string[] UnlockCarIds => _unlockCarIds;
        public string[] UnlockPartIds => _unlockPartIds;
        public string DedicatedSceneId => _dedicatedSceneId;
        public bool UseOpenWorldFlow => _useOpenWorldFlow;
    }
}
