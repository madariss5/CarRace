using System;
using UnityEngine;

namespace CarXStreet.Cars.ScriptableObjects
{
    /// <summary>
    /// Upgrade tier data for engine, nitro, or brake systems.
    /// </summary>
    [Serializable]
    public struct UpgradeTrack
    {
        [SerializeField] string _displayName;
        [SerializeField, Min(0)] int _maxLevel;
        [SerializeField] int[] _costPerLevel;
        [SerializeField] float[] _multipliersPerLevel;

        public string DisplayName => string.IsNullOrEmpty(_displayName) ? "Upgrade" : _displayName;
        public int MaxLevel => _maxLevel <= 0 ? 5 : _maxLevel;
        public int[] CostPerLevel => _costPerLevel;
        public float[] MultipliersPerLevel => _multipliersPerLevel;

        public static UpgradeTrack CreateDefault(string name)
        {
            return new UpgradeTrack
            {
                _displayName = name,
                _maxLevel = 5,
                _costPerLevel = new[] { 5000, 8000, 12000, 18000, 25000 },
                _multipliersPerLevel = new[] { 1.05f, 1.1f, 1.16f, 1.22f, 1.3f }
            };
        }

        public int GetUpgradeCost(int targetLevel)
        {
            if (_costPerLevel == null || _costPerLevel.Length == 0)
            {
                return 0;
            }

            var index = Mathf.Clamp(targetLevel - 1, 0, _costPerLevel.Length - 1);
            return _costPerLevel[index];
        }

        public float GetMultiplier(int level)
        {
            if (level <= 0 || _multipliersPerLevel == null || _multipliersPerLevel.Length == 0)
            {
                return 1f;
            }

            var index = Mathf.Clamp(level - 1, 0, _multipliersPerLevel.Length - 1);
            return _multipliersPerLevel[index];
        }
    }
}
