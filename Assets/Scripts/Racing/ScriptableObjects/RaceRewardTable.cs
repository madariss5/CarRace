using System;
using UnityEngine;

namespace CarXStreet.Racing.ScriptableObjects
{
    /// <summary>
    /// Star-tier bonus rewards for race performance.
    /// </summary>
    [CreateAssetMenu(fileName = "RaceRewardTable", menuName = "CarXStreet/Racing/Reward Table")]
    public sealed class RaceRewardTable : ScriptableObject
    {
        [Serializable]
        public sealed class StarTier
        {
            [Range(1, 3)] public int Stars = 1;
            public int BonusCash;
            public int BonusXp;
            public int BonusReputation;
        }

        [SerializeField] StarTier[] _starTiers;

        public StarTier GetTier(int stars)
        {
            if (_starTiers == null)
            {
                return new StarTier { Stars = stars };
            }

            foreach (var tier in _starTiers)
            {
                if (tier.Stars == stars)
                {
                    return tier;
                }
            }

            return _starTiers.Length > 0 ? _starTiers[0] : new StarTier { Stars = stars };
        }
    }
}
