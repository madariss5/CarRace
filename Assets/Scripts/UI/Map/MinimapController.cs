using CarXStreet.Core.Interfaces;
using CarXStreet.Utilities.Constants;
using UnityEngine;

namespace CarXStreet.UI.Map
{
    /// <summary>
    /// Orthographic minimap camera that follows the player on the Minimap layer.
    /// </summary>
    public sealed class MinimapController : MonoBehaviour, IPlayerTransformReceiver
    {
        [SerializeField] Transform _playerTransform;
        [SerializeField] Camera _minimapCamera;
        [SerializeField] float _height = 80f;
        [SerializeField] float _orthographicSize = 90f;

        void Awake()
        {
            if (_minimapCamera == null)
            {
                _minimapCamera = GetComponent<Camera>();
            }

            if (_minimapCamera != null)
            {
                _minimapCamera.orthographic = true;
                _minimapCamera.orthographicSize = _orthographicSize;
                _minimapCamera.cullingMask = LayerMask.GetMask(GameLayers.Minimap, GameLayers.Road, GameLayers.PlayerVehicle);
            }
        }

        void LateUpdate()
        {
            if (_playerTransform == null || _minimapCamera == null)
            {
                return;
            }

            var pos = _playerTransform.position;
            transform.position = new Vector3(pos.x, pos.y + _height, pos.z);
            transform.rotation = Quaternion.Euler(90f, _playerTransform.eulerAngles.y, 0f);
        }

        public void SetPlayerTransform(Transform player) => _playerTransform = player;
    }
}
