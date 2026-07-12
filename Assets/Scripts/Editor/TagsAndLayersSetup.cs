#if UNITY_EDITOR
using CarXStreet.Utilities.Constants;
using UnityEditor;
using UnityEngine;

namespace CarXStreet.Editor
{
    /// <summary>
    /// Ensures project tags and layers exist for open-world gameplay.
    /// </summary>
    public static class TagsAndLayersSetup
    {
        const string MenuPath = "CarXStreet/Setup/Apply Tags And Layers";

        static readonly string[] RequiredTags =
        {
            GameTags.PlayerVehicle,
            GameTags.TrafficVehicle,
            GameTags.AIVehicle,
            GameTags.Checkpoint,
            GameTags.FinishLine,
            GameTags.RaceGate,
            GameTags.FastTravel,
            GameTags.GasStation,
            GameTags.Parking,
            GameTags.Waypoint,
            GameTags.Police,
            GameTags.RoadBlock,
            GameTags.Obstacle,
            GameTags.GarageSlot
        };

        static readonly string[] RequiredLayers =
        {
            GameLayers.PlayerVehicle,
            GameLayers.AIVehicle,
            GameLayers.Traffic,
            GameLayers.Environment,
            GameLayers.Road,
            GameLayers.Building,
            GameLayers.Ground,
            GameLayers.Obstacle,
            GameLayers.Minimap,
            GameLayers.VFX,
            GameLayers.Police,
            GameLayers.Pedestrian
        };

        [MenuItem(MenuPath)]
        public static void ApplyTagsAndLayers()
        {
            var tagManager = new SerializedObject(
                AssetDatabase.LoadAllAssetsAtPath("ProjectSettings/TagManager.asset")[0]);

            EnsureTags(tagManager);
            EnsureLayers(tagManager);
            tagManager.ApplyModifiedPropertiesWithoutUndo();
            AssetDatabase.SaveAssets();
            Debug.Log("[CarXStreet] Tags and layers applied.");
        }

        static void EnsureTags(SerializedObject tagManager)
        {
            var tagsProp = tagManager.FindProperty("tags");
            foreach (var tag in RequiredTags)
            {
                if (TagExists(tagsProp, tag))
                {
                    continue;
                }

                tagsProp.InsertArrayElementAtIndex(tagsProp.arraySize);
                tagsProp.GetArrayElementAtIndex(tagsProp.arraySize - 1).stringValue = tag;
            }
        }

        static void EnsureLayers(SerializedObject tagManager)
        {
            var layersProp = tagManager.FindProperty("layers");
            foreach (var layer in RequiredLayers)
            {
                if (LayerMask.NameToLayer(layer) >= 0)
                {
                    continue;
                }

                for (var i = 8; i < 32; i++)
                {
                    var element = layersProp.GetArrayElementAtIndex(i);
                    if (!string.IsNullOrEmpty(element.stringValue))
                    {
                        continue;
                    }

                    element.stringValue = layer;
                    break;
                }
            }
        }

        static bool TagExists(SerializedProperty tagsProp, string tag)
        {
            for (var i = 0; i < tagsProp.arraySize; i++)
            {
                if (tagsProp.GetArrayElementAtIndex(i).stringValue == tag)
                {
                    return true;
                }
            }

            return false;
        }
    }
}
#endif
