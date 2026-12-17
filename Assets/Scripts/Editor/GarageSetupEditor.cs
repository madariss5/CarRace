#if UNITY_EDITOR
using System;
using System.Linq;
using CarXStreet.Cars.Customization;
using CarXStreet.Cars.ScriptableObjects;
using CarXStreet.Core.Bootstrap;
using CarXStreet.Gameplay.Garage;
using CarXStreet.Managers;
using CarXStreet.Save;
using CarXStreet.UI.Garage;
using TMPro;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;
using Object = UnityEngine.Object;

namespace CarXStreet.Editor
{
    /// <summary>
    /// Creates garage catalog assets, wires Garage scene, and builds UI for car selection/customization.
    /// </summary>
    public static class GarageSetupEditor
    {
        const string MenuPath = "CarXStreet/Setup/Create Garage System";

        [MenuItem(MenuPath)]
        public static void CreateGarageSystem()
        {
            PlayerVehicleSetupEditor.CreatePlayerVehicleSystem();

            EnsureFolder("Assets/ScriptableObjects/Cars");
            EnsureFolder("Assets/ScriptableObjects/Garage");
            EnsureFolder("Assets/Prefabs/UI");

            var sportDef = LoadOrCreateDefinition("SO_CarDefinition_Sport01", "Sport 01");
            var muscleDef = LoadOrCreateDefinition("SO_CarDefinition_Muscle01", "Muscle 01", torque: 2800f);
            var tunerDef = LoadOrCreateDefinition("SO_CarDefinition_Tuner01", "Tuner 01", torque: 1900f, mass: 1180f);

            var sportPrefab = AssetDatabase.LoadAssetAtPath<GameObject>("Assets/Prefabs/Cars/PF_PlayerVehicle.prefab");
            var musclePrefab = DuplicatePrefab(sportPrefab, "PF_Car_Muscle01");
            var tunerPrefab = DuplicatePrefab(sportPrefab, "PF_Car_Tuner01");

            AddConfiguratorToPrefab(musclePrefab);
            AddConfiguratorToPrefab(tunerPrefab);
            AddConfiguratorToPrefab(sportPrefab);

            var sportEntry = CreateCatalogEntry("sport_01", "Apex Sport", "Balanced street performer.", 0, true, sportPrefab, sportDef);
            var muscleEntry = CreateCatalogEntry("muscle_01", "V8 Dominator", "High torque muscle car.", 45000, false, musclePrefab, muscleDef);
            var tunerEntry = CreateCatalogEntry("tuner_01", "Drift Spec", "Lightweight drift build.", 62000, false, tunerPrefab, tunerDef);

            var starterEntries = new[] { sportEntry, muscleEntry, tunerEntry };
            var previousCatalog = AssetDatabase.LoadAssetAtPath<CarCatalog>("Assets/ScriptableObjects/Garage/SO_CarCatalog.asset");
            var previousEntries = previousCatalog != null ? previousCatalog.Entries : null;
            var catalog = CreateCatalog(starterEntries.Concat((previousEntries ?? Array.Empty<CarCatalogEntry>())
                .Where(entry => entry != null && !starterEntries.Any(starter => starter.CarId == entry.CarId)))
                .ToArray());
            var catalogService = CreateCatalogService(catalog);
            var uiPrefab = CreateGarageUiPrefab();
            SetupGarageScene(catalogService, uiPrefab);

            AssetDatabase.SaveAssets();
            AssetDatabase.Refresh();
            Debug.Log("[CarXStreet] Garage system created. Open Garage scene and press Play.");
        }

        static void EnsureFolder(string path)
        {
            if (!AssetDatabase.IsValidFolder(path))
            {
                var parent = System.IO.Path.GetDirectoryName(path)?.Replace('\\', '/');
                var name = System.IO.Path.GetFileName(path);
                AssetDatabase.CreateFolder(parent, name);
            }
        }

