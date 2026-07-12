using CarXStreet.Core.Interfaces;
using CarXStreet.World.Travel;
using UnityEngine;

namespace CarXStreet.UI.Map
{
    /// <summary>
    /// GPS route planner with destination marker support.
    /// </summary>
    public sealed class GpsNavigationService : MonoBehaviour, IPlayerTransformReceiver
    {
        [SerializeField] Transform _playerTransform;
        [SerializeField] DestinationMarkerController _destinationMarker;
        [SerializeField] LineRenderer _routeLine;
        [SerializeField] FastTravelService _fastTravelService;

        Vector3 _destination;
        bool _hasDestination;

        public bool HasDestination => _hasDestination;
        public Vector3 Destination => _destination;

        public void SetPlayerTransform(Transform player) => _playerTransform = player;

        public void SetDestination(Vector3 worldPosition)
        {
            _destination = worldPosition;
            _hasDestination = true;
            _destinationMarker?.Show(worldPosition);
            UpdateRouteLine();
        }

        public void ClearDestination()
        {
            _hasDestination = false;
            _destinationMarker?.Hide();
            if (_routeLine != null)
            {
                _routeLine.positionCount = 0;
            }
        }

        public bool TryFastTravel(string pointId) => _fastTravelService != null && _fastTravelService.TryTravel(pointId);

        void Update()
        {
            if (_hasDestination)
            {
                UpdateRouteLine();
            }
        }

        void UpdateRouteLine()
        {
            if (_routeLine == null || _playerTransform == null || !_hasDestination)
            {
                return;
            }

            _routeLine.positionCount = 2;
            _routeLine.SetPosition(0, _playerTransform.position + Vector3.up * 2f);
            _routeLine.SetPosition(1, _destination + Vector3.up * 2f);
        }
    }
}
