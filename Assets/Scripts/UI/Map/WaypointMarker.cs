using UnityEngine;

namespace CarXStreet.UI.Map
{
    /// <summary>
    /// User-placed waypoint for navigation and fast travel UI.
    /// </summary>
    public sealed class WaypointMarker : MonoBehaviour
    {
        [SerializeField] string _waypointId;
        [SerializeField] string _displayName;
        [SerializeField] GpsNavigationService _navigationService;

        public string WaypointId => _waypointId;
        public string DisplayName => _displayName;

        public void Activate()
        {
            _navigationService?.SetDestination(transform.position);
        }
    }
}
