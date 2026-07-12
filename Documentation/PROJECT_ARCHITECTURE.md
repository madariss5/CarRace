# CarX Street Clone — Project Architecture

Unity **6000.3 LTS** mobile open-world racing project. This document describes every major folder, convention, and architectural decision. **No gameplay systems are implemented yet** — only scaffolding.

---

## Table of Contents

1. [Design Goals](#design-goals)
2. [High-Level Architecture](#high-level-architecture)
3. [Folder Reference](#folder-reference)
4. [Script Modules & Assembly Definitions](#script-modules--assembly-definitions)
5. [Namespaces](#namespaces)
6. [Scenes & Boot Flow](#scenes--boot-flow)
7. [Packages & Engine Setup](#packages--engine-setup)
8. [Performance Strategy (60 FPS Mobile)](#performance-strategy-60-fps-mobile)
9. [Addressables](#addressables)
10. [Object Pooling](#object-pooling)
11. [Scriptable Objects](#scriptable-objects)
12. [Dependency Injection](#dependency-injection)
13. [Editor Menu Tools](#editor-menu-tools)
14. [Naming Conventions](#naming-conventions)
15. [Next Steps](#next-steps)

---

## Design Goals

| Goal | Approach |
|------|----------|
| **Clean Architecture** | Core interfaces + feature assemblies; dependencies point inward |
| **SOLID** | `ISceneFlowService`, `IGameService`, `IObjectPool<T>`, event channels |
| **Modularity** | 14 runtime assemblies + 1 editor assembly |
| **Scalability** | Addressables for content streaming; pooled traffic/VFX |
| **Mobile-first** | URP Mobile RP asset, 3-tier quality, ARM64 IL2CPP Android |

---

## High-Level Architecture

```
┌─────────────────────────────────────────────────────────────┐
│                     Bootstrap Scene                            │
│  GameBootstrapper → ServiceRegistry → SceneFlowManager        │
└──────────────────────────┬──────────────────────────────────┘
                           │
         ┌─────────────────┼─────────────────┐
         ▼                 ▼                 ▼
   MainMenu / Garage   OpenWorld        Race01 / Race02
         │                 │                 │
         └──────── Managers / Gameplay / Feature Modules ────┘
                           │
              Core (Interfaces, DI, Pooling, Events)
```

**Boot sequence (planned):**

1. `Bootstrap` loads persistent `ProjectContext` and registers services.
2. `GameBootstrapper` resolves `ISceneFlowService` and loads `MainMenu`.
3. Gameplay scenes activate feature systems through `GameStateMachine` transitions.

---

## Folder Reference

### `Assets/Art/`

Raw authored content. **Never reference scripts from here.**

| Subfolder | Purpose |
|-----------|---------|
| `Cars/` | Vehicle meshes, LODs, interior/exterior parts |
| `Characters/` | Driver avatars, animations |
| `Environment/` | Terrain tiles, props, vegetation |
| `Roads/` | Splines, road meshes, markings, barriers |
| `Buildings/` | City blocks, garages, landmarks |
| `UI/` | Sprites, icons, UI atlases |
| `Audio/` | Source `.wav` / `.ogg` files |
| `Materials/` | Shared materials (vehicle paint, road wetness) |
| `Textures/` | Albedo, normal, ORM maps |
| `VFX/` | Particle textures, mesh strips (exhaust, tire smoke) |

### `Assets/Prefabs/`

Instantiable GameObjects built from Art assets.

| Subfolder | Purpose |
|-----------|---------|
| `Cars/` | Complete vehicle prefabs with wheel colliders |
| `Traffic/` | AI traffic vehicle prefabs (pooled) |
| `UI/` | Screens, HUD widgets, popups |
| `Environment/` | Reusable world chunks, street lights, signs |

### `Assets/Scripts/`

All C# code. Each top-level folder maps to an **assembly definition** (`.asmdef`).

| Folder | Responsibility |
|--------|----------------|
| `Core/` | Interfaces, DI, pooling primitives, bootstrap, SO base types |
| `Managers/` | Cross-cutting orchestration (state, scenes, pools) |
| `Gameplay/` | Mode orchestration glue between features |
| `Player/` | Player vehicle control & camera targets |
| `Cars/` | Vehicle physics, tuning, damage, customization data |
| `AI/` | Opponent racers, path following |
| `Traffic/` | Open-world ambient traffic simulation |
| `Racing/` | Race rules, checkpoints, timing |
| `UI/` | Views, presenters, HUD (TextMeshPro) |
| `Save/` | Persistence layer |
| `Audio/` | Mixer routing, pooled SFX |
| `Camera/` | Cinemachine rigs (chase, hood, replay) |
| `Input/` | Input System action maps & rebinding |
| `Utilities/` | Constants (`GameLayers`, `SceneNames`), extensions |
| `Editor/` | One-click setup menus, validators |

### `Assets/Scenes/`

| Scene | Purpose |
|-------|---------|
| `Bootstrap` | **Index 0** — service registration, loads MainMenu |
| `MainMenu` | Title, play, settings |
| `Garage` | Vehicle selection & customization |
| `OpenWorld` | Free-roam city |
| `Race01` / `Race02` | Structured race events |
| `Test` | Isolated feature sandbox |

### `Assets/Resources/`

**Use sparingly.** Only for assets that must load synchronously by string path at startup (e.g. fallback configs). Prefer Addressables for everything else.

### `Assets/ScriptableObjects/`

Designer-tunable data assets (not code).

| Subfolder | Examples |
|-----------|----------|
| `GameConfig/` | `DefaultGameConfig` — FPS target, streaming cell size |
| `Cars/` | Torque curves, gear ratios, aero |
| `Racing/` | Race definitions, reward tables |
| `Traffic/` | Spawn densities, lane rules |
| `Audio/` | Bus volumes, clip libraries |

### `Assets/Addressables/`

Runtime-loaded content grouped for builds & patches. Mirror of major content categories:

- `Cars/`, `Environment/`, `UI/`, `Audio/`, `Scenes/`

Run **CarXStreet → Setup → Initialize Addressables Groups** in the Editor after first open.

### `Assets/StreamingAssets/`

Files copied verbatim to the player (JSON configs, licensing, mod manifests). Read via `Application.streamingAssetsPath`.

### `Assets/Settings/`

Engine configuration assets (not gameplay data).

| Subfolder | Contents |
|-----------|----------|
| `Input/` | `GameInput.inputactions` — steering, throttle, UI |
| `Rendering/` | URP assets (`Mobile_RPAsset`, renderers, volumes) |
| `Physics/` | Physic materials (asphalt, gravel, kerb) |

---

## Script Modules & Assembly Definitions

Dependencies flow **inward** toward `CarXStreet.Core`:

```
Core
 ├── Utilities
 ├── Managers (+ Addressables)
 ├── Input (+ Input System)
 ├── Save, Audio, Camera (+ Cinemachine)
 ├── Cars
 │    ├── Traffic
 │    ├── AI (+ NavMesh)
 │    └── Racing (+ Managers)
 ├── Player (+ Input, Cars, Managers)
 ├── Gameplay (+ Managers)
 └── UI (+ Managers, TMP)

Editor (Editor-only, setup tools)
```

This enforces compile-time boundaries — a traffic script cannot accidentally reference UI.

---

## Namespaces

Pattern: `CarXStreet.<Module>[.<SubFeature>]`

| Folder | Namespace |
|--------|-----------|
| `Scripts/Core` | `CarXStreet.Core` |
| `Scripts/Core/Pooling` | `CarXStreet.Core.Pooling` |
| `Scripts/Managers` | `CarXStreet.Managers` |
| `Scripts/Cars` | `CarXStreet.Cars` |
| … | See `ProjectNamespaces.cs` |

**Rules:**

- One public type per file (except nested types).
- File name matches class name.
- Subfolders add sub-namespaces only when they contain types.

---

## Scenes & Boot Flow

Build order (Editor Build Settings):

1. Bootstrap → 2. MainMenu → 3. Garage → 4. OpenWorld → 5. Race01 → 6. Race02 → 7. Test

Attach to **Bootstrap** scene (manual step after opening project):

- `GameBootstrapper`
- `ProjectContext` (with Pool/Audio child transforms)
- `SceneFlowManager`
- `GameStateMachine`
- `PoolManager`

---

## Packages & Engine Setup

| Package | Version | Role |
|---------|---------|------|
| URP | 17.3 | Mobile deferred/forward rendering |
| Input System | 1.19 | Touch + gamepad driving |
| Cinemachine | 3.1 | Chase/dynamic cameras |
| Addressables | 2.7 | Streaming open world |
| TextMeshPro | 3.2 | UI text |
| AI Navigation | 2.0 | Traffic / AI paths |

**Project Settings configured:**

- **Input:** Active Input Handling = Input System Package (`activeInputHandler: 1`)
- **Android:** IL2CPP, ARM64, min SDK 25, target SDK 34, landscape auto-rotation
- **URP:** Mobile RP asset at 0.8 render scale, 1 shadow cascade, SRP Batcher on
- **Quality:** `Mobile` (default Android), `MobileHigh`, `PC`
- **Layers & Tags:** Racing-specific set (see below)
- **Physics:** 8 solver iterations, 100 max angular velocity, 500m broadphase

### Layers

| Layer | Usage |
|-------|-------|
| `Player` | On-foot character |
| `PlayerVehicle` | Player car colliders |
| `AIVehicle` | Race opponents |
| `Traffic` | Ambient vehicles (pool-friendly) |
| `Environment` / `Road` / `Building` / `Ground` | Static world |
| `Obstacle` | Barriers, destructibles |
| `Pickup` | Collectibles |
| `Trigger` | Checkpoints, zones (query only) |
| `Minimap` | Orthographic minimap render |
| `VFX` | Non-physics particles |

Run **CarXStreet → Setup → Apply Physics Layer Matrix** to disable Traffic↔Traffic and UI collisions.

### Tags

`Player`, `PlayerVehicle`, `AIVehicle`, `TrafficVehicle`, `Checkpoint`, `FinishLine`, `SpawnPoint`, `GarageSlot`, `RaceGate`, `Interactable`, `MainCamera`

---

## Performance Strategy (60 FPS Mobile)

1. **URP Mobile asset** — reduced shadows, render scale 0.8, no soft shadows.
2. **Quality tiers** — runtime can bump to `MobileHigh` on capable devices via `GameConfig`.
3. **Object pooling** — `ObjectPool<T>`, `PoolManager`, `PoolConfig` SOs for traffic/VFX.
4. **Addressables** — stream city chunks; keep initial install small.
5. **Layer matrix** — fewer traffic collision pairs.
6. **IL2CPP + ARM64** — production Android builds.
7. **`Application.targetFrameRate`** — driven by `GameConfig.TargetFrameRate` (60 default).

---

## Addressables

**Address convention:** `<Group>/<AssetId>`

Examples (see `AddressableKeys.cs`):

- `Scenes/OpenWorld`
- `Cars/sport_01`
- `Environment/chunk_12_08`

Content lives under `Assets/Addressables/`. Source art stays in `Assets/Art/` until marked addressable.

---

## Object Pooling

Infrastructure in `CarXStreet.Core.Pooling`:

- `IObjectPool<T>` — get/return contract
- `ObjectPool<T>` — stack-based pool with `IPoolable` hooks
- `PoolConfig` — designer prewarm/size ScriptableObject
- `PoolManager` — named pool registry on `ProjectContext`

**Use pools for:** traffic cars, tire decals, exhaust particles, UI list items, projectile-like VFX.

---

## Scriptable Objects

Data-driven design for tuning without recompiles:

- **Events:** `VoidGameEvent` (Observer pattern channels)
- **Config:** `GameConfig`, future `CarDefinition`, `RaceDefinition`
- **Pooling:** `PoolConfig`

Create via **Assets → Create → CarXStreet → …**

---

## Dependency Injection

Optional lightweight DI included — no third-party package required.

| Type | Role |
|------|------|
| `IServiceRegistry` | Register/resolve contract |
| `ServiceRegistry` | Default implementation |
| `ServiceLocator` | Static facade (populated at boot) |

**Swap later** for VContainer/Zenject by implementing `IServiceRegistry` and assigning in `GameBootstrapper`.

Services implement `IGameService` + `IInitializable` where startup order matters.

---

## Editor Menu Tools

| Menu | Action |
|------|--------|
| `CarXStreet/Setup/Initialize Addressables Groups` | Creates Cars, Environment, UI, Audio, Scenes groups |
| `CarXStreet/Setup/Apply Android Build Settings` | Bundle ID, IL2CPP, ARM64, landscape |
| `CarXStreet/Setup/Configure Editor Build Scenes` | Registers all 7 scenes |
| `CarXStreet/Setup/Apply Physics Layer Matrix` | Mobile collision optimizations |
| `CarXStreet/Validate Project Architecture` | Checks folders & scenes exist |

---

## Naming Conventions

### Folders

- **PascalCase** for all Unity folders (`OpenWorld`, not `open_world`)
- Plural for collections (`Cars`, `Prefabs`, `Scenes`)
- Singular for config roots (`Settings`, `Art`)

### Assets

| Type | Pattern | Example |
|------|---------|---------|
| Prefab | `PF_<Category>_<Name>` | `PF_Car_Sport01` |
| Material | `M_<Surface>_<Variant>` | `M_Road_Asphalt_Wet` |
| Texture | `T_<Name>_<Map>` | `T_Car01_Albedo` |
| ScriptableObject | `SO_<Type>_<Name>` | `SO_CarDefinition_Sport01` |
| Audio | `SFX_<Event>` / `MUS_<Track>` | `SFX_Engine_HighRPM` |
| Scene | PascalCase | `OpenWorld`, `Race01` |

### Code

- Interfaces: `I` prefix (`IPoolable`)
- Services: `<Name>Service` or `<Name>Manager`
- ScriptableObjects: noun (`GameConfig`, `PoolConfig`)
- Private fields: `_camelCase` with `[SerializeField]` where needed

---

## Next Steps

1. Open project in Unity 6000.3 LTS — allow package import & script compile.
2. Run all **CarXStreet → Setup** menu items.
3. Wire `Bootstrap` scene with manager components.
4. Link `DefaultGameConfig` script reference after Unity regenerates meta for `GameConfig.cs`.
5. Implement driving in `CarXStreet.Cars` + `CarXStreet.Player` assemblies.
6. Mark open-world chunks addressable under `Assets/Addressables/Environment/`.

---

*Generated for CarXStreetClone — architecture only, no gameplay implementation.*
