#if UNITY_EDITOR
using CarXStreet.Cars.Audio;
using CarXStreet.Cars.Integration;
using CarXStreet.Cars.Physics;
using CarXStreet.Cars.ScriptableObjects;
using CarXStreet.Input;
using CarXStreet.Input.Mobile;
using CarXStreet.Player;
using CarXStreet.UI.Mobile;
using CarXStreet.UI.Vehicle;
using CarXStreet.Utilities.Constants;
using Unity.Cinemachine;
using UnityEditor;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.UI;
using TMPro;

namespace CarXStreet.Editor
{
    /// <summary>
    /// Creates default car definition, player vehicle prefab, and Test scene driving sandbox.
    /// </summary>
    public static class PlayerVehicleSetupEditor
    {
        const string MenuPath = "CarXStreet/Setup/Create Player Vehicle System";

        [MenuItem(MenuPath)]
        public static void CreatePlayerVehicleSystem()
        {
            EnsureFolders();
            var definition = CreateOrLoadCarDefinition();
            var audioProfile = CreateOrLoadAudioProfile();
            var drivingInput = LoadDrivingInputAsset();
            var prefab = CreateVehiclePrefab(definition, audioProfile);
            SetupTestScene(prefab, definition, drivingInput);
            AssetDatabase.SaveAssets();
            AssetDatabase.Refresh();
            Debug.Log("[CarXStreet] Player vehicle system created. Open Test scene and press Play.");
        }

        static void EnsureFolders()
        {
            CreateFolder("Assets/Art/Cars");
            CreateFolder("Assets/Prefabs/Cars");
            CreateFolder("Assets/ScriptableObjects/Cars");
            CreateFolder("Assets/ScriptableObjects/Audio");
            CreateFolder("Assets/Prefabs/UI");
        }

        static void CreateFolder(string path)
        {
            if (!AssetDatabase.IsValidFolder(path))
            {
                var parent = System.IO.Path.GetDirectoryName(path)?.Replace('\\', '/');
                var folder = System.IO.Path.GetFileName(path);
                if (!string.IsNullOrEmpty(parent))
                {
                    AssetDatabase.CreateFolder(parent, folder);
                }
            }
        }

        static CarDefinition CreateOrLoadCarDefinition()
        {
            const string path = "Assets/ScriptableObjects/Cars/SO_CarDefinition_Sport01.asset";
            var existing = AssetDatabase.LoadAssetAtPath<CarDefinition>(path);
            if (existing != null)
            {
                return existing;
            }

            var asset = ScriptableObject.CreateInstance<CarDefinition>();
            AssetDatabase.CreateAsset(asset, path);
            return asset;
        }

        static VehicleAudioProfile CreateOrLoadAudioProfile()
        {
            const string path = "Assets/ScriptableObjects/Audio/SO_VehicleAudio_Default.asset";
            var existing = AssetDatabase.LoadAssetAtPath<VehicleAudioProfile>(path);
            if (existing != null)
            {
                return existing;
            }

            var asset = ScriptableObject.CreateInstance<VehicleAudioProfile>();
            AssetDatabase.CreateAsset(asset, path);
            return asset;
        }

        static InputActionAsset LoadDrivingInputAsset()
        {
            return AssetDatabase.LoadAssetAtPath<InputActionAsset>("Assets/Settings/Input/Driving.inputactions");
        }

