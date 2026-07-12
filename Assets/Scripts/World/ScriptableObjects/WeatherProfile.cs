using UnityEngine;

namespace CarXStreet.World.ScriptableObjects
{
    public enum WeatherType
    {
        Clear,
        Cloudy,
        Rain,
        Fog,
        Storm
    }

    /// <summary>
    /// Weather state profile for dynamic world ambience.
    /// </summary>
    [CreateAssetMenu(fileName = "WeatherProfile", menuName = "CarXStreet/World/Weather Profile")]
    public sealed class WeatherProfile : ScriptableObject
    {
        [SerializeField] WeatherType _weatherType = WeatherType.Clear;
        [SerializeField, Range(0f, 1f)] float _fogDensity = 0.01f;
        [SerializeField, Range(0f, 1f)] float _rainIntensity;
        [SerializeField, Range(0f, 1f)] float _wetness;
        [SerializeField, Range(0f, 1f)] float _reflectionProbeIntensity = 1f;
        [SerializeField] Color _fogColor = new(0.7f, 0.75f, 0.8f);

        public WeatherType WeatherType => _weatherType;
        public float FogDensity => _fogDensity;
        public float RainIntensity => _rainIntensity;
        public float Wetness => _wetness;
        public float ReflectionProbeIntensity => _reflectionProbeIntensity;
        public Color FogColor => _fogColor;
    }
}
