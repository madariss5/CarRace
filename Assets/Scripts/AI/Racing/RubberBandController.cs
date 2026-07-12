using UnityEngine;

namespace CarXStreet.AI.Racing
{
    /// <summary>
    /// Rubber-band speed adjustment to keep AI competitive without obvious cheating.
    /// </summary>
    public sealed class RubberBandController
    {
        public float EvaluateMultiplier(Vector3 aiPosition, Vector3 playerPosition, float strength)
        {
            var flat = aiPosition - playerPosition;
            flat.y = 0f;
            var distance = flat.magnitude;

            // AI behind player gets a boost; AI far ahead gets slight reduction.
            if (Vector3.Dot(flat.normalized, playerPosition - aiPosition) > 0f)
            {
                return 1f + strength * Mathf.Clamp01(distance / 80f);
            }

            return 1f - strength * 0.25f * Mathf.Clamp01(distance / 120f);
        }
    }
}