        static CarDefinition LoadOrCreateDefinition(string fileName, string displayName, float torque = 2200f, float mass = 1350f)
        {
            var path = $"Assets/ScriptableObjects/Cars/{fileName}.asset";
            var asset = AssetDatabase.LoadAssetAtPath<CarDefinition>(path);
            if (asset != null)
            {
                return asset;
            }

            asset = ScriptableObject.CreateInstance<CarDefinition>();
            var so = new SerializedObject(asset);
            so.FindProperty("_displayName").stringValue = displayName;
            so.FindProperty("_maxMotorTorque").floatValue = torque;
            so.FindProperty("_vehicleMass").floatValue = mass;
            so.ApplyModifiedPropertiesWithoutUndo();
            AssetDatabase.CreateAsset(asset, path);
            return asset;
        }

        static GameObject DuplicatePrefab(GameObject source, string name)
        {
            var path = $"Assets/Prefabs/Cars/{name}.prefab";
            var existing = AssetDatabase.LoadAssetAtPath<GameObject>(path);
            if (existing != null)
            {
                return existing;
            }

            if (source == null)
            {
                return null;
            }

            var instance = (GameObject)PrefabUtility.InstantiatePrefab(source);
            instance.name = name;
            var prefab = PrefabUtility.SaveAsPrefabAsset(instance, path);
            Object.DestroyImmediate(instance);
            return prefab;
        }

        static void AddConfiguratorToPrefab(GameObject prefab)
        {
            if (prefab == null)
            {
                return;
            }

            var path = AssetDatabase.GetAssetPath(prefab);
            var root = PrefabUtility.LoadPrefabContents(path);
            if (root.GetComponent<GarageVehicleConfigurator>() == null)
            {
                root.AddComponent<GarageVehicleConfigurator>();
            }

            if (root.GetComponent<VehicleVisualCustomizer>() == null)
            {
                root.AddComponent<VehicleVisualCustomizer>();
            }

            PrefabUtility.SaveAsPrefabAsset(root, path);
            PrefabUtility.UnloadPrefabContents(root);
        }

        static CarCatalogEntry CreateCatalogEntry(
            string id, string displayName, string description, int price, bool unlockedByDefault,
            GameObject prefab, CarDefinition definition)
        {
            var path = $"Assets/ScriptableObjects/Cars/SO_CarCatalog_{id}.asset";
            var entry = AssetDatabase.LoadAssetAtPath<CarCatalogEntry>(path);
            if (entry == null)
            {
                entry = ScriptableObject.CreateInstance<CarCatalogEntry>();
                AssetDatabase.CreateAsset(entry, path);
            }

            var so = new SerializedObject(entry);
            so.FindProperty("_carId").stringValue = id;
            so.FindProperty("_displayName").stringValue = displayName;
            so.FindProperty("_description").stringValue = description;
            so.FindProperty("_price").intValue = price;
            so.FindProperty("_unlockedByDefault").boolValue = unlockedByDefault;
            so.FindProperty("_previewPrefab").objectReferenceValue = prefab;
            so.FindProperty("_baseDefinition").objectReferenceValue = definition;
            so.FindProperty("_engineUpgrades").boxedValue = UpgradeTrack.CreateDefault("Engine");
            so.FindProperty("_nitroUpgrades").boxedValue = UpgradeTrack.CreateDefault("Nitro");
            so.FindProperty("_brakeUpgrades").boxedValue = UpgradeTrack.CreateDefault("Brake");
            so.ApplyModifiedPropertiesWithoutUndo();
            return entry;
        }

        static CarCatalog CreateCatalog(CarCatalogEntry[] entries)
        {
            const string path = "Assets/ScriptableObjects/Garage/SO_CarCatalog.asset";
            var catalog = AssetDatabase.LoadAssetAtPath<CarCatalog>(path);
            if (catalog == null)
            {
                catalog = ScriptableObject.CreateInstance<CarCatalog>();
                AssetDatabase.CreateAsset(catalog, path);
            }

            var so = new SerializedObject(catalog);
            so.FindProperty("_entries").arraySize = entries.Length;
            for (var i = 0; i < entries.Length; i++)
            {
                so.FindProperty("_entries").GetArrayElementAtIndex(i).objectReferenceValue = entries[i];
            }

            so.ApplyModifiedPropertiesWithoutUndo();
            return catalog;
        }