        static GameObject CreateVehiclePrefab(CarDefinition definition, VehicleAudioProfile audioProfile)
        {
            const string path = "Assets/Prefabs/Cars/PF_PlayerVehicle.prefab";
            var existing = AssetDatabase.LoadAssetAtPath<GameObject>(path);
            if (existing != null)
            {
                return existing;
            }

            var root = new GameObject("PF_PlayerVehicle");
            var body = GameObject.CreatePrimitive(PrimitiveType.Cube);
            body.name = "Body";
            body.transform.SetParent(root.transform, false);
            body.transform.localScale = new Vector3(1.8f, 0.5f, 4.2f);
            body.transform.localPosition = new Vector3(0f, 0.55f, 0f);
            Object.DestroyImmediate(body.GetComponent<BoxCollider>());

            var rb = root.AddComponent<Rigidbody>();
            rb.mass = definition.VehicleMass;
            rb.interpolation = RigidbodyInterpolation.Interpolate;
            rb.collisionDetectionMode = CollisionDetectionMode.ContinuousDynamic;

            var box = root.AddComponent<BoxCollider>();
            box.center = new Vector3(0f, 0.55f, 0f);
            box.size = new Vector3(1.8f, 0.5f, 4.2f);

            var wheelsRoot = CreateWheelHierarchy(root.transform);
            var motor = root.AddComponent<WheelColliderVehicleMotor>();
            root.AddComponent<ImportedRacingVehicleBridge>();
            root.AddComponent<PlayerVehicleController>();
            root.AddComponent<VehicleEngineAudio>();
            root.AddComponent<VehicleSkidAudio>();
            root.AddComponent<VehicleCollisionAudio>();

            AssignMotorWheels(motor, wheelsRoot);

            var soMotor = new SerializedObject(motor);
            soMotor.FindProperty("_carDefinition").objectReferenceValue = definition;
            soMotor.ApplyModifiedPropertiesWithoutUndo();

            var soEngine = new SerializedObject(root.GetComponent<VehicleEngineAudio>());
            soEngine.FindProperty("_profile").objectReferenceValue = audioProfile;
            soEngine.FindProperty("_motor").objectReferenceValue = motor;
            soEngine.ApplyModifiedPropertiesWithoutUndo();

            var soSkid = new SerializedObject(root.GetComponent<VehicleSkidAudio>());
            soSkid.FindProperty("_profile").objectReferenceValue = audioProfile;
            soSkid.FindProperty("_motor").objectReferenceValue = motor;
            soSkid.ApplyModifiedPropertiesWithoutUndo();

            var soCollision = new SerializedObject(root.GetComponent<VehicleCollisionAudio>());
            soCollision.FindProperty("_profile").objectReferenceValue = audioProfile;
            soCollision.ApplyModifiedPropertiesWithoutUndo();

            CreateAnchor(root.transform, "Camera_Follow", new Vector3(0f, 1.2f, -0.2f));
            CreateAnchor(root.transform, "Camera_Hood", new Vector3(0f, 0.85f, 1.6f));
            CreateAnchor(root.transform, "Camera_Cockpit", new Vector3(-0.35f, 0.95f, 0.4f));

            var prefab = PrefabUtility.SaveAsPrefabAsset(root, path);
            Object.DestroyImmediate(root);
            return prefab;
        }

        static Transform CreateWheelHierarchy(Transform root)
        {
            var configs = new (string name, Vector3 pos, bool motor, bool steer, bool handbrake)[]
            {
                ("Wheel_FL", new Vector3(-0.9f, 0.34f, 1.35f), true, true, false),
                ("Wheel_FR", new Vector3(0.9f, 0.34f, 1.35f), true, true, false),
                ("Wheel_RL", new Vector3(-0.9f, 0.34f, -1.35f), true, false, true),
                ("Wheel_RR", new Vector3(0.9f, 0.34f, -1.35f), true, false, true)
            };

            var container = new GameObject("Wheels").transform;
            container.SetParent(root, false);

            foreach (var (name, pos, _, _, _) in configs)
            {
                var wheelRoot = new GameObject(name);
                wheelRoot.transform.SetParent(container, false);
                wheelRoot.transform.localPosition = pos;

                var collider = wheelRoot.AddComponent<WheelCollider>();
                collider.radius = 0.34f;
                collider.mass = 20f;
                collider.suspensionDistance = 0.18f;
                var spring = collider.suspensionSpring;
                spring.spring = 35000f;
                spring.damper = 4500f;
                collider.suspensionSpring = spring;

                var visual = GameObject.CreatePrimitive(PrimitiveType.Cylinder);
                visual.name = "Visual";
                visual.transform.SetParent(wheelRoot.transform, false);
                visual.transform.localRotation = Quaternion.Euler(0f, 0f, 90f);
                visual.transform.localScale = new Vector3(0.68f, 0.12f, 0.68f);
                Object.DestroyImmediate(visual.GetComponent<Collider>());
            }

            return container;
        }

        static void AssignMotorWheels(WheelColliderVehicleMotor motor, Transform wheelsRoot)
        {
            var so = new SerializedObject(motor);
            var array = so.FindProperty("_wheels");
            array.arraySize = 4;
            SetWheelElement(array, 0, wheelsRoot, "Wheel_FL", true, true, false);
            SetWheelElement(array, 1, wheelsRoot, "Wheel_FR", true, true, false);
            SetWheelElement(array, 2, wheelsRoot, "Wheel_RL", true, false, true);
            SetWheelElement(array, 3, wheelsRoot, "Wheel_RR", true, false, true);
            so.ApplyModifiedPropertiesWithoutUndo();
        }

        static void SetWheelElement(SerializedProperty array, int index, Transform wheelsRoot, string wheelName,
            bool motor, bool steer, bool handbrake)
        {
            var wheelTransform = wheelsRoot.Find(wheelName);
            var element = array.GetArrayElementAtIndex(index);
            element.FindPropertyRelative("_collider").objectReferenceValue = wheelTransform.GetComponent<WheelCollider>();
            element.FindPropertyRelative("_visual").objectReferenceValue = wheelTransform.Find("Visual");
            element.FindPropertyRelative("_motor").boolValue = motor;
            element.FindPropertyRelative("_steer").boolValue = steer;
            element.FindPropertyRelative("_handbrake").boolValue = handbrake;
            element.FindPropertyRelative("_brake").boolValue = true;
        }

