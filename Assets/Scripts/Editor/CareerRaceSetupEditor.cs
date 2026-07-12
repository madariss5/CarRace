#if UNITY_EDITOR
using CarXStreet.Career.ScriptableObjects;
using CarXStreet.Career.Services;
using CarXStreet.Core.Events;
using CarXStreet.Gameplay.Career;
using CarXStreet.Gameplay.Racing;
using CarXStreet.Racing;
using CarXStreet.Racing.Data;
using CarXStreet.Racing.Events;
using CarXStreet.Racing.ScriptableObjects;
using CarXStreet.Racing.Session;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;

namespace CarXStreet.Editor
{
    public static class CareerRaceSetupEditor
    {
        const string MenuPath = "CarXStreet/Setup/Create Career And Race System";

        [MenuItem(MenuPath)]
        public static void CreateCareerRaceSystem()
        {
            TrafficSetupEditor.CreateTrafficSystemAssetsOnly();
            var catalog = CreateCareerCatalog();
            CreateSampleRaces(out var sprint, out var circuit, out var drift);
            WireCatalog(catalog, sprint, circuit, drift);
            CreateDifficultyAndRewardAssets();
            AssetDatabase.SaveAssets();
            Debug.Log("[CarXStreet] Career and race assets created. Open OpenWorld scene and run setup if needed.");
        }

        static CareerCatalog CreateCareerCatalog()
        {
            EnsureFolder("Assets/ScriptableObjects/Career");
            const string path = "Assets/ScriptableObjects/Career/SO_CareerCatalog.asset";
            var catalog = AssetDatabase.LoadAssetAtPath<CareerCatalog>(path);
            if (catalog == null)
            {
                catalog = ScriptableObject.CreateInstance<CareerCatalog>();
                AssetDatabase.CreateAsset(catalog, path);
            }

            var chapter = CreateChapter();
            var so = new SerializedObject(catalog);
            so.FindProperty("_chapters").arraySize = 1;
            so.FindProperty("_chapters").GetArrayElementAtIndex(0).objectReferenceValue = chapter;
            so.ApplyModifiedPropertiesWithoutUndo();
            return catalog;
        }

        static CareerChapterDefinition CreateChapter()
        {
            const string path = "Assets/ScriptableObjects/Career/SO_Chapter_01.asset";
            var chapter = AssetDatabase.LoadAssetAtPath<CareerChapterDefinition>(path);
            if (chapter == null)
            {
                chapter = ScriptableObject.CreateInstance<CareerChapterDefinition>();
                AssetDatabase.CreateAsset(chapter, path);
            }

            var so = new SerializedObject(chapter);
            so.FindProperty("_chapterId").stringValue = "chapter_01";
            so.FindProperty("_displayName").stringValue = "Street Rising";
            so.FindProperty("_sortOrder").intValue = 0;
            so.ApplyModifiedPropertiesWithoutUndo();
            return chapter;
        }

        static void CreateSampleRaces(out RaceDefinition sprint, out RaceDefinition circuit, out RaceDefinition drift)
        {
            EnsureFolder("Assets/ScriptableObjects/Racing");
            sprint = CreateRace("SO_Race_Sprint01", "sprint_01", "City Sprint", RaceType.Sprint);
            circuit = CreateRace("SO_Race_Circuit01", "circuit_01", "Harbor Circuit", RaceType.Circuit, laps: 3);
            drift = CreateRace("SO_Race_Drift01", "drift_01", "Dock Drift", RaceType.Drift);
        }

        static RaceDefinition CreateRace(string file, string id, string name, RaceType type, int laps = 1)
        {
            var path = $"Assets/ScriptableObjects/Racing/{file}.asset";
            var race = AssetDatabase.LoadAssetAtPath<RaceDefinition>(path);
            if (race == null)
            {
                race = ScriptableObject.CreateInstance<RaceDefinition>();
                AssetDatabase.CreateAsset(race, path);
            }

            var so = new SerializedObject(race);
            so.FindProperty("_raceId").stringValue = id;
            so.FindProperty("_displayName").stringValue = name;
            so.FindProperty("_raceType").enumValueIndex = (int)type;
            so.FindProperty("_laps").intValue = laps;
            so.FindProperty("_opponentCount").intValue = 3;
            so.ApplyModifiedPropertiesWithoutUndo();
            return race;
        }

        static void WireCatalog(CareerCatalog catalog, params RaceDefinition[] races)
        {
            var chapter = catalog.Chapters != null && catalog.Chapters.Length > 0 ? catalog.Chapters[0] : null;
            if (chapter == null)
            {
                return;
            }

            var so = new SerializedObject(chapter);
            so.FindProperty("_races").arraySize = races.Length;
            for (var i = 0; i < races.Length; i++)
            {
                so.FindProperty("_races").GetArrayElementAtIndex(i).objectReferenceValue = races[i];
            }

            so.ApplyModifiedPropertiesWithoutUndo();
        }

        static void CreateDifficultyAndRewardAssets()
        {
            EnsureFolder("Assets/ScriptableObjects/Racing");
            const string diffPath = "Assets/ScriptableObjects/Racing/SO_RaceDifficulty.asset";
            if (AssetDatabase.LoadAssetAtPath<RaceDifficultyProfile>(diffPath) == null)
            {
                AssetDatabase.CreateAsset(ScriptableObject.CreateInstance<RaceDifficultyProfile>(), diffPath);
            }

            const string rewardPath = "Assets/ScriptableObjects/Racing/SO_RaceRewards.asset";
            if (AssetDatabase.LoadAssetAtPath<RaceRewardTable>(rewardPath) == null)
            {
                AssetDatabase.CreateAsset(ScriptableObject.CreateInstance<RaceRewardTable>(), rewardPath);
            }

            EnsureFolder("Assets/ScriptableObjects/Events");
            CreateEventAsset<RaceEndedEvent>("SO_Event_RaceEnded");
            CreateEventAsset<RacePhaseChangedEvent>("SO_Event_RacePhaseChanged");
        }

        static void CreateEventAsset<T>(string fileName) where T : ScriptableObject
        {
            var path = $"Assets/ScriptableObjects/Events/{fileName}.asset";
            if (AssetDatabase.LoadAssetAtPath<T>(path) == null)
            {
                AssetDatabase.CreateAsset(ScriptableObject.CreateInstance<T>(), path);
            }
        }

        static void EnsureFolder(string path)
        {
            if (AssetDatabase.IsValidFolder(path))
            {
                return;
            }

            var parts = path.Split('/');
            var current = parts[0];
            for (var i = 1; i < parts.Length; i++)
            {
                var next = current + "/" + parts[i];
                if (!AssetDatabase.IsValidFolder(next))
                {
                    AssetDatabase.CreateFolder(current, parts[i]);
                }

                current = next;
            }
        }
    }
}
#endif
