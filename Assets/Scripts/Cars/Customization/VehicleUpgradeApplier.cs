using CarXStreet.Cars.Customization;
using CarXStreet.Cars.ScriptableObjects;
using UnityEngine;

namespace CarXStreet.Cars.Customization
{
    /// <summary>
    /// Builds an effective <see cref="CarDefinition"/> by applying upgrade multipliers without mutating source assets.
    /// </summary>
    public static class VehicleUpgradeApplier
    {
        /// <summary>
        /// Create a runtime clone with upgrade stats applied. Caller owns the returned instance.
        /// </summary>
        public static CarDefinition BuildEffectiveDefinition(
            CarCatalogEntry catalogEntry,
            in VehicleCustomizationState customization)
        {
            if (catalogEntry?.BaseDefinition == null)
            {
                return null;
            }

            var runtime = Object.Instantiate(catalogEntry.BaseDefinition);
            runtime.name = $"{catalogEntry.BaseDefinition.name}_Runtime";

            var engineMul = catalogEntry.EngineUpgrades.GetMultiplier(customization.EngineUpgradeLevel);
            var nitroMul = catalogEntry.NitroUpgrades.GetMultiplier(customization.NitroUpgradeLevel);
            var brakeMul = catalogEntry.BrakeUpgrades.GetMultiplier(customization.BrakeUpgradeLevel);

            ApplyMultipliers(runtime, engineMul, nitroMul, brakeMul);
            return runtime;
        }

        static void ApplyMultipliers(CarDefinition definition, float engineMul, float nitroMul, float brakeMul)
        {
            var type = typeof(CarDefinition);
            SetScaled(type, definition, "_maxMotorTorque", definition.MaxMotorTorque * engineMul);
            SetScaled(type, definition, "_maxRpm", definition.MaxRpm * Mathf.Lerp(1f, engineMul, 0.35f));
            SetScaled(type, definition, "_nitroTorqueMultiplier", definition.NitroTorqueMultiplier * nitroMul);
            SetScaled(type, definition, "_brakeTorque", definition.BrakeTorque * brakeMul);
            SetScaled(type, definition, "_handbrakeTorque", definition.HandbrakeTorque * brakeMul);
        }

        static void SetScaled(System.Type type, CarDefinition target, string fieldName, float value)
        {
            var field = type.GetField(fieldName,
                System.Reflection.BindingFlags.NonPublic | System.Reflection.BindingFlags.Instance);
            field?.SetValue(target, value);
        }
    }
}
