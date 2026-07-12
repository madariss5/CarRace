using UnityEngine;

namespace CarXStreet.World.ScriptableObjects
{
    /// <summary>
    /// Day/night cycle timing and sun/moon configuration.
    /// </summary>
    [CreateAssetMenu(fileName = "DayNightCycleProfile", menuName = "CarXStreet/World/Day Night Profile")]
    public sealed class DayNightCycleProfile : ScriptableObject
    {
        [SerializeField, Min(60f)] float _fullCycleDurationSeconds = 1200f;
        [SerializeField, Range(0f, 1f)] float _startTimeNormalized = 0.35f;
        [SerializeField] Gradient _sunColorOverDay;
        [SerializeField] AnimationCurve _sunIntensityOverDay = AnimationCurve.Linear(0f, 0f, 1f, 1f);
        [SerializeField] Gradient _ambientColorOverDay;
        [SerializeField] Gradient _fogColorOverDay;

        public float FullCycleDurationSeconds => _fullCycleDurationSeconds;
        public float StartTimeNormalized => _startTimeNormalized;
        public Gradient SunColorOverDay => _sunColorOverDay;
        public AnimationCurve SunIntensityOverDay => _sunIntensityOverDay;
        public Gradient AmbientColorOverDay => _ambientColorOverDay;
        public Gradient FogColorOverDay => _fogColorOverDay;
    }
}
