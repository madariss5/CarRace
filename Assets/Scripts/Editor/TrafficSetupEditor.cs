#if UNITY_EDITOR
using CarXStreet.Core.Pooling;
using CarXStreet.Traffic;
using CarXStreet.Traffic.Data;
using CarXStreet.Traffic.AI;
using CarXStreet.Traffic.Lanes;
using CarXStreet.Traffic.ScriptableObjects;
using CarXStreet.Traffic.Spawning;
using CarXStreet.Traffic.Vehicles;
using UnityEditor;
using UnityEngine;

namespace CarXStreet.Editor
{
    /// <summary>
    /// Creates traffic AI assets: vehicle definitions, spawn table, pools, and placeholder prefabs.
    /// </summary>
    public static class TrafficSetupEditor
    {
        const string MenuPath = "CarXStreet/Setup/Create Advanced Traffic System";

        [MenuItem(MenuPath)]
        public static void CreateTrafficSystem()
        {
            TagsAndLayersSetup.ApplyTagsAndLayers();
            PhysicsLayerSetup.ApplyLayerCollisionMatrix();
            CreateTrafficSystemAssetsOnly();
            Debug.Log("[CarXStreet] Advanced traffic system assets created.");
        }

        public static TrafficSettings CreateTrafficSystemAssetsOnly()
        {
            EnsureFolder("Assets/Prefabs/Traffic");
            EnsureFolder("Assets/ScriptableObjects/Traffic");
            EnsureFolder("Assets/ScriptableObjects/Traffic/Definitions");
            EnsureFolder("Assets/ScriptableObjects/Traffic/Pools");

            var behavior = CreateBehaviorProfile();
            var car = CreateDefinition("car_sedan", TrafficVehicleType.Car, "Sedan", 50f, 4.5f, 1f);
            var suv = CreateDefinition("suv_01", TrafficVehicleType.Suv, "SUV", 48f, 5f, 0.9f);
            var truck = CreateDefinition("truck_01", TrafficVehicleType.Truck, "Truck", 42f, 7f, 0.55f);
            var bus = CreateDefinition("bus_01", TrafficVehicleType.Bus, "City Bus", 38f, 10f, 0.25f);
            var police = CreateDefinition("police_01", TrafficVehicleType.Police, "Police", 65f, 4.8f, 0.1f);
            var emergency = CreateDefinition("emergency_01", TrafficVehicleType.Emergency, "Ambulance", 70f, 5.2f, 0.05f);

            CreatePrefabAndPool(car, "PF_Traffic_Car", typeof(TrafficVehicleController), new Vector3(1.9f, 1.4f, 4.5f));
            CreatePrefabAndPool(suv, "PF_Traffic_Suv", typeof(TrafficVehicleController), new Vector3(2f, 1.7f, 4.8f));
            CreatePrefabAndPool(truck, "PF_Traffic_Truck", typeof(TrafficVehicleController), new Vector3(2.2f, 2.2f, 7f));
            CreatePrefabAndPool(bus, "PF_Traffic_Bus", typeof(TrafficVehicleController), new Vector3(2.5f, 2.8f, 10f));
            CreatePrefabAndPool(police, "PF_Traffic_Police", typeof(PoliceTrafficVehicleController), new Vector3(1.9f, 1.4f, 4.8f));
            CreatePrefabAndPool(emergency, "PF_Traffic_Emergency", typeof(EmergencyVehicleController), new Vector3(2f, 1.8f, 5.2f));

            var spawnTable = CreateSpawnTable(car, suv, truck, bus, police, emergency);
            var settings = CreateTrafficSettings(behavior, spawnTable);
            AssetDatabase.SaveAssets();
            AssetDatabase.Refresh();
            return settings;
        }

