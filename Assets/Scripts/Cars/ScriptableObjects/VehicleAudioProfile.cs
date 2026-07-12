using UnityEngine;

namespace CarXStreet.Cars.ScriptableObjects
{
    /// <summary>
    /// Audio clip references and pitch ranges for a vehicle. Assign in Inspector — no hardcoded paths.
    /// </summary>
    [CreateAssetMenu(fileName = "VehicleAudioProfile", menuName = "CarXStreet/Cars/Vehicle Audio Profile")]
    public sealed class VehicleAudioProfile : ScriptableObject
    {
        [Header("Engine")]
        [SerializeField] AudioClip _engineIdleClip;
        [SerializeField] AudioClip _engineRevClip;
        [SerializeField, Range(0.5f, 2f)] float _idlePitch = 0.85f;
        [SerializeField, Range(0.5f, 2f)] float _maxPitch = 1.65f;
        [SerializeField, Range(0f, 1f)] float _engineVolume = 0.7f;

        [Header("Skid")]
        [SerializeField] AudioClip _skidClip;
        [SerializeField, Range(0f, 1f)] float _skidVolume = 0.55f;
        [SerializeField, Min(0.1f)] float _skidMinSlip = 0.3f;

        [Header("Collision")]
        [SerializeField] AudioClip[] _collisionClips;
        [SerializeField, Range(0f, 1f)] float _collisionVolume = 0.8f;
        [SerializeField, Min(1f)] float _minCollisionImpulse = 3f;

        public AudioClip EngineIdleClip => _engineIdleClip;
        public AudioClip EngineRevClip => _engineRevClip;
        public float IdlePitch => _idlePitch;
        public float MaxPitch => _maxPitch;
        public float EngineVolume => _engineVolume;
        public AudioClip SkidClip => _skidClip;
        public float SkidVolume => _skidVolume;
        public float SkidMinSlip => _skidMinSlip;
        public AudioClip[] CollisionClips => _collisionClips;
        public float CollisionVolume => _collisionVolume;
        public float MinCollisionImpulse => _minCollisionImpulse;
    }
}
