# Player Vehicle System

Complete driving stack for CarXStreetClone. Integrates with imported racing assets via `ImportedRacingVehicleBridge`.

## Quick Setup

1. Open Unity and run **CarXStreet → Setup → Create Player Vehicle System**
2. Open `Assets/Scenes/Test.unity`
3. Press Play

## Architecture

```
Input (DrivingInputReader / MobileDrivingInputBridge)
        ↓
PlayerVehicleController
        ↓
IVehicleController ← ImportedRacingVehicleBridge → WheelColliderVehicleMotor
        ↓
VehicleHudController / VehicleCameraRig / VehicleEngineAudio
```

## Keyboard Controls

| Key | Action |
|-----|--------|
| W / S | Throttle / Brake |
| A / D | Steer |
| Space | Handbrake (drift) |
| Left Shift | Reverse |
| Left Ctrl | Nitro |
| Q / E | Shift down / up (manual) |
| T | Toggle auto/manual transmission |
| C | Switch camera |

## Gamepad

- Left stick: Steer
- RT / LT: Throttle / Brake
- A (South): Handbrake
- Y (North): Nitro
- X (West): Switch camera

## Imported Asset Integration

1. Import your racing package into `Assets/ThirdParty/`
2. Add its controller component to the vehicle prefab
3. If it implements `IVehicleController`, assign it on `ImportedRacingVehicleBridge`
4. Otherwise extend the bridge or implement `IVehicleController` on a thin adapter script

## Tuning

Edit `Assets/ScriptableObjects/Cars/SO_CarDefinition_Sport01.asset` — torque, gears, drift, nitro, steering.

Assign audio clips on `SO_VehicleAudio_Default.asset`.

## Mobile

`MobileDrivingControls` canvas is created in Test scene. Visible on mobile builds only.
