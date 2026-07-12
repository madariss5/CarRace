# Garage System

Complete car selection, purchase, preview, customization, and save persistence for CarXStreetClone.

## Quick Setup

1. Run **CarXStreet → Setup → Create Player Vehicle System** (if not done)
2. Run **CarXStreet → Setup → Create Garage System**
3. Open `Assets/Scenes/Garage.unity`
4. Press Play

## Features

| Feature | Implementation |
|---------|----------------|
| Car selection | `GarageController` + prev/next UI |
| Locked / unlocked | `CarCatalogEntry.UnlockedByDefault` + `ISaveService.OwnsCar` |
| Purchase cars | `GarageController.TryPurchaseSelectedCar` |
| Car preview | `GaragePreviewController` spawns prefab at slot |
| Rotate car | Drag on screen (`GarageRotateInput`) |
| Paint colors | `CarCatalogEntry.PaintColors` → `VehicleVisualCustomizer` |
| Rim selection | `RimOption[]` on catalog entry |
| Suspension height | Slider → wheel offset + suspension distance |
| Engine / nitro / brake upgrades | `UpgradeTrack` per car, currency cost |
| Save all data | `SaveService` → `player_profile.json` |

## Architecture

```
GarageUIView (UI)
      ↓
GarageController (Gameplay)
      ↓
GaragePreviewController → GarageVehicleConfigurator
      ↓                        ↓
ISaveService              VehicleVisualCustomizer
      ↓                        ↓
player_profile.json       WheelColliderVehicleMotor (upgraded stats)
```

## Save Data

File: `Application.persistentDataPath/player_profile.json`

- `Currency`
- `SelectedCarId`
- `OwnedCarIds[]`
- `CarCustomizations[]` — paint, rims, suspension, upgrade levels per car

## Catalog Assets

| Asset | Path |
|-------|------|
| Car catalog | `Assets/ScriptableObjects/Garage/SO_CarCatalog.asset` |
| Catalog service | `Assets/ScriptableObjects/Garage/SO_CarCatalogService.asset` |
| Car entries | `Assets/ScriptableObjects/Cars/SO_CarCatalog_*.asset` |

Default cars after setup:

- **sport_01** — free / owned by default
- **muscle_01** — $45,000
- **tuner_01** — $62,000

## Open World Integration

`PlayerVehicleSpawner` with `GarageLoadoutApplier` spawns the selected catalog car and applies saved customization when entering the open world.

## Adding Cars

1. Create `CarDefinition` + vehicle prefab with `GarageVehicleConfigurator` + `VehicleVisualCustomizer`
2. Create `CarCatalogEntry` via **Assets → Create → CarXStreet → Garage → Car Catalog Entry**
3. Add entry to `SO_CarCatalog.asset`

## UI Prefab

`Assets/Prefabs/UI/PF_GarageScreen.prefab` — wire or extend in Inspector.
