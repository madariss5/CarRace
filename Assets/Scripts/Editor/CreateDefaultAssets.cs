#if UNITY_EDITOR
using CarXStreet.Core.ScriptableObjects;
using UnityEditor;
using UnityEngine;

namespace CarXStreet.Editor
{
    public static class CreateDefaultAssets
    {
        const string MenuPath = "CarXStreet/Setup/Create Default ScriptableObjects";

        [MenuItem(MenuPath)]
        public static void Create()
        {
            const string path = "Assets/ScriptableObjects/GameConfig/DefaultGameConfig.asset";
            if (AssetDatabase.LoadAssetAtPath<GameConfig>(path) != null)
            {
                Debug.Log("[Setup] DefaultGameConfig already exists.");
                return;
            }

            var config = ScriptableObject.CreateInstance<GameConfig>();
            AssetDatabase.CreateAsset(config, path);
            AssetDatabase.SaveAssets();
            Debug.Log($"[Setup] Created {path}");
        }
    }
}
#endif
