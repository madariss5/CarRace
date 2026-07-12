using CarXStreet.Core.DI;
using CarXStreet.Core.Interfaces;
using CarXStreet.Traffic.ScriptableObjects;
using CarXStreet.World.Data;
using CarXStreet.World.ScriptableObjects;
using UnityEngine;

namespace CarXStreet.Traffic.Spawning
{
    /// <summary>
    /// Dynamic traffic density — scales by district, base settings, and player speed.
    /// </summary>
    public sealed class TrafficDensityManager : MonoBehaviour, IGameService, IInitializable
    {
        [SerializeField] TrafficSettings _settings;
        [SerializeField] DistrictDefinition[] _districtModifiers;
        [SerializeField] Transform _playerTransform;
        [SerializeField] Rigidbody _playerRigidbody;

        float _districtMultiplier = 1f;
        WorldDistrictType _currentDistrict = WorldDistrictType.CityDowntown;

        public float CurrentDensityMultiplier => _settings != null
            ? _settings.BaseDensity * _districtMultiplier * SpeedMultiplier()
            : 0f;

        public WorldDistrictType CurrentDistrict => _currentDistrict;

        public void Initialize() => ServiceLocator.Registry.Register<TrafficDensityManager>(this);

        void Awake() => Initialize();

        public void SetPlayerTransform(Transform player)
        {
            _playerTransform = player;
            _playerRigidbody = player != null ? player.GetComponentInParent<Rigidbody>() : null;
        }

        public void SetDistrict(WorldDistrictType districtType)
        {
            _currentDistrict = districtType;
            _districtMultiplier = 1f;
            if (_districtModifiers == null)
            {
                return;
            }

            foreach (var district in _districtModifiers)
            {
                if (district != null && district.DistrictType == districtType)
                {
                    _districtMultiplier = district.TrafficDensityMultiplier;
                    return;
                }
            }
        }

        public int GetTargetVehicleCount()
        {
            if (_settings == null)
            {
                return 0;
            }

            return Mathf.Clamp(
                Mathf.RoundToInt(_settings.MaxActiveVehicles * CurrentDensityMultiplier),
                0,
                _settings.MaxActiveVehicles);
        }

        float SpeedMultiplier()
        {
            if (_settings == null || _playerRigidbody == null)
            {
                return 1f;
            }

            var speedKmh = _playerRigidbody.linearVelocity.magnitude * 3.6f;
            if (speedKmh < 60f)
            {
                return 1f;
            }

            var t = Mathf.InverseLerp(60f, 140f, speedKmh);
            return 1f + _settings.HighSpeedDensityBoost * t;
        }
    }
}
