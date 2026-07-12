#if UNITY_EDITOR
using System.IO;
using CarXStreet.Utilities.Constants;
using UnityEditor;
using UnityEditor.AddressableAssets;
using UnityEditor.AddressableAssets.Settings;
using UnityEditor.AddressableAssets.Settings.GroupSchemas;
using UnityEngine;

namespace CarXStreet.Editor
{
    /// <summary>
    /// One-click Addressables group scaffolding aligned with project folder structure.
    /// </summary>
    public static class AddressablesProjectSetup
    {
        const string MenuPath = "CarXStreet/Setup/Initialize Addressables Groups";

        [MenuItem(MenuPath)]
        public static void InitializeAddressablesGroups()
        {
            var settings = AddressableAssetSettingsDefaultObject.GetSettings(true);
            if (settings == null)
            {
                Debug.LogError("[Addressables] Failed to create Addressable Asset Settings.");
                return;
            }

            CreateGroup(settings, AddressableKeys.CarsGroup, "Assets/Addressables/Cars");
            CreateGroup(settings, AddressableKeys.EnvironmentGroup, "Assets/Addressables/Environment");
            CreateGroup(settings, "Traffic", "Assets/Addressables/Traffic");
            CreateGroup(settings, AddressableKeys.UIGroup, "Assets/Addressables/UI");
            CreateGroup(settings, AddressableKeys.AudioGroup, "Assets/Addressables/Audio");
            CreateGroup(settings, AddressableKeys.ScenesGroup, "Assets/Addressables/Scenes", typeof(BundledAssetGroupSchema));

            AssetDatabase.SaveAssets();
            Debug.Log("[Addressables] Groups initialized. Mark assets addressable under Assets/Addressables/.");
        }

        static void CreateGroup(AddressableAssetSettings settings, string groupName, string folderPath, System.Type schemaType = null)
        {
            if (settings.FindGroup(groupName) != null)
            {
                return;
            }

            if (!Directory.Exists(folderPath))
            {
                Directory.CreateDirectory(folderPath);
            }

            var group = settings.CreateGroup(groupName, false, false, true, null,
                typeof(BundledAssetGroupSchema), typeof(ContentUpdateGroupSchema));

            if (schemaType != null && schemaType != typeof(BundledAssetGroupSchema))
            {
                group.AddSchema(schemaType);
            }

            settings.CreateOrMoveEntry(AssetDatabase.AssetPathToGUID(folderPath), group);
        }
    }
}
#endif
