using UnityEngine;

namespace CarXStreet.Career.ScriptableObjects
{
    /// <summary>
    /// Master catalog for story chapters, clubs, and mission pools.
    /// </summary>
    [CreateAssetMenu(fileName = "CareerCatalog", menuName = "CarXStreet/Career/Career Catalog")]
    public sealed class CareerCatalog : ScriptableObject
    {
        [SerializeField] CareerChapterDefinition[] _chapters;
        [SerializeField] ClubDefinition[] _clubs;
        [SerializeField] MissionDefinition[] _dailyMissionPool;
        [SerializeField] MissionDefinition[] _weeklyMissionPool;

        public CareerChapterDefinition[] Chapters => _chapters;
        public ClubDefinition[] Clubs => _clubs;
        public MissionDefinition[] DailyMissionPool => _dailyMissionPool;
        public MissionDefinition[] WeeklyMissionPool => _weeklyMissionPool;

        public CareerChapterDefinition GetChapter(string chapterId)
        {
            if (_chapters == null)
            {
                return null;
            }

            foreach (var chapter in _chapters)
            {
                if (chapter != null && chapter.ChapterId == chapterId)
                {
                    return chapter;
                }
            }

            return null;
        }
    }
}
