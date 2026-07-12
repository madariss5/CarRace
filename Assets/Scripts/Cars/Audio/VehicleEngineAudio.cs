using CarXStreet.Cars.Interfaces;
using CarXStreet.Cars.Physics;
using CarXStreet.Cars.ScriptableObjects;
using UnityEngine;

namespace CarXStreet.Cars.Audio
{
    /// <summary>
    /// RPM-driven engine audio with idle/rev clip crossfade. Mobile-friendly single AudioSource.
    /// </summary>
    [DisallowMultipleComponent]
    public sealed class VehicleEngineAudio : MonoBehaviour
    {
        [SerializeField] VehicleAudioProfile _profile;
        [SerializeField] WheelColliderVehicleMotor _motor;
        [SerializeField] AudioSource _audioSource;

        IVehicleController _resolvedVehicle;

        void Awake()
        {
            _resolvedVehicle = _motor != null ? _motor : GetComponent<IVehicleController>();
            if (_audioSource == null)
            {
                _audioSource = gameObject.AddComponent<AudioSource>();
                _audioSource.loop = true;
                _audioSource.playOnAwake = false;
                _audioSource.spatialBlend = 1f;
            }
        }

        void OnEnable()
        {
            if (_profile?.EngineIdleClip != null)
            {
                _audioSource.clip = _profile.EngineIdleClip;
                _audioSource.Play();
            }
        }

        void Update()
        {
            if (_profile == null || _resolvedVehicle == null)
            {
                return;
            }

            var telemetry = _resolvedVehicle.Telemetry;
            var rpmNormalized = Mathf.InverseLerp(
                _profile.EngineIdleClip != null ? 900f : 0f,
                7500f,
                telemetry.EngineRpm);

            _audioSource.pitch = Mathf.Lerp(_profile.IdlePitch, _profile.MaxPitch, rpmNormalized);
            _audioSource.volume = Mathf.Lerp(0.35f, _profile.EngineVolume, telemetry.EngineLoad);

            if (_profile.EngineRevClip != null && telemetry.EngineLoad > 0.45f && _audioSource.clip != _profile.EngineRevClip)
            {
                _audioSource.clip = _profile.EngineRevClip;
                _audioSource.Play();
            }
            else if (_profile.EngineIdleClip != null && telemetry.EngineLoad <= 0.45f && _audioSource.clip != _profile.EngineIdleClip)
            {
                _audioSource.clip = _profile.EngineIdleClip;
                _audioSource.Play();
            }
        }

        public void SetProfile(VehicleAudioProfile profile) => _profile = profile;
        public void SetVehicle(IVehicleController vehicle) => _resolvedVehicle = vehicle;
    }
}