        static CarCatalogService CreateCatalogService(CarCatalog catalog)
        {
            const string path = "Assets/ScriptableObjects/Garage/SO_CarCatalogService.asset";
            var service = AssetDatabase.LoadAssetAtPath<CarCatalogService>(path);
            if (service == null)
            {
                service = ScriptableObject.CreateInstance<CarCatalogService>();
                AssetDatabase.CreateAsset(service, path);
            }

            var so = new SerializedObject(service);
            so.FindProperty("_catalog").objectReferenceValue = catalog;
            so.ApplyModifiedPropertiesWithoutUndo();
            return service;
        }

        static GameObject CreateGarageUiPrefab()
        {
            const string path = "Assets/Prefabs/UI/PF_GarageScreen.prefab";
            var existing = AssetDatabase.LoadAssetAtPath<GameObject>(path);
            if (existing != null)
            {
                return existing;
            }

            var root = new GameObject("PF_GarageScreen");
            var canvas = root.AddComponent<Canvas>();
            canvas.renderMode = RenderMode.ScreenSpaceOverlay;
            root.AddComponent<CanvasScaler>().uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
            root.AddComponent<GraphicRaycaster>();

            if (Object.FindFirstObjectByType<EventSystem>() == null)
            {
                // Scene will add its own EventSystem
            }

            var garageUi = root.AddComponent<GarageUIView>();
            var rotateZone = CreateUiPanel(root.transform, "RotateZone", new Vector2(0f, 0f), new Vector2(1f, 1f), new Color(0, 0, 0, 0));
            var rotateInput = rotateZone.AddComponent<GarageRotateInput>();

            var topBar = CreateUiPanel(root.transform, "TopBar", new Vector2(0f, 1f), new Vector2(1f, 1f), new Color(0, 0, 0, 0.45f));
            var topRect = topBar.GetComponent<RectTransform>();
            topRect.pivot = new Vector2(0.5f, 1f);
            topRect.sizeDelta = new Vector2(0f, 90f);
            topRect.anchoredPosition = Vector2.zero;

            var carName = CreateTmp(topBar.transform, "CarName", new Vector2(-250f, -20f), 36, TextAlignmentOptions.Left);
            var carDesc = CreateTmp(topBar.transform, "CarDescription", new Vector2(-250f, -55f), 20, TextAlignmentOptions.Left);
            var status = CreateTmp(topBar.transform, "Status", new Vector2(250f, -30f), 28, TextAlignmentOptions.Right);
            var currency = CreateTmp(topBar.transform, "Currency", new Vector2(250f, -60f), 22, TextAlignmentOptions.Right);

            var bottom = CreateUiPanel(root.transform, "BottomPanel", new Vector2(0f, 0f), new Vector2(1f, 0f), new Color(0, 0, 0, 0.5f));
            var bottomRect = bottom.GetComponent<RectTransform>();
            bottomRect.pivot = new Vector2(0.5f, 0f);
            bottomRect.sizeDelta = new Vector2(0f, 180f);

            var prevBtn = CreateButton(bottom.transform, "PrevCar", new Vector2(-420f, 90f), "◀");
            var nextBtn = CreateButton(bottom.transform, "NextCar", new Vector2(-300f, 90f), "▶");
            var purchaseBtn = CreateButton(bottom.transform, "Purchase", new Vector2(-80f, 90f), "BUY");
            var equipBtn = CreateButton(bottom.transform, "Equip", new Vector2(80f, 90f), "EQUIP");
            var paintBtn = CreateButton(bottom.transform, "Paint", new Vector2(260f, 120f), "PAINT");
            var rimBtn = CreateButton(bottom.transform, "Rims", new Vector2(380f, 120f), "RIMS");
            var engineBtn = CreateButton(bottom.transform, "EngineUp", new Vector2(260f, 60f), "ENG+");
            var nitroBtn = CreateButton(bottom.transform, "NitroUp", new Vector2(380f, 60f), "NIT+");
            var brakeBtn = CreateButton(bottom.transform, "BrakeUp", new Vector2(500f, 60f), "BRK+");
            var worldBtn = CreateButton(bottom.transform, "OpenWorld", new Vector2(620f, 90f), "DRIVE");
            var menuBtn = CreateButton(bottom.transform, "MainMenu", new Vector2(740f, 90f), "MENU");

            var engineLvl = CreateTmp(bottom.transform, "EngineLevel", new Vector2(260f, 25f), 18, TextAlignmentOptions.Center);
            var nitroLvl = CreateTmp(bottom.transform, "NitroLevel", new Vector2(380f, 25f), 18, TextAlignmentOptions.Center);
            var brakeLvl = CreateTmp(bottom.transform, "BrakeLevel", new Vector2(500f, 25f), 18, TextAlignmentOptions.Center);

            var sliderGo = new GameObject("SuspensionSlider");
            sliderGo.transform.SetParent(bottom.transform, false);
            var sliderRect = sliderGo.AddComponent<RectTransform>();
            sliderRect.anchoredPosition = new Vector2(80f, 35f);
            sliderRect.sizeDelta = new Vector2(220f, 30f);
            var slider = sliderGo.AddComponent<Slider>();
            slider.minValue = -1f;
            slider.maxValue = 1f;
            slider.value = 0f;
            slider.targetGraphic = sliderGo.AddComponent<Image>();
            ((Image)slider.targetGraphic).color = new Color(0.3f, 0.3f, 0.3f);
            var fill = new GameObject("Fill");
            fill.transform.SetParent(sliderGo.transform, false);
            var fillImage = fill.AddComponent<Image>();
            fillImage.color = new Color(0.2f, 0.7f, 1f);
            slider.fillRect = fill.GetComponent<RectTransform>();

            var so = new SerializedObject(garageUi);
            so.FindProperty("_carNameText").objectReferenceValue = carName;
            so.FindProperty("_carDescriptionText").objectReferenceValue = carDesc;
            so.FindProperty("_carStatusText").objectReferenceValue = status;
            so.FindProperty("_currencyText").objectReferenceValue = currency;
            so.FindProperty("_previousCarButton").objectReferenceValue = prevBtn;
            so.FindProperty("_nextCarButton").objectReferenceValue = nextBtn;
            so.FindProperty("_purchaseButton").objectReferenceValue = purchaseBtn;
            so.FindProperty("_equipButton").objectReferenceValue = equipBtn;
            so.FindProperty("_paintNextButton").objectReferenceValue = paintBtn;
            so.FindProperty("_rimNextButton").objectReferenceValue = rimBtn;
            so.FindProperty("_engineUpgradeButton").objectReferenceValue = engineBtn;
            so.FindProperty("_nitroUpgradeButton").objectReferenceValue = nitroBtn;
            so.FindProperty("_brakeUpgradeButton").objectReferenceValue = brakeBtn;
            so.FindProperty("_openWorldButton").objectReferenceValue = worldBtn;
            so.FindProperty("_mainMenuButton").objectReferenceValue = menuBtn;
            so.FindProperty("_engineLevelText").objectReferenceValue = engineLvl;
            so.FindProperty("_nitroLevelText").objectReferenceValue = nitroLvl;
            so.FindProperty("_brakeLevelText").objectReferenceValue = brakeLvl;
            so.FindProperty("_suspensionSlider").objectReferenceValue = slider;
            so.FindProperty("_rotateInput").objectReferenceValue = rotateInput;
            so.ApplyModifiedPropertiesWithoutUndo();

            var prefab = PrefabUtility.SaveAsPrefabAsset(root, path);
            Object.DestroyImmediate(root);
            return prefab;
        }

