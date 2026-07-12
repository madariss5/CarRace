# Third-Party Racing Assets

Place imported vehicle packages here (RCC, NWH, Arcade Car Controller, etc.).

## Integration Steps

1. Import the asset into a subfolder (e.g. `Assets/ThirdParty/MyRacingAsset/`).
2. Open `Assets/Prefabs/Cars/PF_PlayerVehicle.prefab`.
3. Add the third-party vehicle controller component.
4. On `ImportedRacingVehicleBridge`, assign the imported controller to **Imported Controller**.
5. If the asset does not implement `IVehicleController`, create a thin adapter:

```csharp
public sealed class MyAssetVehicleAdapter : MonoBehaviour, IVehicleController
{
    [SerializeField] ThirdParty.CarController _asset;
    // Forward ApplyInput / Telemetry to _asset
}
```

6. Add `CarXStreet.Cars` assembly reference to the adapter's asmdef only — do not let third-party code leak into Player/Racing assemblies.

## Native Fallback

When **Imported Controller** is empty, `WheelColliderVehicleMotor` is used automatically.
