using System;
using UnityEngine;

namespace CarXStreet.AI.Racing
{
    /// <summary>
    /// Plain configuration for opponent AI without Racing assembly coupling.
    /// </summary>
    [Serializable]
    public struct RaceAIConfig
    {
        public float SpeedMultiplier;
        public float Aggression;
        public float RubberBandStrength;
        public float OvertakeProbability;
    }
}