        public static TrafficSettings CreateTrafficSettings(
            TrafficBehaviorProfile behavior,
            TrafficSpawnTable spawnTable)
        {
            const string path = "Assets/ScriptableObjects/Traffic/SO_TrafficSettings.asset";
            var settings = AssetDatabase.LoadAssetAtPath<TrafficSettings>(path);
            if (settings == null)
            {
                settings = ScriptableObject.CreateInstance<TrafficSettings>();
                AssetDatabase.CreateAsset(settings, path);
            }

            var so = new SerializedObject(settings);
            so.FindProperty("_behaviorProfile").objectReferenceValue = behavior;
            so.FindProperty("_spawnTable").objectReferenceValue = spawnTable;
            so.ApplyModifiedPropertiesWithoutUndo();
            return settings;
        }

        static TrafficBehaviorProfile CreateBehaviorProfile()
        {
            const string path = "Assets/ScriptableObjects/Traffic/SO_TrafficBehavior.asset";
            var profile = AssetDatabase.LoadAssetAtPath<TrafficBehaviorProfile>(path);
            if (profile != null)
            {
                return profile;
            }

            profile = ScriptableObject.CreateInstance<TrafficBehaviorProfile>();
            AssetDatabase.CreateAsset(profile, path);
            return profile;
        }

        static TrafficVehicleDefinition CreateDefinition(
            string id,
            TrafficVehicleType type,
            string displayName,
            float maxSpeed,
            float length,
            float weight)
        {
            var path = $"Assets/ScriptableObjects/Traffic/Definitions/SO_Traffic_{id}.asset";
            var definition = AssetDatabase.LoadAssetAtPath<TrafficVehicleDefinition>(path);
            if (definition == null)
            {
                definition = ScriptableObject.CreateInstance<TrafficVehicleDefinition>();
                AssetDatabase.CreateAsset(definition, path);
            }

            var so = new SerializedObject(definition);
            so.FindProperty("_vehicleId").stringValue = id;
            so.FindProperty("_vehicleType").enumValueIndex = (int)type;
            so.FindProperty("_displayName").stringValue = displayName;
            so.FindProperty("_maxSpeedKmh").floatValue = maxSpeed;
            so.FindProperty("_lengthMeters").floatValue = length;
            so.FindProperty("_spawnWeight").floatValue = weight;
            so.FindProperty("_ignoresTrafficLights").boolValue = type is TrafficVehicleType.Police or TrafficVehicleType.Emergency;
            if (type == TrafficVehicleType.Truck || type == TrafficVehicleType.Bus)
            {
                so.FindProperty("_followDistanceMultiplier").floatValue = type == TrafficVehicleType.Bus ? 1.6f : 1.3f;
            }

            if (type == TrafficVehicleType.Bus)
            {
                so.FindProperty("_overtakeAggression").floatValue = 0.15f;
                so.FindProperty("_laneChangeProbability").floatValue = 0.1f;
            }
            so.ApplyModifiedPropertiesWithoutUndo();
            return definition;
        }

        static TrafficSpawnTable CreateSpawnTable(params TrafficVehicleDefinition[] definitions)
        {
            const string path = "Assets/ScriptableObjects/Traffic/SO_TrafficSpawnTable.asset";
            var table = AssetDatabase.LoadAssetAtPath<TrafficSpawnTable>(path);
            if (table == null)
            {
                table = ScriptableObject.CreateInstance<TrafficSpawnTable>();
                AssetDatabase.CreateAsset(table, path);
            }

            var so = new SerializedObject(table);
            so.FindProperty("_entries").arraySize = definitions.Length;
            for (var i = 0; i < definitions.Length; i++)
            {
                var entry = so.FindProperty("_entries").GetArrayElementAtIndex(i);
                entry.FindPropertyRelative("_definition").objectReferenceValue = definitions[i];
                entry.FindPropertyRelative("_weight").floatValue = definitions[i].SpawnWeight;
                entry.FindPropertyRelative("_enabled").boolValue = true;
            }

            so.ApplyModifiedPropertiesWithoutUndo();
            return table;
        }

