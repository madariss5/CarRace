using CarXStreet.Racing.ScriptableObjects;
using UnityEngine;

namespace CarXStreet.Career.ScriptableObjects
{
    /// <summary>
    /// Story chapter grouping races, missions, and district unlocks.
    /// </summary>
    [CreateAssetMenu(fileName = "CareerChapter", menuName = "CarXStreet/Career/Chapter Definition")]
    public sealed class CareerChapterDefinition : ScriptableObject
    {
        [SerializeField] string _chapterId;
        [SerializeField] string _displayName;
        [SerializeField, TextArea] string _description;
        [SerializeField] int _sortOrder;
        [SerializeField] int _requiredReputation;
        [SerializeField] RaceDefinition[] _races;
        [SerializeField] MissionDefinition[] _missions;
        [SerializeField] BossRaceDefinition[] _bossRaces;
        [SerializeField] string[] _unlockedDistrictIds;

        public string ChapterId => _chapterId;
        public string DisplayName => _displayName;
        public string Description => _description;
        public int SortOrder => _sortOrder;
        public int RequiredReputation => _requiredReputation;
        public RaceDefinition[] Races => _races;
        public MissionDefinition[] Missions => _missions;
        public BossRaceDefinition[] BossRaces => _bossRaces;
        public string[] UnlockedDistrictIds => _unlockedDistrictIds;
    }
}
