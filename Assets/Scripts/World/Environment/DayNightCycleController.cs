using CarXStreet.Core.DI;
using CarXStreet.Core.Interfaces;
using CarXStreet.World.ScriptableObjects;
using UnityEngine;

namespace CarXStreet.World.Environment
{
    /// <summary>
    /// Rotates sun light and updates ambient/fog colors over a full day cycle.
    /// </summary>
    public sealed class DayNightCycleController : MonoBehaviour, IGameService, IInitializable
    {
        [SerializeField] DayNightCycleProfile _profile;
        [SerializeField] Light _sunLight;
        [SerializeField] bool _autoRun = true;

        float _timeNormalized;

        public float TimeNormalized => _timeNormalized;

        public void Initialize()
        {
            ServiceLocator.Registry.Register<DayNightCycleController>(this);
            _timeNormalized = _profile != null ? _profile.StartTimeNormalized : 0.35f;
            Apply();
        }

        void Awake() => Initialize();

        void Update()
        {
            if (!_autoRun || _profile == null)
            {
                return;
            }

            _timeNormalized += Time.deltaTime / _profile.FullCycleDurationSeconds;
            if (_timeNormalized > 1f)
            {
                _timeNormalized -= 1f;
            }

            Apply();
        }

        public void SetTimeNormalized(float value)
        {
            _timeNormalized = Mathf.Repeat(value, 1f);
            Apply();
        }

        void Apply()
        {
            if (_profile == null)
            {
                return;
            }

            if (_sunLight != null)
            {
                _sunLight.transform.rotation = Quaternion.Euler((_timeNormalized * 360f) - 90f, 30f, 0f);
                if (_profile.SunColorOverDay != null)
                {
                    _sunLight.color = _profile.SunColorOverDay.Evaluate(_timeNormalized);
                }

                if (_profile.SunIntensityOverDay != null)
                {
                    _sunLight.intensity = _profile.SunIntensityOverDay.Evaluate(_timeNormalized);
                }
            }

            if (_profile.AmbientColorOverDay != null)
            {
                RenderSettings.ambientLight = _profile.AmbientColorOverDay.Evaluate(_timeNormalized);
            }

            if (_profile.FogColorOverDay != null)
            {
                RenderSettings.fogColor = _profile.FogColorOverDay.Evaluate(_timeNormalized);
            }
        }
    }
}
