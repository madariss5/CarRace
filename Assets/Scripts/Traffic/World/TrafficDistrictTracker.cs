using CarXStreet.Traffic.Spawning;
using CarXStreet.World.Data;
using CarXStreet.World.Streaming;
using UnityEngine;

namespace CarXStreet.Traffic.World
{
    /// <summary>
    /// Updates traffic density when the player moves between world districts.
    /// </summary>
    public sealed class TrafficDistrictTracker : MonoBehaviour
    {
        [SerializeField] WorldStreamingService _streamingService;
        [SerializeField] TrafficDensityManager _densityManager;
        [SerializeField] Transform _playerTransform;
        [SerializeField] float _updateInterval = 1f;

        WorldDistrictType _lastDistrict = (WorldDistrictType)(-1);
        float _timer;

        void Update()
        {
            if (_streamingService == null || _densityManager == null || _playerTransform == null)
            {
                return;
            }

            _timer -= Time.deltaTime;
            if (_timer > 0f)
            {
                return;
            }

            _timer = _updateInterval;
            var district = _streamingService.GetDistrictAtPosition(_playerTransform.position);
            if (district == _lastDistrict)
            {
                return;
            }

            _lastDistrict = district;
            _densityManager.SetDistrict(district);
        }

        public void SetPlayerTransform(Transform player) => _playerTransform = player;
    }
}
