#if UNITY_EDITOR
using CarXStreet.Core.Bootstrap;
using CarXStreet.Career.ScriptableObjects;
using CarXStreet.Gameplay.Career;
using CarXStreet.Gameplay.Garage;
using CarXStreet.Gameplay.Racing;
using CarXStreet.Gameplay.OpenWorld;
using CarXStreet.Managers;
using CarXStreet.Player.Spawning;
using CarXStreet.Police;
using CarXStreet.Racing;
using CarXStreet.Racing.ScriptableObjects;
using CarXStreet.Save;
using CarXStreet.Traffic;
using CarXStreet.Traffic.Lanes;
using CarXStreet.UI.Map;
using CarXStreet.World;
using CarXStreet.World.Environment;
using CarXStreet.World.Player;
using CarXStreet.World.ScriptableObjects;
using CarXStreet.World.Streaming;
using CarXStreet.World.Travel;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;

namespace CarXStreet.Editor
{
  public static class OpenWorldSetupEditor
  {
    const string MenuPath = "CarXStreet/Setup/Create Open World System";

    [MenuItem(MenuPath)]
    public static void CreateOpenWorldSystem()
    {
      CareerRaceSetupEditor.CreateCareerRaceSystem();
      TagsAndLayersSetup.ApplyTagsAndLayers();
      PhysicsLayerSetup.ApplyLayerCollisionMatrix();
      PlayerVehicleSetupEditor.CreatePlayerVehicleSystem();
      GarageSetupEditor.CreateGarageSystem();

      var worldMap = CreateWorldMapAsset();
      var streaming = CreateStreamingSettings();
      var trafficSettings = CreateTrafficSettings();
      var dayNight = CreateDayNightProfile();
      var weatherProfiles = CreateWeatherProfiles();

      SetupOpenWorldScene(worldMap, streaming, trafficSettings, dayNight, weatherProfiles);
      AssetDatabase.SaveAssets();
      AssetDatabase.Refresh();
      Debug.Log("[CarXStreet] Open world system created. Open OpenWorld scene and press Play.");
    }

    static WorldMapDefinition CreateWorldMapAsset()
    {
      const string path = "Assets/ScriptableObjects/World/SO_WorldMap.asset";
      var map = AssetDatabase.LoadAssetAtPath<WorldMapDefinition>(path);
      if (map != null) return map;

      map = ScriptableObject.CreateInstance<WorldMapDefinition>();
      AssetDatabase.CreateAsset(map, path);

      var chunks = new[]
      {
        CreateChunk("city_0_0", new Vector2Int(0, 0), World.Data.WorldDistrictType.CityDowntown, true),
        CreateChunk("highway_1_0", new Vector2Int(1, 0), World.Data.WorldDistrictType.Highway, false),
        CreateChunk("residential_-1_0", new Vector2Int(-1, 0), World.Data.WorldDistrictType.CityResidential, false),
        CreateChunk("industrial_0_1", new Vector2Int(0, 1), World.Data.WorldDistrictType.Industrial, false),
        CreateChunk("mountain_0_-1", new Vector2Int(0, -1), World.Data.WorldDistrictType.Mountain, false),
        CreateChunk("desert_1_1", new Vector2Int(1, 1), World.Data.WorldDistrictType.Desert, false),
        CreateChunk("tunnel_-1_1", new Vector2Int(-1, 1), World.Data.WorldDistrictType.Tunnel, false),
        CreateChunk("bridge_1_-1", new Vector2Int(1, -1), World.Data.WorldDistrictType.Bridge, false),
        CreateChunk("gas_0_2", new Vector2Int(0, 2), World.Data.WorldDistrictType.GasStation, false),
        CreateChunk("parking_-1_-1", new Vector2Int(-1, -1), World.Data.WorldDistrictType.Parking, false)
      };

      var so = new SerializedObject(map);
      so.FindProperty("_chunks").arraySize = chunks.Length;
      for (var i = 0; i < chunks.Length; i++)
        so.FindProperty("_chunks").GetArrayElementAtIndex(i).objectReferenceValue = chunks[i];
      so.FindProperty("_defaultOpenWorldSpawnPosition").vector3Value = new Vector3(0f, 0.2f, 0f);
      so.ApplyModifiedPropertiesWithoutUndo();
      return map;
    }

