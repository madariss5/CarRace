using CarXStreet.Racing.Data;
using UnityEngine;

namespace CarXStreet.Racing.ScriptableObjects
{
    /// <summary>
    /// Tuning profile for AI opponents and rubber-band behavior per difficulty tier.
    /// </summary>
    [CreateAssetMenu(fileName = "RaceDifficultyProfile", menuName = "CarXStreet/Racing/Difficulty Profile")]
    public sealed class RaceDifficultyProfile : ScriptableObject
    {
        [System.Serializable]
        public sealed class TierSettings
        {
            public RaceDifficulty Difficulty = RaceDifficulty.Normal;
            [Range(0.5f, 1.5f)] public float AiSpeedMultiplier = 1f;
            [Range(0f, 1f)] public float Aggression = 0.5f;
            [Range(0f, 1f)] public float RubberBandStrength = 0.35f;
            [Range(0f, 1f)] public float OvertakeProbability = 0.4f;
        }

        [SerializeField] TierSettings[] _tiers;

        public TierSettings GetTier(RaceDifficulty difficulty)
        {
            if (_tiers == null || _tiers.Length == 0)
            {
                return new TierSettings { Difficulty = difficulty };
            }

            foreach (var tier in _tiers)
            {
                if (tier.Difficulty == difficulty)
                {
                    return tier;
                }
            }

            return _tiers[0];
        }
    }
}
