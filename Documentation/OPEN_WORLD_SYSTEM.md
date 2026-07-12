# Open World System

Production-ready open world architecture for CarXStreetClone (Unity 6 mobile).

## Quick Setup

1. Run **CarXStreet → Setup → Create Player Vehicle System**
2. Run **CarXStreet → Setup → Create Garage System**
3. Run **CarXStreet → Setup → Create Open World System**
4. Open `Assets/Scenes/OpenWorld.unity` and press Play

## Module Map

| Assembly | Responsibility |
|----------|----------------|
| **CarXStreet.World** | Streaming, districts, day/night, weather, fast travel, respawn |
| **CarXStreet.Traffic** | AI traffic, lanes, lights, density, pooling |
| **CarXStreet.AI** | Lane follow agents, police chase AI |
| **CarXStreet.Racing** | Sprint/circuit/drift/time trial, rewards |
| **CarXStreet.Police** | Wanted levels, dispatch, roadblocks |
| **CarXStreet.Gameplay** | `OpenWorldModeController` orchestration |
| **CarXStreet.UI** | Minimap, GPS, waypoints |

## World Streaming

- `WorldMapDefinition` — chunk catalog across districts
- `WorldStreamingService` — Addressables ring loading with placeholder fallback
- Districts: City, Highway, Residential, Industrial, Mountain, Desert, Tunnel, Bridge, Gas Station, Parking

## Player Flow

```
Garage (DRIVE) → OpenWorld scene → PlayerVehicleSpawner
    → GarageLoadoutApplier → OpenWorldModeController.BindPlayer()
```

- **Free roam:** `GameState.OpenWorld`
- **Respawn:** `RespawnService` on fall/rollover
- **Fast travel:** `FastTravelService` + discovered points in save data

## Traffic

- `TrafficManager` + `TrafficSpawner` + `TrafficDensityManager` + `TrafficVehiclePoolService`
- Advanced AI: `TrafficDrivingBrain` (lane follow, overtake, emergency brake, traffic lights, reverse)
- See [TRAFFIC_AI_SYSTEM.md](TRAFFIC_AI_SYSTEM.md) for full documentation
- `TrafficLane` / `TrafficLaneNetwork` — waypoint lanes with lane changing
- `TrafficLightController` + `TrafficIntersection` — intersection phases
- `EmergencyVehicleController` / `PoliceTrafficVehicleController` — sirens + pooled spawns
- `PedestrianPlaceholder` — future NPC hook

## Races

| Type | Class / Logic |
|------|----------------|
| Sprint | `RaceManager` checkpoint sequence |
| Circuit | Multi-lap via `RaceDefinition.Laps` |
| Drift | `TargetDriftScore` evaluation |
| Time Trial | `TimeLimitSeconds` |

- `RaceGateTrigger` + `RaceStartPoint` in open world
- `RaceRewardService` grants currency via `ISaveService`

## Police

- `WantedSystem` — heat 0–5 from speeding/collisions
- `PoliceDispatchService` — spawns pursuit units + roadblocks
- `OffenseDetector` on player vehicle
- `PoliceChaseAI` — pursuit steering

## Map

- `MinimapController` — orthographic follow camera
- `GpsNavigationService` — route line + destination
- `WaypointMarker` — user destinations
- `DestinationMarkerController` — world marker

## World Systems

- `DayNightCycleController` — sun rotation, ambient/fog gradients
- `WeatherController` — clear/rain/fog/storm profiles, rain particles, reflection probes

## Events (ScriptableObject)

- `ChunkLoadedEvent`
- `WantedLevelChangedEvent`
- `RaceStartedEvent`
- `WeatherChangedEvent`

## Optimization

- Addressables async chunk loads with concurrency cap
- Traffic/police object pooling via `PoolManager`
- Static chunk placeholders marked `isStatic`
- Occlusion-friendly renderer hints on streamed chunks
- Mobile streaming interval + despawn rings

## Save Data Extensions

`PlayerSaveData` now includes:
- `DiscoveredFastTravelIds[]`
- `LastSpawnX/Y/Z/Yaw`

## Adding Content

1. Create environment prefabs under `Assets/Addressables/Environment/`
2. Add `WorldChunkDescriptor` entries to `SO_WorldMap.asset`
3. Run **CarXStreet → Setup → Initialize Addressables Groups**
4. Place `TrafficLaneNetwork` and `RaceStartPoint` in chunks
