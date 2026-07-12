#if UNITY_EDITOR
using System.IO;
using CarXStreet.Utilities.Constants;
using UnityEditor;
using UnityEngine;

namespace CarXStreet.Editor
{
    public static class ProjectArchitectureValidator
    {
        const string MenuPath = "CarXStreet/Validate Project Architecture";

        static readonly string[] RequiredFolders =
        {
            "Assets/Art/Cars",
            "Assets/Prefabs/Cars",
            "Assets/Scripts/Core",
            "Assets/Scenes",
            "Assets/ScriptableObjects",
            "Assets/Addressables",
            "Assets/StreamingAssets"
        };

        [MenuItem(MenuPath)]
        public static void Validate()
        {
            var issues = 0;

            foreach (var folder in RequiredFolders)
            {
                if (!Directory.Exists(folder))
                {
                    Debug.LogWarning($"[Architecture] Missing folder: {folder}");
                    issues++;
                }
            }

            foreach (var scene in new[]
                     {
                         SceneNames.Bootstrap, SceneNames.MainMenu, SceneNames.Garage,
                         SceneNames.OpenWorld, SceneNames.Race01, SceneNames.Race02, SceneNames.Test
                     })
            {
                var path = $"Assets/Scenes/{scene}.unity";
                if (!File.Exists(path))
                {
                    Debug.LogWarning($"[Architecture] Missing scene: {path}");
                    issues++;
                }
            }

            if (issues == 0)
            {
                Debug.Log("[Architecture] Validation passed.");
            }
            else
            {
                Debug.LogWarning($"[Architecture] Validation finished with {issues} issue(s).");
            }
        }
    }
}
#endif
