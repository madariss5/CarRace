using CarXStreet.Core.DI;
using CarXStreet.Core.Interfaces;
using CarXStreet.World.ScriptableObjects;
using UnityEngine;

namespace CarXStreet.World.Player
{
    /// <summary>
    /// Respawns the player vehicle at the last safe road position or default spawn.
    /// </summary>
    public sealed class RespawnService : MonoBehaviour, IGameService, IInitializable
    {
        [SerializeField] WorldMapDefinition _worldMap;
        [SerializeField] Transform _playerTransform;
        [SerializeField] float _fallRespawnY = -20f;
        [SerializeField] float _rolloverRespawnDelay = 2f;

        Vector3 _lastSafePosition;
        Quaternion _lastSafeRotation;
        float _rolloverTimer;

        public void Initialize()
        {
            ServiceLocator.Registry.Register<RespawnService>(this);
            var spawn = _worldMap != null
                ? _worldMap.DefaultOpenWorldSpawnPosition
                : Vector3.zero;
            _lastSafePosition = spawn;
            _lastSafeRotation = Quaternion.identity;
        }

        void Awake() => Initialize();

        void Update()
        {
            if (_playerTransform == null)
            {
                return;
            }

            if (_playerTransform.position.y < _fallRespawnY)
            {
                Respawn();
                return;
            }

            if (Vector3.Angle(_playerTransform.up, Vector3.up) > 75f)
            {
                _rolloverTimer += Time.deltaTime;
                if (_rolloverTimer >= _rolloverRespawnDelay)
                {
                    Respawn();
                }
            }
            else
            {
                _rolloverTimer = 0f;
                _lastSafePosition = _playerTransform.position;
                _lastSafeRotation = _playerTransform.rotation;
            }
        }

        public void SetPlayerTransform(Transform player) => _playerTransform = player;

        public void Respawn()
        {
            if (_playerTransform == null)
            {
                return;
            }

            _playerTransform.SetPositionAndRotation(_lastSafePosition, _lastSafeRotation);
            var rb = _playerTransform.GetComponent<Rigidbody>();
            if (rb != null)
            {
                rb.linearVelocity = Vector3.zero;
                rb.angularVelocity = Vector3.zero;
            }

            _rolloverTimer = 0f;
        }

        public void SetSafePosition(Vector3 position, Quaternion rotation)
        {
            _lastSafePosition = position;
            _lastSafeRotation = rotation;
        }
    }
}