    static WorldChunkDescriptor CreateChunk(string id, Vector2Int grid, World.Data.WorldDistrictType district, bool preload)
    {
      var path = $"Assets/ScriptableObjects/World/Chunks/SO_Chunk_{id}.asset";
      EnsureFolder("Assets/ScriptableObjects/World/Chunks");
      var chunk = AssetDatabase.LoadAssetAtPath<WorldChunkDescriptor>(path);
      if (chunk == null)
      {
        chunk = ScriptableObject.CreateInstance<WorldChunkDescriptor>();
        AssetDatabase.CreateAsset(chunk, path);
      }
      var so = new SerializedObject(chunk);
      so.FindProperty("_chunkId").stringValue = id;
      so.FindProperty("_gridCoordinate").vector2IntValue = grid;
      so.FindProperty("_district").enumValueIndex = (int)district;
      so.FindProperty("_preloadOnStart").boolValue = preload;
      so.ApplyModifiedPropertiesWithoutUndo();
      return chunk;
    }

    static WorldStreamingSettings CreateStreamingSettings()
    {
      const string path = "Assets/ScriptableObjects/World/SO_StreamingSettings.asset";
      var settings = AssetDatabase.LoadAssetAtPath<WorldStreamingSettings>(path);
      if (settings == null)
      {
        settings = ScriptableObject.CreateInstance<WorldStreamingSettings>();
        AssetDatabase.CreateAsset(settings, path);
      }
      return settings;
    }

    static Traffic.ScriptableObjects.TrafficSettings CreateTrafficSettings()
    {
      return TrafficSetupEditor.CreateTrafficSystemAssetsOnly();
    }

    static DayNightCycleProfile CreateDayNightProfile()
    {
      const string path = "Assets/ScriptableObjects/World/SO_DayNight.asset";
      var profile = AssetDatabase.LoadAssetAtPath<DayNightCycleProfile>(path);
      if (profile == null)
      {
        profile = ScriptableObject.CreateInstance<DayNightCycleProfile>();
        AssetDatabase.CreateAsset(profile, path);
      }
      return profile;
    }

    static WeatherProfile[] CreateWeatherProfiles()
    {
      EnsureFolder("Assets/ScriptableObjects/World/Weather");
      return new[]
      {
        CreateWeather("SO_Weather_Clear", WeatherType.Clear, 0f, 0f),
        CreateWeather("SO_Weather_Rain", WeatherType.Rain, 0.02f, 0.8f),
        CreateWeather("SO_Weather_Fog", WeatherType.Fog, 0.05f, 0f)
      };
    }

    static WeatherProfile CreateWeather(string file, WeatherType type, float fog, float rain)
    {
      var path = $"Assets/ScriptableObjects/World/Weather/{file}.asset";
      var profile = AssetDatabase.LoadAssetAtPath<WeatherProfile>(path);
      if (profile == null)
      {
        profile = ScriptableObject.CreateInstance<WeatherProfile>();
        AssetDatabase.CreateAsset(profile, path);
      }
      var so = new SerializedObject(profile);
      so.FindProperty("_weatherType").enumValueIndex = (int)type;
      so.FindProperty("_fogDensity").floatValue = fog;
      so.FindProperty("_rainIntensity").floatValue = rain;
      so.ApplyModifiedPropertiesWithoutUndo();
      return profile;
    }

