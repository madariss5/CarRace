using System;
using CarXStreet.Career.Data;
using CarXStreet.Racing.ScriptableObjects;
using CarXStreet.World.Data;
using UnityEngine;

namespace CarXStreet.Career.ScriptableObjects
{
    /// <summary>
    /// Designer-authored mission for daily, weekly, side, and special challenges.
    /// </summary>
    [CreateAssetMenu(fileName = "MissionDefinition", menuName = "CarXStreet/Career/Mission Definition")]
    public sealed class MissionDefinition : ScriptableObject
    {
        [SerializeField] string _missionId;
        [SerializeField] string _displayName;
        [SerializeField, TextArea] string _description;
        [SerializeField] MissionType _missionType = MissionType.Side;
        [SerializeField] RaceDefinition _linkedRace;
        [SerializeField] int _targetValue;
        [SerializeField] int _cashReward = 1500;
        [SerializeField] int _xpReward = 100;
        [SerializeField] int _reputationReward = 25;
        [SerializeField] string[] _unlockCarIds;
        [SerializeField] string[] _unlockPartIds;
        [SerializeField] string _requiredChapterId;
        [SerializeField] int _requiredPlayerLevel;

        public string MissionId => _missionId;
        public string DisplayName => _displayName;
        public string Description => _description;
        public MissionType MissionType => _missionType;
        public RaceDefinition LinkedRace => _linkedRace;
        public int TargetValue => _targetValue;
        public int CashReward => _cashReward;
        public int XpReward => _xpReward;
        public int ReputationReward => _reputationReward;
        public string[] UnlockCarIds => _unlockCarIds;
        public string[] UnlockPartIds => _unlockPartIds;
        public string RequiredChapterId => _requiredChapterId;
        public int RequiredPlayerLevel => _requiredPlayerLevel;
    }
}