        static void CreateAnchor(Transform parent, string name, Vector3 localPos)
        {
            var anchor = new GameObject(name);
            anchor.transform.SetParent(parent, false);
            anchor.transform.localPosition = localPos;
        }

        static void SetupTestScene(GameObject vehiclePrefab, CarDefinition definition, InputActionAsset drivingInput)
        {
            var scene = UnityEditor.SceneManagement.EditorSceneManager.OpenScene("Assets/Scenes/Test.unity");
            var ground = GameObject.CreatePrimitive(PrimitiveType.Plane);
            ground.name = "Ground";
            ground.transform.localScale = new Vector3(8f, 1f, 8f);
            ground.isStatic = true;
            ground.layer = LayerMask.NameToLayer(GameLayers.Ground);

            var spawn = new GameObject("VehicleSpawn");
            spawn.transform.position = new Vector3(0f, 0.2f, 0f);

            var systems = new GameObject("DrivingSystems");
            var inputService = systems.AddComponent<InputService>();
            var reader = systems.AddComponent<DrivingInputReader>();
            var composite = systems.AddComponent<CompositeDrivingInputProvider>();
            systems.AddComponent<MobileDrivingInputBridge>();

            var soReader = new SerializedObject(reader);
            soReader.FindProperty("_inputActions").objectReferenceValue = drivingInput;
            soReader.ApplyModifiedPropertiesWithoutUndo();

            var soInput = new SerializedObject(inputService);
            soInput.FindProperty("_keyboardReader").objectReferenceValue = reader;
            soInput.FindProperty("_compositeProvider").objectReferenceValue = composite;
            soInput.ApplyModifiedPropertiesWithoutUndo();

            var vehicle = (GameObject)PrefabUtility.InstantiatePrefab(vehiclePrefab);
            vehicle.transform.SetParent(null);
            vehicle.transform.position = spawn.transform.position;
            vehicle.transform.rotation = spawn.transform.rotation;

            var mainCam = Object.FindFirstObjectByType<UnityEngine.Camera>();
            if (mainCam == null)
            {
                var camGo = new GameObject("Main Camera");
                mainCam = camGo.AddComponent<UnityEngine.Camera>();
                camGo.tag = GameTags.MainCamera;
                camGo.AddComponent<AudioListener>();
            }

            mainCam.gameObject.AddComponent<CinemachineBrain>();
            var rigRoot = new GameObject("VehicleCameraRig");
            var rig = rigRoot.AddComponent<CarXStreet.Camera.VehicleCameraRig>();
            CreateCinemachineCamera(rigRoot.transform, "CM_Follow", vehicle.transform.Find("Camera_Follow"), 20);
            CreateCinemachineCamera(rigRoot.transform, "CM_Hood", vehicle.transform.Find("Camera_Hood"), 10);
            CreateCinemachineCamera(rigRoot.transform, "CM_Cockpit", vehicle.transform.Find("Camera_Cockpit"), 10);

            var playerController = vehicle.GetComponent<PlayerVehicleController>();
            var soPlayer = new SerializedObject(playerController);
            soPlayer.FindProperty("_motorFallback").objectReferenceValue = vehicle.GetComponent<WheelColliderVehicleMotor>();
            soPlayer.FindProperty("_cameraRigComponent").objectReferenceValue = rig;
            soPlayer.FindProperty("_inputService").objectReferenceValue = inputService;
            soPlayer.ApplyModifiedPropertiesWithoutUndo();

            var soRig = new SerializedObject(rig);
            soRig.FindProperty("_followCamera").objectReferenceValue = rigRoot.transform.Find("CM_Follow").GetComponent<CinemachineCamera>();
            soRig.FindProperty("_hoodCamera").objectReferenceValue = rigRoot.transform.Find("CM_Hood").GetComponent<CinemachineCamera>();
            soRig.FindProperty("_cockpitCamera").objectReferenceValue = rigRoot.transform.Find("CM_Cockpit").GetComponent<CinemachineCamera>();
            soRig.FindProperty("_followTarget").objectReferenceValue = vehicle.transform.Find("Camera_Follow");
            soRig.FindProperty("_hoodAnchor").objectReferenceValue = vehicle.transform.Find("Camera_Hood");
            soRig.FindProperty("_cockpitAnchor").objectReferenceValue = vehicle.transform.Find("Camera_Cockpit");
            soRig.ApplyModifiedPropertiesWithoutUndo();

            var hudCanvas = CreateHudCanvas(vehicle.GetComponent<WheelColliderVehicleMotor>());
            CreateMobileControlsCanvas(systems.GetComponent<MobileDrivingInputBridge>());

            UnityEditor.SceneManagement.EditorSceneManager.MarkSceneDirty(scene);
            UnityEditor.SceneManagement.EditorSceneManager.SaveScene(scene);
        }

