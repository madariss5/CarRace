using CarXStreet.Core.DI;
using CarXStreet.Core.Events;
using CarXStreet.Core.Interfaces;
using CarXStreet.World.ScriptableObjects;
using UnityEngine;

namespace CarXStreet.World.Environment
{
    /// <summary>
    /// Applies dynamic weather: fog, rain intensity, wetness, reflection probes.
    /// </summary>
    public sealed class WeatherController : MonoBehaviour, IGameService, IInitializable
    {
        [SerializeField] WeatherProfile[] _profiles;
        [SerializeField] WeatherProfile _currentProfile;
        [SerializeField] ParticleSystem _rainParticles;
        [SerializeField] ReflectionProbe[] _reflectionProbes;
        [SerializeField] WeatherChangedEvent _weatherChangedEvent;
        [SerializeField] float _transitionSpeed = 1.5f;

        WeatherProfile _targetProfile;
        float _blend;

        public WeatherProfile CurrentProfile => _currentProfile;

        public void Initialize()
        {
            ServiceLocator.Registry.Register<WeatherController>(this);
            _targetProfile = _currentProfile;
            ApplyImmediate(_currentProfile);
        }

        void Awake() => Initialize();

        void Update()
        {
            if (_targetProfile == null)
            {
                return;
            }

            _blend = Mathf.MoveTowards(_blend, 1f, Time.deltaTime * _transitionSpeed);
            ApplyBlended(_currentProfile, _targetProfile, _blend);
        }

        public void SetWeather(WeatherType type)
        {
            if (_profiles == null)
            {
                return;
            }

            foreach (var profile in _profiles)
            {
                if (profile != null && profile.WeatherType == type)
                {
                    TransitionTo(profile);
                    return;
                }
            }
        }

        public void TransitionTo(WeatherProfile profile)
        {
            if (profile == null)
            {
                return;
            }

            _currentProfile = _targetProfile != null && _blend < 1f ? _targetProfile : profile;
            _targetProfile = profile;
            _blend = 0f;
            _weatherChangedEvent?.Raise();
        }

        void ApplyImmediate(WeatherProfile profile)
        {
            if (profile == null)
            {
                return;
            }

            RenderSettings.fog = profile.WeatherType is WeatherType.Fog or WeatherType.Rain or WeatherType.Storm;
            RenderSettings.fogDensity = profile.FogDensity;
            RenderSettings.fogColor = profile.FogColor;

            if (_rainParticles != null)
            {
                var emission = _rainParticles.emission;
                emission.rateOverTimeMultiplier = profile.RainIntensity * 800f;
                if (profile.RainIntensity > 0.05f && !_rainParticles.isPlaying)
                {
                    _rainParticles.Play();
                }
                else if (profile.RainIntensity <= 0.05f && _rainParticles.isPlaying)
                {
                    _rainParticles.Stop();
                }
            }

            UpdateReflectionProbes(profile.ReflectionProbeIntensity);
        }

        void ApplyBlended(WeatherProfile from, WeatherProfile to, float t)
        {
            if (to == null)
            {
                return;
            }

            var fog = Mathf.Lerp(from != null ? from.FogDensity : 0f, to.FogDensity, t);
            RenderSettings.fog = fog > 0.001f;
            RenderSettings.fogDensity = fog;
            RenderSettings.fogColor = Color.Lerp(from != null ? from.FogColor : Color.gray, to.FogColor, t);

            if (_rainParticles != null)
            {
                var rain = Mathf.Lerp(from != null ? from.RainIntensity : 0f, to.RainIntensity, t);
                var emission = _rainParticles.emission;
                emission.rateOverTimeMultiplier = rain * 800f;
            }

            var probe = Mathf.Lerp(from != null ? from.ReflectionProbeIntensity : 1f, to.ReflectionProbeIntensity, t);
            UpdateReflectionProbes(probe);
        }

        void UpdateReflectionProbes(float intensity)
        {
            if (_reflectionProbes == null)
            {
                return;
            }

            foreach (var probe in _reflectionProbes)
            {
                if (probe != null)
                {
                    probe.intensity = intensity;
                }
            }
        }
    }
}
