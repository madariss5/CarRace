# Overtake (CarRace)

Unity **6000.3 LTS** mobile open-world racing project (URP, Android-first) — **Overtake** branding on domain **overtake.sbs**.

## Documentation

See **[Documentation/PROJECT_ARCHITECTURE.md](Documentation/PROJECT_ARCHITECTURE.md)** for the complete folder map, conventions, assembly layout, and setup guide.

## Quick Start

1. Open in **Unity 6000.3 LTS** (or newer 6000.x LTS).
2. Wait for packages to resolve (Addressables, Cinemachine, Input System, URP).
3. Run Editor menus under **CarXStreet → Setup**:
   - Apply Overtake Branding
   - Apply Android Build Settings
   - Configure Editor Build Scenes
   - Apply Physics Layer Matrix
   - Create Default ScriptableObjects
4. Open `Assets/Racing_Game/Scene/Garage.unity` for the imported racing game, or run setup menus for custom CarXStreet scenes.
5. Build Android APK for device testing.

## Legal Pages

Host `Web/overtake.sbs/` on your domain:

- https://overtake.sbs/terms
- https://overtake.sbs/privacy

## Status

- **Architecture** — complete
- **Overtake branding** — splash, icons, bundle id `com.overtake.sbs`
- **Player Vehicle System** — implemented (see [Documentation/PLAYER_VEHICLE_SYSTEM.md](Documentation/PLAYER_VEHICLE_SYSTEM.md))
- **Garage System** — implemented (see [Documentation/GARAGE_SYSTEM.md](Documentation/GARAGE_SYSTEM.md))
- **Open World System** — implemented (see [Documentation/OPEN_WORLD_SYSTEM.md](Documentation/OPEN_WORLD_SYSTEM.md))
- **Advanced Traffic AI** — implemented (see [Documentation/TRAFFIC_AI_SYSTEM.md](Documentation/TRAFFIC_AI_SYSTEM.md))
- **Career and Race System** — implemented (see [Documentation/CAREER_RACE_SYSTEM.md](Documentation/CAREER_RACE_SYSTEM.md))

## Setup Menus

- `CarXStreet → Setup → Create Player Vehicle System`
- `CarXStreet → Setup → Create Garage System`
- `CarXStreet → Setup → Create Advanced Traffic System`
- `CarXStreet → Setup → Create Career And Race System`
- `CarXStreet → Setup → Create Open World System`

## Player Vehicle Quick Test

1. `CarXStreet → Setup → Create Player Vehicle System`
2. Open `Assets/Scenes/Test.unity`
3. Press Play — drive with WASD, Space (handbrake), Ctrl (nitro), C (camera)