        static void CreatePrefabAndPool(
            TrafficVehicleDefinition definition,
            string prefabName,
            System.Type controllerType,
            Vector3 bodyScale)
        {
            var prefabPath = $"Assets/Prefabs/Traffic/{prefabName}.prefab";
            var poolPath = $"Assets/ScriptableObjects/Traffic/Pools/Pool_{definition.VehicleId}.asset";

            var existing = AssetDatabase.LoadAssetAtPath<GameObject>(prefabPath);
            if (existing == null)
            {
                var root = new GameObject(prefabName);
                var body = GameObject.CreatePrimitive(PrimitiveType.Cube);
                body.name = "Body";
                body.transform.SetParent(root.transform, false);
                body.transform.localScale = bodyScale;

                var rb = root.AddComponent<Rigidbody>();
                rb.mass = 1400f;
                rb.linearDamping = 0.05f;
                rb.angularDamping = 0.5f;
                rb.interpolation = RigidbodyInterpolation.Interpolate;

                root.AddComponent(controllerType);
                root.AddComponent<TrafficDrivingBrain>();
                root.AddComponent<TrafficSensorSuite>();
                var lights = root.AddComponent<TrafficVehicleLights>();

                var brake = GameObject.CreatePrimitive(PrimitiveType.Cube);
                brake.name = "BrakeLight";
                brake.transform.SetParent(root.transform, false);
                brake.transform.localPosition = new Vector3(0f, 0.8f, -bodyScale.z * 0.45f);
                brake.transform.localScale = new Vector3(1.4f, 0.2f, 0.1f);

                var left = GameObject.CreatePrimitive(PrimitiveType.Cube);
                left.name = "LeftIndicator";
                left.transform.SetParent(root.transform, false);
                left.transform.localPosition = new Vector3(-bodyScale.x * 0.45f, 0.6f, bodyScale.z * 0.4f);
                left.transform.localScale = new Vector3(0.1f, 0.15f, 0.3f);

                var right = GameObject.CreatePrimitive(PrimitiveType.Cube);
                right.name = "RightIndicator";
                right.transform.SetParent(root.transform, false);
                right.transform.localPosition = new Vector3(bodyScale.x * 0.45f, 0.6f, bodyScale.z * 0.4f);
                right.transform.localScale = new Vector3(0.1f, 0.15f, 0.3f);

                var soLights = new SerializedObject(lights);
                soLights.FindProperty("_brakeLightRenderers").arraySize = 1;
                soLights.FindProperty("_brakeLightRenderers").GetArrayElementAtIndex(0).objectReferenceValue = brake.GetComponent<Renderer>();
                soLights.FindProperty("_leftIndicatorRenderers").arraySize = 1;
                soLights.FindProperty("_leftIndicatorRenderers").GetArrayElementAtIndex(0).objectReferenceValue = left.GetComponent<Renderer>();
                soLights.FindProperty("_rightIndicatorRenderers").arraySize = 1;
                soLights.FindProperty("_rightIndicatorRenderers").GetArrayElementAtIndex(0).objectReferenceValue = right.GetComponent<Renderer>();
                soLights.ApplyModifiedPropertiesWithoutUndo();

                PrefabUtility.SaveAsPrefabAsset(root, prefabPath);
                Object.DestroyImmediate(root);
            }

            var prefab = AssetDatabase.LoadAssetAtPath<GameObject>(prefabPath);
            var pool = AssetDatabase.LoadAssetAtPath<PoolConfig>(poolPath);
            if (pool == null)
            {
                pool = ScriptableObject.CreateInstance<PoolConfig>();
                AssetDatabase.CreateAsset(pool, poolPath);
            }

            var soPool = new SerializedObject(pool);
            soPool.FindProperty("_prefab").objectReferenceValue = prefab;
            soPool.FindProperty("_prewarmCount").intValue = 4;
            soPool.FindProperty("_maxSize").intValue = 16;
            soPool.ApplyModifiedPropertiesWithoutUndo();

            var soDef = new SerializedObject(definition);
            soDef.FindProperty("_poolConfig").objectReferenceValue = pool;
            soDef.ApplyModifiedPropertiesWithoutUndo();
        }

        static void EnsureFolder(string path)
        {
            if (AssetDatabase.IsValidFolder(path))
            {
                return;
            }

            var parts = path.Replace('\\', '/').Split('/');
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
