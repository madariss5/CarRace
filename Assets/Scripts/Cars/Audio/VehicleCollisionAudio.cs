using UnityEngine;

namespace CarXStreet.Cars.Audio
{
    /// <summary>
    /// One-shot collision impacts scaled by impulse magnitude.
    /// </summary>
    [DisallowMultipleComponent]
    [RequireComponent(typeof(Rigidbody))]
    public sealed class VehicleCollisionAudio : MonoBehaviour
    {
        [SerializeField] ScriptableObjects.VehicleAudioProfile _profile;
        [SerializeField] AudioSource _audioSource;
        [SerializeField] float _cooldown = 0.12f;

        float _lastPlayTime;

        void Awake()
        {
            if (_audioSource == null)
            {
                _audioSource = gameObject.AddComponent<AudioSource>();
                _audioSource.playOnAwake = false;
                _audioSource.spatialBlend = 1f;
            }
        }

        void OnCollisionEnter(Collision collision)
        {
            if (_profile == null || _profile.CollisionClips == null || _profile.CollisionClips.Length == 0)
            {
                return;
            }

            if (Time.time - _lastPlayTime < _cooldown)
            {
                return;
            }

            var impulse = collision.impulse.magnitude;
            if (impulse < _profile.MinCollisionImpulse)
            {
                return;
            }

            var clip = _profile.CollisionClips[Random.Range(0, _profile.CollisionClips.Length)];
            _audioSource.PlayOneShot(clip, Mathf.Clamp01(impulse / 20f) * _profile.CollisionVolume);
            _lastPlayTime = Time.time;
        }
    }
}
