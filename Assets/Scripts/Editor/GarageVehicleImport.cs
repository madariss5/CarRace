#if UNITY_EDITOR
using System;
using System.Collections.Generic;
using System.Linq;
using CarXStreet.Cars.Physics;
using CarXStreet.Cars.ScriptableObjects;
using UnityEditor;
using UnityEngine;

namespace CarXStreet.Editor
{
    public static class GarageVehicleImport
    {
        const string CatalogPath = "Assets/ScriptableObjects/Garage/SO_CarCatalog.asset";
        const string ImportFolder = "Assets/ScriptableObjects/Garage/ImportedVehicles";

        [MenuItem("CarXStreet/Garage/Add Selected Driving Prefabs")]
        public static void ImportSelected()
        {
            var catalog = AssetDatabase.LoadAssetAtPath<CarCatalog>(CatalogPath);
            if (catalog == null)
                throw new InvalidOperationException("Run Create Garage System before importing cars.");

            // A selected folder may contain an entire vehicle pack.
            var paths = new SortedSet<string>(StringComparer.Ordinal);
            foreach (var guid in Selection.assetGUIDs)
            {
                string path = AssetDatabase.GUIDToAssetPath(guid);
                if (AssetDatabase.IsValidFolder(path))
                {
                    foreach (var found in AssetDatabase.FindAssets("t:Prefab", new[] { path }))
                        paths.Add(AssetDatabase.GUIDToAssetPath(found));
                }
                else if (path.EndsWith(".prefab", StringComparison.OrdinalIgnoreCase))
                    paths.Add(path);
            }

            var entries = new List<CarCatalogEntry>(catalog.Entries ?? Array.Empty<CarCatalogEntry>());
            var usedPrefabs = new HashSet<GameObject>(entries.Where(e => e != null).Select(e => e.PreviewPrefab));
            var usedIds = new HashSet<string>(entries.Where(e => e != null)
                .Select(e => e.CarId), StringComparer.Ordinal);
            int added = 0;
            foreach (var path in paths)
            {
                var prefab = AssetDatabase.LoadAssetAtPath<GameObject>(path);
                if (prefab == null || usedPrefabs.Contains(prefab)) continue;
                if (!TryResolveCar(prefab, out var definition))
                {
                    Debug.LogWarning($"Skipped {path}. A rendered prefab with a configured root WheelColliderVehicleMotor is required.");
                    continue;
                }

                string id = "local_" + AssetDatabase.AssetPathToGUID(path);
                if (!usedIds.Add(id)) continue;
                if (!AssetDatabase.IsValidFolder(ImportFolder))
                    AssetDatabase.CreateFolder("Assets/ScriptableObjects/Garage", "ImportedVehicles");

                string entryPath = $"{ImportFolder}/{id}.asset";
                var entry = AssetDatabase.LoadAssetAtPath<CarCatalogEntry>(entryPath);
                if (entry == null)
                {
                    entry = ScriptableObject.CreateInstance<CarCatalogEntry>();
                    var so = new SerializedObject(entry);
                    so.FindProperty("_carId").stringValue = id;
                    so.FindProperty("_displayName").stringValue = definition.DisplayName;
                    so.FindProperty("_previewPrefab").objectReferenceValue = prefab;
                    so.FindProperty("_baseDefinition").objectReferenceValue = definition;
                    so.FindProperty("_price").intValue = 0;
                    so.FindProperty("_unlockedByDefault").boolValue = true;
                    so.ApplyModifiedPropertiesWithoutUndo();
                    AssetDatabase.CreateAsset(entry, entryPath);
                }

                entries.Add(entry);
                usedPrefabs.Add(prefab);
                added++;
            }

            if (added > 0)
            {
                var so = new SerializedObject(catalog);
                var list = so.FindProperty("_entries");
                list.arraySize = entries.Count;
                for (int i = 0; i < entries.Count; i++)
                    list.GetArrayElementAtIndex(i).objectReferenceValue = entries[i];
                so.ApplyModifiedProperties();
                AssetDatabase.SaveAssets();
            }
            Debug.Log($"Garage imported {added} vehicles.");
            ReportCatalog();
        }

        [MenuItem("CarXStreet/Garage/Report Driving Catalog")]
        public static void ReportCatalog()
        {
            var catalog = AssetDatabase.LoadAssetAtPath<CarCatalog>(CatalogPath);
            var bodies = new HashSet<Mesh>();
            int playable = 0;
            foreach (var entry in catalog != null ? catalog.Entries ?? Array.Empty<CarCatalogEntry>() : Array.Empty<CarCatalogEntry>())
            {
                if (entry == null || !TryResolveCar(entry.PreviewPrefab, out _)) continue;
                playable++;
                bodies.Add(FindMainMesh(entry.PreviewPrefab));
            }
            Debug.Log($"Garage contains {playable} configured entries and {bodies.Count} distinct main mesh assets. Inspect variants in the editor.");
        }

        static bool TryResolveCar(GameObject prefab, out CarDefinition definition)
        {
            definition = null;
            if (prefab == null || !prefab.TryGetComponent<WheelColliderVehicleMotor>(out var motor)
                || motor.Wheels == null || motor.Wheels.Count(wheel => wheel?.Collider != null) < 4)
                return false;
            definition = new SerializedObject(motor).FindProperty("_carDefinition")
                .objectReferenceValue as CarDefinition;
            return definition != null && FindMainMesh(prefab) != null;
        }

        static Mesh FindMainMesh(GameObject prefab)
        {
            return prefab.GetComponentsInChildren<MeshFilter>(true).Select(f => f.sharedMesh)
                .Concat(prefab.GetComponentsInChildren<SkinnedMeshRenderer>(true).Select(r => r.sharedMesh))
                .Where(mesh => mesh != null)
                .OrderByDescending(mesh => mesh.vertexCount)
                .FirstOrDefault();
        }
    }
}
#endif