        static void CreateCinemachineCamera(Transform parent, string name, Transform target, int priority)
        {
            var go = new GameObject(name);
            go.transform.SetParent(parent, false);
            var cam = go.AddComponent<CinemachineCamera>();
            cam.Priority = priority;
            cam.Target.TrackingTarget = target;
            cam.Target.LookAtTarget = target;
        }

        static GameObject CreateHudCanvas(WheelColliderVehicleMotor motor)
        {
            var canvasGo = new GameObject("VehicleHUD");
            var canvas = canvasGo.AddComponent<Canvas>();
            canvas.renderMode = RenderMode.ScreenSpaceOverlay;
            canvasGo.AddComponent<CanvasScaler>().uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
            canvasGo.AddComponent<GraphicRaycaster>();

            var hud = canvasGo.AddComponent<VehicleHudController>();
            var speedText = CreateTmpText(canvasGo.transform, "SpeedText", new Vector2(-200f, -180f), 48);
            var rpmText = CreateTmpText(canvasGo.transform, "RpmText", new Vector2(200f, -180f), 36);
            var gearText = CreateTmpText(canvasGo.transform, "GearText", new Vector2(0f, -120f), 64);

            var speedometer = canvasGo.AddComponent<SpeedometerDisplay>();
            var rpmGauge = canvasGo.AddComponent<RpmGaugeDisplay>();
            var gearDisplay = canvasGo.AddComponent<GearDisplay>();

            SetPrivateField(speedometer, "_speedText", speedText);
            SetPrivateField(rpmGauge, "_rpmText", rpmText);
            SetPrivateField(gearDisplay, "_gearText", gearText);

            var nitroBar = new GameObject("NitroBar");
            nitroBar.transform.SetParent(canvasGo.transform, false);
            var image = nitroBar.AddComponent<Image>();
            image.type = Image.Type.Filled;
            image.fillMethod = Image.FillMethod.Horizontal;
            image.color = new Color(0.2f, 0.8f, 1f, 0.8f);
            var rect = nitroBar.GetComponent<RectTransform>();
            rect.anchorMin = new Vector2(0.3f, 0.05f);
            rect.anchorMax = new Vector2(0.7f, 0.08f);
            rect.offsetMin = rect.offsetMax = Vector2.zero;

            var soHud = new SerializedObject(hud);
            soHud.FindProperty("_motorFallback").objectReferenceValue = motor;
            soHud.FindProperty("_speedometer").objectReferenceValue = speedometer;
            soHud.FindProperty("_rpmGauge").objectReferenceValue = rpmGauge;
            soHud.FindProperty("_gearDisplay").objectReferenceValue = gearDisplay;
            soHud.FindProperty("_nitroFillBar").objectReferenceValue = image;
            soHud.ApplyModifiedPropertiesWithoutUndo();

            return canvasGo;
        }

        static void CreateMobileControlsCanvas(MobileDrivingInputBridge bridge)
        {
            var canvasGo = new GameObject("MobileDrivingControls");
            var canvas = canvasGo.AddComponent<Canvas>();
            canvas.renderMode = RenderMode.ScreenSpaceOverlay;
            canvasGo.AddComponent<CanvasScaler>().uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
            canvasGo.AddComponent<GraphicRaycaster>();
            var view = canvasGo.AddComponent<MobileDrivingControlsView>();
            SetPrivateField(view, "_inputBridge", bridge);
        }

        static TextMeshProUGUI CreateTmpText(Transform parent, string name, Vector2 anchoredPos, float fontSize)
        {
            var go = new GameObject(name);
            go.transform.SetParent(parent, false);
            var tmp = go.AddComponent<TextMeshProUGUI>();
            tmp.alignment = TextAlignmentOptions.Center;
            tmp.fontSize = fontSize;
            tmp.text = "0";
            var rect = go.GetComponent<RectTransform>();
            rect.anchoredPosition = anchoredPos;
            rect.sizeDelta = new Vector2(240f, 80f);
            return tmp;
        }

        static void SetPrivateField(object target, string field, object value)
        {
            var fieldInfo = target.GetType().GetField(field,
                System.Reflection.BindingFlags.NonPublic | System.Reflection.BindingFlags.Instance);
            fieldInfo?.SetValue(target, value);
        }
    }
}
#endif
