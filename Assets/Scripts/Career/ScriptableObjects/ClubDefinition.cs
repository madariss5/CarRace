using UnityEngine;

namespace CarXStreet.Career.ScriptableObjects
{
    /// <summary>
    /// Racing club with reputation gate and exclusive rewards.
    /// </summary>
    [CreateAssetMenu(fileName = "ClubDefinition", menuName = "CarXStreet/Career/Club Definition")]
    public sealed class ClubDefinition : ScriptableObject
    {
        [SerializeField] string _clubId;
        [SerializeField] string _displayName;
        [SerializeField, TextArea] string _description;
        [SerializeField] int _reputationRequired;
        [SerializeField] MissionDefinition[] _clubMissions;
        [SerializeField] BossRaceDefinition _clubBossRace;

        public string ClubId => _clubId;
        public string DisplayName => _displayName;
        public string Description => _description;
        public int ReputationRequired => _reputationRequired;
        public MissionDefinition[] ClubMissions => _clubMissions;
        public BossRaceDefinition ClubBossRace => _clubBossRace;
    }
}
