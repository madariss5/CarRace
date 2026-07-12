using System;
using UnityEngine;

namespace CarXStreet.Cars.Customization
{
    /// <summary>
    /// Runtime customization state applied to preview and owned vehicles.
    /// </summary>
    [Serializable]
    public struct VehicleCustomizationState
    {
        public int PaintColorIndex;
        public int RimIndex;
        public float SuspensionHeight;
        public int EngineUpgradeLevel;
        public int NitroUpgradeLevel;
        public int BrakeUpgradeLevel;

        public static VehicleCustomizationState Default => new()
        {
            PaintColorIndex = 0,
            RimIndex = 0,
            SuspensionHeight = 0f,
            EngineUpgradeLevel = 0,
            NitroUpgradeLevel = 0,
            BrakeUpgradeLevel = 0
        };
    }
}
