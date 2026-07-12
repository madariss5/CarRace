using System;

namespace CarXStreet.Core.Data
{
    /// <summary>
    /// Serializable per-car garage customization persisted to disk.
    /// </summary>
    [Serializable]
    public sealed class CarCustomizationSaveData
    {
        public string CarId = string.Empty;
        public int PaintColorIndex;
        public int RimIndex;
        public float SuspensionHeight;
        public int EngineUpgradeLevel;
        public int NitroUpgradeLevel;
        public int BrakeUpgradeLevel;
    }
}
