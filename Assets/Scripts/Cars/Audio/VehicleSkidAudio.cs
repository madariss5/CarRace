using CarXStreet.Cars.Interfaces;
using CarXStreet.Cars.Physics;
using UnityEngine;

namespace CarXStreet.Cars.Audio
{
    /// <summary>
    /// Plays looping skid audio when wheel slip exceeds profile threshold.
    /// </summary>
    [DisallowMultipleComponent]
    public sealed class VehicleSkidAudio : MonoBehaviour
    {
        [SerializeField] ScriptableObjects.VehicleAudioProfile _profile;
        [SerializeField] WheelColliderVehicleMotor _motor;
        [SerializeField] AudioSource _audioSource;

        void Awake()
        {
            if (_audioSource == null)
            {
                _audioSource = gameObject.AddComponent<AudioSource>();
                _audioSource.loop = true;
                _audioSource.playOnAwake = false;
                _audioSource.spatialBlend = 1f;
            }
        }

        void Update()
        {
            if (_profile == null || _motor == null || _profile.SkidClip == null)
            {
                return;
            }

            var skidding = _motor.Telemetry.IsSkidding;
            if (skidding && !_audioSource.isPlaying)
            {
                _audioSource.clip = _profile.SkidClip;
                _audioSource.volume = _profile.SkidVolume;
                _audioSource.Play();
            }
            else if (!skidding && _audioSource.isPlaying)
            {
                _audioSource.Stop();
            }
        }
    }
}