    static void SetupOpenWorldScene(WorldMapDefinition map, WorldStreamingSettings streaming,
      Traffic.ScriptableObjects.TrafficSettings trafficSettings, DayNightCycleProfile dayNight, WeatherProfile[] weather)
    {
      var scene = EditorSceneManager.OpenScene("Assets/Scenes/OpenWorld.unity");

      var floor = GameObject.CreatePrimitive(PrimitiveType.Plane);
      floor.name = "WorldFloor";
      floor.transform.localScale = new Vector3(20f, 1f, 20f);
      floor.isStatic = true;

      var systems = new GameObject("OpenWorldSystems");
      systems.AddComponent<SaveService>();
      systems.AddComponent<PoolManager>();
      systems.AddComponent<SceneFlowManager>();
      systems.AddComponent<GameStateMachine>();

      var worldRoot = new GameObject("WorldServices");
      var openWorld = worldRoot.AddComponent<OpenWorldController>();
      var streamingService = worldRoot.AddComponent<WorldStreamingService>();
      var dayNightCtrl = worldRoot.AddComponent<DayNightCycleController>();
      var weatherCtrl = worldRoot.AddComponent<WeatherController>();
      var fastTravel = worldRoot.AddComponent<FastTravelService>();
      var respawn = worldRoot.AddComponent<RespawnService>();

      var trafficRoot = new GameObject("TrafficServices");
      var trafficManager = trafficRoot.AddComponent<TrafficManager>();
      var density = trafficRoot.AddComponent<Traffic.Spawning.TrafficDensityManager>();
      trafficRoot.AddComponent<Traffic.Spawning.TrafficAddressablePrefabCache>();
      var poolService = trafficRoot.AddComponent<Traffic.Spawning.TrafficVehiclePoolService>();
      var districtTracker = trafficRoot.AddComponent<Traffic.World.TrafficDistrictTracker>();
      var spawner = trafficRoot.AddComponent<Traffic.Spawning.TrafficSpawner>();
      var laneNetwork = CreateSampleLaneNetwork();

      var policeRoot = new GameObject("PoliceServices");
      var wanted = policeRoot.AddComponent<WantedSystem>();
      var dispatch = policeRoot.AddComponent<PoliceDispatchService>();

      var raceRoot = new GameObject("RaceServices");
      var raceManager = raceRoot.AddComponent<RaceManager>();
      var session = raceRoot.AddComponent<Racing.Session.RaceSessionController>();
      raceRoot.AddComponent<Racing.Session.RaceGridSpawner>();
      raceRoot.AddComponent<Racing.Session.RaceOpponentManager>();
      raceRoot.AddComponent<Racing.Session.RacePositionTracker>();
      var raceFlow = raceRoot.AddComponent<RaceFlowController>();
      raceRoot.AddComponent<DriftScoreReporter>();
      var careerRoot = new GameObject("CareerServices");
      var careerCatalog = AssetDatabase.LoadAssetAtPath<CareerCatalog>("Assets/ScriptableObjects/Career/SO_CareerCatalog.asset");
      var missionService = careerRoot.AddComponent<Career.Services.MissionService>();
      var progression = careerRoot.AddComponent<Career.Services.CareerProgressionService>();
      var careerController = careerRoot.AddComponent<CareerController>();
      var soCareer = new SerializedObject(careerController);
      soCareer.FindProperty("_catalog").objectReferenceValue = careerCatalog;
      soCareer.FindProperty("_missionService").objectReferenceValue = missionService;
      soCareer.FindProperty("_progressionService").objectReferenceValue = progression;
      soCareer.FindProperty("_raceFlow").objectReferenceValue = raceFlow;
      soCareer.ApplyModifiedPropertiesWithoutUndo();

      var soMission = new SerializedObject(missionService);
      soMission.FindProperty("_catalog").objectReferenceValue = careerCatalog;
      soMission.ApplyModifiedPropertiesWithoutUndo();

      var soFlow = new SerializedObject(raceFlow);
      soFlow.FindProperty("_sessionController").objectReferenceValue = session;
      soFlow.FindProperty("_raceManager").objectReferenceValue = raceManager;
      soFlow.FindProperty("_careerProgression").objectReferenceValue = progression;
      soFlow.ApplyModifiedPropertiesWithoutUndo();

      var soSession = new SerializedObject(session);
      soSession.FindProperty("_raceManager").objectReferenceValue = raceManager;
      soSession.ApplyModifiedPropertiesWithoutUndo();

      CreateSampleRaceGate(session);

      var mapRoot = new GameObject("MapServices");
      var minimapCamGo = new GameObject("MinimapCamera");
      minimapCamGo.transform.SetParent(mapRoot.transform);
      minimapCamGo.AddComponent<UnityEngine.Camera>();
      var minimap = minimapCamGo.AddComponent<MinimapController>();
      var gps = mapRoot.AddComponent<GpsNavigationService>();
      var marker = new GameObject("DestinationMarker");
      marker.transform.SetParent(mapRoot.transform);
      marker.AddComponent<DestinationMarkerController>();

      var spawn = new GameObject("PlayerSpawn");
      spawn.transform.position = map.DefaultOpenWorldSpawnPosition;

      var mode = systems.AddComponent<OpenWorldModeController>();
      var stateMachine = systems.GetComponent<GameStateMachine>();
      WireModeController(mode, openWorld, streamingService, trafficManager, wanted, dispatch, raceManager, minimap, gps, respawn, fastTravel, stateMachine);

      var catalogService = AssetDatabase.LoadAssetAtPath<CarCatalogService>("Assets/ScriptableObjects/Garage/SO_CarCatalogService.asset");
      var vehiclePrefab = AssetDatabase.LoadAssetAtPath<GameObject>("Assets/Prefabs/Cars/PF_PlayerVehicle.prefab");
      if (vehiclePrefab != null)
      {
        var spawnerGo = new GameObject("PlayerVehicleSpawner");
        var playerSpawner = spawnerGo.AddComponent<PlayerVehicleSpawner>();
        var loadout = spawnerGo.AddComponent<GarageLoadoutApplier>();
        var soSpawn = new SerializedObject(playerSpawner);
        soSpawn.FindProperty("_vehiclePrefab").objectReferenceValue = vehiclePrefab;
        soSpawn.FindProperty("_catalogService").objectReferenceValue = catalogService;
        soSpawn.FindProperty("_spawnPoint").objectReferenceValue = spawn.transform;
        soSpawn.FindProperty("_useSavedGarageLoadout").boolValue = true;
        soSpawn.FindProperty("_loadoutApplier").objectReferenceValue = loadout;
        soSpawn.ApplyModifiedPropertiesWithoutUndo();
        var soLoadout = new SerializedObject(loadout);
        soLoadout.FindProperty("_catalogService").objectReferenceValue = catalogService;
        soLoadout.ApplyModifiedPropertiesWithoutUndo();
      }

      var sun = GameObject.Find("Directional Light");
      var soWorld = new SerializedObject(openWorld);
      soWorld.FindProperty("_worldMap").objectReferenceValue = map;
      soWorld.FindProperty("_streamingService").objectReferenceValue = streamingService;
      soWorld.FindProperty("_dayNightCycle").objectReferenceValue = dayNightCtrl;
      soWorld.FindProperty("_weatherController").objectReferenceValue = weatherCtrl;
      soWorld.FindProperty("_fastTravelService").objectReferenceValue = fastTravel;
      soWorld.FindProperty("_respawnService").objectReferenceValue = respawn;
      soWorld.FindProperty("_gameStateMachine").objectReferenceValue = stateMachine;
      soWorld.FindProperty("_playerSpawnPoint").objectReferenceValue = spawn.transform;
      soWorld.ApplyModifiedPropertiesWithoutUndo();

      var soStream = new SerializedObject(streamingService);
      soStream.FindProperty("_worldMap").objectReferenceValue = map;
      soStream.FindProperty("_settings").objectReferenceValue = streaming;
      soStream.FindProperty("_playerTransform").objectReferenceValue = spawn.transform;
      soStream.ApplyModifiedPropertiesWithoutUndo();

      var soDay = new SerializedObject(dayNightCtrl);
      soDay.FindProperty("_profile").objectReferenceValue = dayNight;
      soDay.FindProperty("_sunLight").objectReferenceValue = sun != null ? sun.GetComponent<Light>() : null;
      soDay.ApplyModifiedPropertiesWithoutUndo();

      var soWeather = new SerializedObject(weatherCtrl);
      soWeather.FindProperty("_profiles").arraySize = weather.Length;
      for (var i = 0; i < weather.Length; i++)
        soWeather.FindProperty("_profiles").GetArrayElementAtIndex(i).objectReferenceValue = weather[i];
      soWeather.FindProperty("_currentProfile").objectReferenceValue = weather[0];
      soWeather.ApplyModifiedPropertiesWithoutUndo();

      var soTraffic = new SerializedObject(spawner);
      soTraffic.FindProperty("_settings").objectReferenceValue = trafficSettings;
      soTraffic.FindProperty("_densityManager").objectReferenceValue = density;
      soTraffic.FindProperty("_poolService").objectReferenceValue = poolService;
      soTraffic.FindProperty("_laneNetworks").arraySize = 1;
      soTraffic.FindProperty("_laneNetworks").GetArrayElementAtIndex(0).objectReferenceValue = laneNetwork;
      soTraffic.ApplyModifiedPropertiesWithoutUndo();

      var soPool = new SerializedObject(poolService);
      soPool.FindProperty("_settings").objectReferenceValue = trafficSettings;
      soPool.ApplyModifiedPropertiesWithoutUndo();

      var soDistrict = new SerializedObject(districtTracker);
      soDistrict.FindProperty("_streamingService").objectReferenceValue = streamingService;
      soDistrict.FindProperty("_densityManager").objectReferenceValue = density;
      soDistrict.FindProperty("_playerTransform").objectReferenceValue = spawn.transform;
      soDistrict.ApplyModifiedPropertiesWithoutUndo();

      var soTm = new SerializedObject(trafficManager);
      soTm.FindProperty("_spawner").objectReferenceValue = spawner;
      soTm.FindProperty("_densityManager").objectReferenceValue = density;
      soTm.FindProperty("_districtTracker").objectReferenceValue = districtTracker;
      soTm.ApplyModifiedPropertiesWithoutUndo();

      EditorSceneManager.MarkSceneDirty(scene);
      EditorSceneManager.SaveScene(scene);
    }

