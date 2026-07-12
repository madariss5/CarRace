using System;
using CarXStreet.Traffic.Data;
using UnityEngine;

namespace CarXStreet.Traffic.ScriptableObjects
{
    /// <summary>
    /// Weighted spawn table for ambient traffic vehicle variety.
    /// </summary>
    [CreateAssetMenu(fileName = "TrafficSpawnTable", menuName = "CarXStreet/Traffic/Spawn Table")]
    public sealed class TrafficSpawnTable : ScriptableObject
    {
        [Serializable]
        public sealed class SpawnEntry
        {
            [SerializeField] TrafficVehicleDefinition _definition;
            [SerializeField, Min(0f)] float _weight = 1f;
            [SerializeField] bool _enabled = true;

            public TrafficVehicleDefinition Definition => _definition;
            public float Weight => _weight;
            public bool Enabled => _enabled;
        }

        [SerializeField] SpawnEntry[] _entries;

        public SpawnEntry[] Entries => _entries;

        public TrafficVehicleDefinition PickRandom()
        {
            if (_entries == null || _entries.Length == 0)
            {
                return null;
            }

            var total = 0f;
            foreach (var entry in _entries)
            {
                if (entry != null && entry.Enabled && entry.Definition != null)
                {
                    total += Mathf.Max(0f, entry.Weight);
                }
            }

            if (total <= 0f)
            {
                return null;
            }

            var roll = UnityEngine.Random.value * total;
            foreach (var entry in _entries)
            {
                if (entry == null || !entry.Enabled || entry.Definition == null)
                {
                    continue;
                }

                roll -= Mathf.Max(0f, entry.Weight);
                if (roll <= 0f)
                {
                    return entry.Definition;
                }
            }

            return _entries[_entries.Length - 1]?.Definition;
        }

        public TrafficVehicleDefinition FindByType(TrafficVehicleType type)
        {
            if (_entries == null)
            {
                return null;
            }

            foreach (var entry in _entries)
            {
                if (entry?.Definition != null && entry.Definition.VehicleType == type)
                {
                    return entry.Definition;
                }
            }

            return null;
        }
    }
}
