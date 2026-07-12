using CarXStreet.AI.Driving;
using CarXStreet.Cars.Data;
using CarXStreet.Utilities.Constants;
using UnityEngine;

namespace CarXStreet.AI.Racing
{
    /// <summary>
    /// Opponent racer AI with rubber-banding, overtaking, and aggressive driving.
    /// </summary>
    [DisallowMultipleComponent]
    [RequireComponent(typeof(Rigidbody))]
    public sealed class RacerAIController : MonoBehaviour
    {
        [SerializeField] float _baseMaxSpeedKmh = 55f;
        [SerializeField] float _acceleration = 14f;
        [SerializeField] LaneFollowAgent _laneAgent;

        readonly RubberBandController _rubberBand = new();

        Rigidbody _rigidbody;
        Transform _playerTarget;
        RaceAIConfig _config;
        float _overtakeTimer;

        public void Configure(Transform playerTarget, RaceAIConfig config)
        {
            _playerTarget = playerTarget;
            _config = config;
            gameObject.tag = GameTags.AIVehicle;
            gameObject.layer = LayerMask.NameToLayer(GameLayers.AIVehicle);
        }

        void Awake()
        {
            _rigidbody = GetComponent<Rigidbody>();
            _laneAgent ??= GetComponent<LaneFollowAgent>();
        }

        void FixedUpdate()
        {
            if (_playerTarget == null)
            {
                return;
            }

            var speedMultiplier = _config.SpeedMultiplier * _rubberBand.EvaluateMultiplier(
                transform.position,
                _playerTarget.position,
                _config.RubberBandStrength);

            DriveTowardPlayer(speedMultiplier);
            TryOvertake();
        }

        void DriveTowardPlayer(float speedMultiplier)
        {
            var toPlayer = _playerTarget.position - transform.position;
            toPlayer.y = 0f;
            if (toPlayer.sqrMagnitude < 0.01f)
            {
                return;
            }

            var desired = Quaternion.LookRotation(toPlayer.normalized, Vector3.up);
            transform.rotation = Quaternion.Slerp(transform.rotation, desired, Time.fixedDeltaTime * (3f + _config.Aggression * 4f));

            var targetSpeedMs = (_baseMaxSpeedKmh * speedMultiplier) / 3.6f;
            if (_rigidbody.linearVelocity.magnitude < targetSpeedMs)
            {
                _rigidbody.AddForce(transform.forward * _acceleration, ForceMode.Acceleration);
            }

            if (_laneAgent != null)
            {
                var input = _laneAgent.BuildInput(transform);
                _rigidbody.AddForce(transform.right * input.Steer * 4f, ForceMode.Acceleration);
            }
        }

        void TryOvertake()
        {
            _overtakeTimer -= Time.fixedDeltaTime;
            if (_overtakeTimer > 0f || Random.value > _config.OvertakeProbability)
            {
                return;
            }

            if (Physics.Raycast(transform.position + Vector3.up, transform.forward, 12f, LayerMask.GetMask(GameLayers.AIVehicle, GameLayers.PlayerVehicle)))
            {
                var strafe = Random.value > 0.5f ? transform.right : -transform.right;
                _rigidbody.AddForce(strafe * (6f + _config.Aggression * 8f), ForceMode.VelocityChange);
                _overtakeTimer = 1.5f;
            }
        }
    }
}