    static TrafficLaneNetwork CreateSampleLaneNetwork()
    {
      var root = new GameObject("TrafficLaneNetwork");
      var network = root.AddComponent<TrafficLaneNetwork>();
      var lane = new GameObject("MainLane").AddComponent<TrafficLane>();
      lane.transform.SetParent(root.transform);
      var points = new Transform[4];
      for (var i = 0; i < 4; i++)
      {
        var p = new GameObject($"P{i}").transform;
        p.SetParent(lane.transform);
        p.localPosition = new Vector3(0f, 0f, i * 40f);
        points[i] = p;
      }
      var so = new SerializedObject(lane);
      so.FindProperty("_waypoints").arraySize = 4;
      for (var i = 0; i < 4; i++)
        so.FindProperty("_waypoints").GetArrayElementAtIndex(i).objectReferenceValue = points[i];
      so.ApplyModifiedPropertiesWithoutUndo();
      network.RegisterLane(lane);
      return network;
    }

    static void CreateSampleRaceGate(Racing.Session.RaceSessionController session)
    {
      const string racePath = "Assets/ScriptableObjects/Racing/SO_Race_Sprint01.asset";
      EnsureFolder("Assets/ScriptableObjects/Racing");
      var race = AssetDatabase.LoadAssetAtPath<RaceDefinition>(racePath);
      if (race == null)
      {
        race = ScriptableObject.CreateInstance<RaceDefinition>();
        AssetDatabase.CreateAsset(race, racePath);
        var so = new SerializedObject(race);
        so.FindProperty("_raceId").stringValue = "sprint_01";
        so.FindProperty("_displayName").stringValue = "City Sprint";
        so.ApplyModifiedPropertiesWithoutUndo();
      }

      var gridRoot = new GameObject("RaceGrid");
      var slots = new Transform[4];
      for (var i = 0; i < 4; i++)
      {
        var slot = new GameObject($"GridSlot_{i}").transform;
        slot.SetParent(gridRoot.transform);
        slot.localPosition = new Vector3(0f, 0f, i * 4f);
        slots[i] = slot;
      }

      var gate = new GameObject("RaceGate_Sprint01");
      gate.AddComponent<BoxCollider>().isTrigger = true;
      var start = gate.AddComponent<RaceStartPoint>();
      var trigger = gate.AddComponent<RaceGateTrigger>();
      var soStart = new SerializedObject(start);
      soStart.FindProperty("_raceDefinition").objectReferenceValue = race;
      var slotsProp = soStart.FindProperty("_gridSlots");
      slotsProp.arraySize = slots.Length;
      for (var i = 0; i < slots.Length; i++)
      {
        slotsProp.GetArrayElementAtIndex(i).objectReferenceValue = slots[i];
      }
      soStart.ApplyModifiedPropertiesWithoutUndo();
      var soGate = new SerializedObject(trigger);
      soGate.FindProperty("_startPoint").objectReferenceValue = start;
      soGate.FindProperty("_sessionController").objectReferenceValue = session;
      soGate.ApplyModifiedPropertiesWithoutUndo();
      gate.transform.position = new Vector3(20f, 1f, 20f);
      gridRoot.transform.position = gate.transform.position;
    }

