using UnityEngine;

namespace CarXStreet.UI.Map
{
    /// <summary>
    /// World-space marker for GPS destination.
    /// </summary>
    public sealed class DestinationMarkerController : MonoBehaviour
    {
        [SerializeField] GameObject _markerRoot;

        public void Show(Vector3 worldPosition)
        {
            if (_markerRoot == null)
            {
                _markerRoot = gameObject;
            }

            _markerRoot.SetActive(true);
            _markerRoot.transform.position = worldPosition + Vector3.up * 3f;
        }

        public void Hide()
        {
            if (_markerRoot != null)
            {
                _markerRoot.SetActive(false);
            }
        }
    }
}
