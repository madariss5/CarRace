using CarXStreet.Cars.Physics;
using CarXStreet.Cars.ScriptableObjects;
using CarXStreet.Core.Data;
using UnityEngine;

namespace CarXStreet.Cars.Customization
{
    /// <summary>
    /// High-level garage customization applier combining visuals and effective physics definition.
    /// </summary>
    [DisallowMultipleComponent]
    public sealed class GarageVehicleConfigurator : MonoBehaviour
    {
        [SerializeField] VehicleVisualCustomizer _visualCustomizer;
        [SerializeField] WheelColliderVehicleMotor _motor;

        CarDefinition _runtimeDefinition;

        void Awake()
        {
            _motor ??= GetComponent<WheelColliderVehicleMotor>();
            _visualCustomizer ??= GetComponent<VehicleVisualCustomizer>();
        }

        void OnDestroy()
        {
            if (_runtimeDefinition != null)
            {
                Destroy(_runtimeDefinition);
            }
        }

        public void Apply(CarCatalogEntry catalogEntry, CarCustomizationSaveData saveData)
        {
            if (catalogEntry == null || saveData == null)
            {
                return;
            }

            var state = new VehicleCustomizationState
            {
                PaintColorIndex = saveData.PaintColorIndex,
                RimIndex = saveData.RimIndex,
                SuspensionHeight = saveData.SuspensionHeight,
                EngineUpgradeLevel = saveData.EngineUpgradeLevel,
                NitroUpgradeLevel = saveData.NitroUpgradeLevel,
                BrakeUpgradeLevel = saveData.BrakeUpgradeLevel
            };

            Apply(catalogEntry, in state);
        }

        public void Apply(CarCatalogEntry catalogEntry, in VehicleCustomizationState state)
        {
            if (catalogEntry == null)
            {
                return;
            }

            if (_runtimeDefinition != null)
            {
                Destroy(_runtimeDefinition);
            }

            _runtimeDefinition = VehicleUpgradeApplier.BuildEffectiveDefinition(catalogEntry, in state);
            if (_motor != null && _runtimeDefinition != null)
            {
                _motor.SetCarDefinition(_runtimeDefinition);
            }

            _visualCustomizer?.Apply(catalogEntry, in state);
        }
    }
}