    static void WireModeController(OpenWorldModeController mode, OpenWorldController openWorld,
      WorldStreamingService streaming, TrafficManager traffic, WantedSystem wanted, PoliceDispatchService dispatch,
      RaceManager race, MinimapController minimap, GpsNavigationService gps, RespawnService respawn, FastTravelService fastTravel,
      GameStateMachine stateMachine)
    {
      var so = new SerializedObject(mode);
      so.FindProperty("_openWorldController").objectReferenceValue = openWorld;
      so.FindProperty("_streamingService").objectReferenceValue = streaming;
      so.FindProperty("_trafficManager").objectReferenceValue = traffic;
      so.FindProperty("_wantedSystem").objectReferenceValue = wanted;
      so.FindProperty("_policeDispatch").objectReferenceValue = dispatch;
      so.FindProperty("_raceManager").objectReferenceValue = race;
      so.FindProperty("_minimap").objectReferenceValue = minimap;
      so.FindProperty("_gps").objectReferenceValue = gps;
      so.FindProperty("_respawnService").objectReferenceValue = respawn;
      so.FindProperty("_fastTravelService").objectReferenceValue = fastTravel;
      so.FindProperty("_gameStateMachine").objectReferenceValue = stateMachine;
      so.ApplyModifiedPropertiesWithoutUndo();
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