        static void SetupGarageScene(CarCatalogService catalogService, GameObject uiPrefab)
        {
            var scene = EditorSceneManager.OpenScene("Assets/Scenes/Garage.unity");

            var floor = GameObject.CreatePrimitive(PrimitiveType.Plane);
            floor.name = "GarageFloor";
            floor.transform.localScale = new Vector3(3f, 1f, 3f);
            floor.isStatic = true;

            var slot = new GameObject("GaragePreviewSlot");
            slot.transform.position = new Vector3(0f, 0.05f, 0f);

            var systems = new GameObject("GarageSystems");
            var save = systems.GetComponent<SaveService>() ?? systems.AddComponent<SaveService>();
            var stateMachine = systems.GetComponent<GameStateMachine>() ?? systems.AddComponent<GameStateMachine>();
            var sceneFlow = systems.GetComponent<SceneFlowManager>() ?? systems.AddComponent<SceneFlowManager>();

            var garageRoot = new GameObject("GarageController");
            var garage = garageRoot.AddComponent<GarageController>();
            var preview = garageRoot.AddComponent<GaragePreviewController>();

            var soGarage = new SerializedObject(garage);
            soGarage.FindProperty("_catalogService").objectReferenceValue = catalogService;
            soGarage.FindProperty("_previewController").objectReferenceValue = preview;
            soGarage.FindProperty("_gameStateMachine").objectReferenceValue = stateMachine;
            soGarage.ApplyModifiedPropertiesWithoutUndo();

            var soPreview = new SerializedObject(preview);
            soPreview.FindProperty("_previewSlot").objectReferenceValue = slot.transform;
            soPreview.ApplyModifiedPropertiesWithoutUndo();

            var ui = (GameObject)PrefabUtility.InstantiatePrefab(uiPrefab);
            var garageUi = ui.GetComponent<GarageUIView>();
            var soUi = new SerializedObject(garageUi);
            soUi.FindProperty("_garageController").objectReferenceValue = garage;
            soUi.FindProperty("_previewController").objectReferenceValue = preview;
            soUi.ApplyModifiedPropertiesWithoutUndo();

            var rotateInput = ui.GetComponentInChildren<GarageRotateInput>(true);
            if (rotateInput != null)
            {
                var soRotate = new SerializedObject(rotateInput);
                soRotate.FindProperty("_previewController").objectReferenceValue = preview;
                soRotate.ApplyModifiedPropertiesWithoutUndo();
            }

            if (Object.FindFirstObjectByType<EventSystem>() == null)
            {
                var es = new GameObject("EventSystem");
                es.AddComponent<EventSystem>();
                es.AddComponent<StandaloneInputModule>();
            }

            var cam = Object.FindFirstObjectByType<UnityEngine.Camera>();
            if (cam != null)
            {
                cam.transform.position = new Vector3(0f, 2.5f, -6f);
                cam.transform.rotation = Quaternion.Euler(12f, 0f, 0f);
            }

            EditorSceneManager.MarkSceneDirty(scene);
            EditorSceneManager.SaveScene(scene);
        }

