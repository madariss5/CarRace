# Advanced Traffic AI System

Production-ready ambient traffic for CarXStreetClone (Unity 6 mobile).

## Quick Setup

1. Run **CarXStreet → Setup → Create Advanced Traffic System**
2. Or run **CarXStreet → Setup → Create Open World System** (includes traffic assets)
3. Open `OpenWorld.unity` and press Play

## Architecture

| Layer | Components |
|-------|------------|
| **Data** | `TrafficVehicleType`, `TrafficDrivingState`, `TrafficSensorReading` |
| **ScriptableObjects** | `TrafficVehicleDefinition`, `TrafficSpawnTable`, `TrafficBehaviorProfile`, `TrafficSettings` |
| **Lanes** | `TrafficLane`, `TrafficIntersection`, `TrafficLightController` |
| **AI** | `TrafficDrivingBrain`, `TrafficSensorSuite`, `TrafficLaneNavigator` |
| **Vehicles** | `TrafficVehicleController`, `EmergencyVehicleController`, `PoliceTrafficVehicleController`, `TrafficVehicleLights` |
| **Spawning** | `TrafficSpawner`, `TrafficDensityManager`, `TrafficVehiclePoolService`, `TrafficAddressablePrefabCache` |
| **World** | `TrafficDistrictTracker` — district-based density from `WorldStreamingService` |

## AI State Machine

`TrafficDrivingBrain` evaluates each fixed tick:

1. **WaitingAtLight** — stop line + red signal (unless emergency/police)
2. **EmergencyBraking** — obstacle within emergency distance
3. **Decelerating / Yielding** — follow-distance speed matching; yield to emergency vehicles
4. **LaneChanging / Overtaking** — lateral offset blend with turn indicators
5. **Reversing** — stuck detection when blocked with near-zero velocity
6. **FollowLane** — default cruise along waypoint lane

## Vehicle Types

| Type | Definition ID | Notes |
|------|---------------|-------|
| Car | `car_sedan` | Default spawn weight |
| SUV | `suv_01` | Slightly slower, wider |
| Truck | `truck_01` | Long follow distance |
| Bus | `bus_01` | Low aggression |
| Police | `police_01` | Ignores lights, pursuit pool |
| Emergency | `emergency_01` | Siren, lane priority |

## Lane System

- Waypoint splines with left/right adjacency
- Per-lane speed limits and stop-line waypoint index
- `TrafficIntersection` links lanes to `TrafficLightController`
- Overtake only when `AllowsOvertake` and right lane is clear

## Visual Feedback

`TrafficVehicleLights` drives inspector-assigned renderers:

- **Brake lights** — deceleration, emergency brake, red light stop
- **Turn indicators** — blink during lane change / overtake
- **Reverse lights** — reversing state

## Pooling & Addressables

- Each `TrafficVehicleDefinition` references a `PoolConfig` prefab
- `TrafficVehiclePoolService` maintains per-vehicle-id pools via `PoolManager`
- `TrafficAddressablePrefabCache` supports optional `Traffic/{vehicleId}` addressable keys
- Run **CarXStreet → Setup → Initialize Addressables Groups** for the Traffic group

## Dynamic Density

`TrafficDensityManager` target count:

```
MaxActiveVehicles × BaseDensity × DistrictMultiplier × SpeedMultiplier
```

`TrafficDistrictTracker` polls `WorldStreamingService.GetDistrictAtPosition()` and updates district multipliers.

## Mobile Optimization

- Sensor raycasts throttled via `TrafficBehaviorProfile.SensorUpdateInterval`
- Reduced simulation rate beyond `ReducedSimulationDistance` from player
- Distance-based spawn/despawn rings in `TrafficSettings`
- Traffic↔Traffic physics collisions disabled (see Physics Layer Setup)

## Inspector Configuration

All tuning is data-driven — no hardcoded scene references:

- Global: `SO_TrafficSettings.asset`
- Behavior: `SO_TrafficBehavior.asset`
- Per vehicle: `Assets/ScriptableObjects/Traffic/Definitions/`
- Spawn weights: `SO_TrafficSpawnTable.asset`

## Integration

- `TrafficManager.BindPlayer()` forwards player transform to spawner, density, and district tracker
- `OpenWorldModeController` binds player on spawn
- `RaceManager` disables traffic during drift races
- `PoliceDispatchService` spawns police units from the spawn table pool

## Adding Custom Vehicles

1. Create `TrafficVehicleDefinition` asset
2. Create prefab with `TrafficVehicleController`, `TrafficDrivingBrain`, `TrafficSensorSuite`, `TrafficVehicleLights`
3. Create `PoolConfig` and assign to definition
4. Add entry to `TrafficSpawnTable`