        static GameObject CreateUiPanel(Transform parent, string name, Vector2 anchorMin, Vector2 anchorMax, Color color)
        {
            var go = new GameObject(name);
            go.transform.SetParent(parent, false);
            var image = go.AddComponent<Image>();
            image.color = color;
            var rect = go.GetComponent<RectTransform>();
            rect.anchorMin = anchorMin;
            rect.anchorMax = anchorMax;
            rect.offsetMin = Vector2.zero;
            rect.offsetMax = Vector2.zero;
            return go;
        }

        static TextMeshProUGUI CreateTmp(Transform parent, string name, Vector2 pos, float size, TextAlignmentOptions align)
        {
            var go = new GameObject(name);
            go.transform.SetParent(parent, false);
            var tmp = go.AddComponent<TextMeshProUGUI>();
            tmp.fontSize = size;
            tmp.alignment = align;
            tmp.text = name;
            var rect = go.GetComponent<RectTransform>();
            rect.anchoredPosition = pos;
            rect.sizeDelta = new Vector2(420f, 40f);
            return tmp;
        }

        static Button CreateButton(Transform parent, string name, Vector2 pos, string label)
        {
            var go = new GameObject(name);
            go.transform.SetParent(parent, false);
            var image = go.AddComponent<Image>();
            image.color = new Color(0.15f, 0.15f, 0.15f, 0.9f);
            var button = go.AddComponent<Button>();
            var rect = go.GetComponent<RectTransform>();
            rect.anchoredPosition = pos;
            rect.sizeDelta = new Vector2(100f, 42f);
            var text = CreateTmp(go.transform, "Label", Vector2.zero, 20, TextAlignmentOptions.Center);
            text.text = label;
            text.rectTransform.sizeDelta = rect.sizeDelta;
            return button;
        }
    }
}
#endif

