using CarXStreet.Traffic.Data;
using CarXStreet.Traffic.Lanes;
using CarXStreet.Traffic.ScriptableObjects;
using CarXStreet.Traffic.Vehicles;
using UnityEngine;

namespace CarXStreet.Traffic.AI
{
    /// <summary>
    /// Advanced traffic AI brain: lane follow, lane change, overtake, emergency braking,
    /// traffic lights, obstacle avoidance, and reverse-when-stuck behavior.
    /// </summary>
    [DisallowMultipleComponent]
    [RequireComponent(typeof(Rigidbody))]
    public sealed class TrafficDrivingBrain : MonoBehaviour
    {
        [SerializeField] TrafficSensorSuite _sensors;
        [SerializeField] TrafficVehicleLights _lights;

        readonly TrafficLaneNavigator _navigator = new();

        Rigidbody _rigidbody;
        TrafficSettings _settings;
        TrafficBehaviorProfile _profile;
        TrafficVehicleDefinition _definition;
        Transform _playerTransform;

        TrafficLane _homeLane;
        TrafficLane _pendingLane;
        TrafficDrivingState _state = TrafficDrivingState.FollowLane;
        float _targetSpeedKmh;
        float _laneChangeTimer;
        float _mergeBackTimer;
        float _stuckTimer;
        float _reverseTimer;
        bool _laneChangeToRight;
        bool _isEmergency;
        int _simulationFrame;

        public TrafficDrivingState State => _state;
        public TrafficLane CurrentLane => _navigator.Lane;
        public TrafficVehicleDefinition Definition => _definition;

        void Awake()
        {
            _rigidbody = GetComponent<Rigidbody>();
            _sensors ??= GetComponent<TrafficSensorSuite>();
            _lights ??= GetComponent<TrafficVehicleLights>();
        }

        public void Configure(TrafficSettings settings, TrafficVehicleDefinition definition, bool emergency)
        {
            _settings = settings;
            _definition = definition;
            _profile = settings != null ? settings.BehaviorProfile : null;
            _isEmergency = emergency || definition != null && definition.IgnoresTrafficLights;
            _sensors?.Configure(_profile);
        }

        public void SetPlayerTransform(Transform player) => _playerTransform = player;

        public void BeginDriving(TrafficLane lane)
        {
            _homeLane = lane;
            _navigator.AssignLane(lane, transform.position);
            _state = TrafficDrivingState.FollowLane;
            _targetSpeedKmh = ResolveCruiseSpeed();
            _laneChangeTimer = 0f;
            _mergeBackTimer = 0f;
            _stuckTimer = 0f;
            _reverseTimer = 0f;
            _lights?.ClearIndicators();
        }

        public void StopDriving()
        {
            _navigator.AssignLane(null, transform.position);
            _homeLane = null;
            _state = TrafficDrivingState.FollowLane;
            _lights?.ResetLights();
        }

        void FixedUpdate()
        {
            if (_navigator.Lane == null || _profile == null || _definition == null)
            {
                return;
            }

            _simulationFrame++;
            var reduced = ShouldUseReducedSimulation();
            if (reduced && _simulationFrame % _profile.ReducedSimulationInterval != 0)
            {
                return;
            }

            _sensors.Tick(transform, reduced);
            EvaluateStateMachine();
            ApplySteering();
            ApplyThrottleAndBrakes();
            _navigator.Advance(transform.position, _profile);
            UpdateLightFeedback();
        }

        bool ShouldUseReducedSimulation()
        {
            if (_playerTransform == null)
            {
                return false;
            }

            return Vector3.SqrMagnitude(transform.position - _playerTransform.position)
                > _profile.ReducedSimulationDistance * _profile.ReducedSimulationDistance;
        }

        void EvaluateStateMachine()
        {
            if (_state == TrafficDrivingState.Reversing)
            {
                _reverseTimer += Time.fixedDeltaTime;
                if (_reverseTimer >= _profile.ReverseDuration)
                {
                    _state = TrafficDrivingState.FollowLane;
                    _stuckTimer = 0f;
                }

                _targetSpeedKmh = -_profile.ReverseSpeedKmh;
                return;
            }

            if (_state == TrafficDrivingState.LaneChanging || _state == TrafficDrivingState.Overtaking)
            {
                _laneChangeTimer += Time.fixedDeltaTime;
                var progress = Mathf.Clamp01(_laneChangeTimer / _profile.LaneChangeDuration);
                var laneWidth = _navigator.Lane != null ? _navigator.Lane.LaneWidth : 3.5f;
                var offset = Mathf.Lerp(0f, _laneChangeToRight ? laneWidth : -laneWidth, progress);
                _navigator.SetLateralOffset(offset);

                if (progress >= 1f && _pendingLane != null)
                {
                    _navigator.SwitchLane(_pendingLane, transform.position);
                    _navigator.SetLateralOffset(0f);
                    _pendingLane = null;
                    _laneChangeTimer = 0f;
                    _lights?.ClearIndicators();

                    if (_state != TrafficDrivingState.Overtaking)
                    {
                        _state = TrafficDrivingState.FollowLane;
                    }
                }

                _targetSpeedKmh = ResolveCruiseSpeed() + (_state == TrafficDrivingState.Overtaking
                    ? _settings.OvertakeSpeedBonusKmh
                    : 0f);
                return;
            }

            if (ShouldStopForTrafficLight())
            {
                _state = TrafficDrivingState.WaitingAtLight;
                _targetSpeedKmh = 0f;
                return;
            }

            var followDistance = _profile.FollowDistance * _definition.FollowDistanceMultiplier;
            var forward = _sensors.Forward;

            if (forward.HasHit && forward.Distance <= _profile.EmergencyBrakeDistance)
            {
                _state = TrafficDrivingState.EmergencyBraking;
                _targetSpeedKmh = 0f;
                TrackStuck();
                return;
            }

            if (forward.HasHit && forward.Distance <= followDistance)
            {
                _state = TrafficDrivingState.Decelerating;
                var ratio = Mathf.Clamp01(forward.Distance / followDistance);
                _targetSpeedKmh = ResolveCruiseSpeed() * ratio;

                if (TryYieldToEmergency(forward))
                {
                    _state = TrafficDrivingState.Yielding;
                    _targetSpeedKmh = 0f;
                    return;
                }

                if (TryBeginOvertakeOrLaneChange())
                {
                    return;
                }

                TrackStuck();
                return;
            }

            if (_state == TrafficDrivingState.Overtaking)
            {
                _mergeBackTimer += Time.fixedDeltaTime;
                if (_mergeBackTimer >= _profile.MergeBackDelay && _homeLane != null && _navigator.Lane != _homeLane)
                {
                    BeginLaneChange(_homeLane, false, TrafficDrivingState.FollowLane);
                    _mergeBackTimer = 0f;
                    return;
                }
            }

            _stuckTimer = 0f;
            _state = TrafficDrivingState.FollowLane;
            _targetSpeedKmh = ResolveCruiseSpeed();
        }

        bool ShouldStopForTrafficLight()
        {
            if (_definition.IgnoresTrafficLights)
            {
                return false;
            }

            var lane = _navigator.Lane;
            var intersection = lane?.Intersection;
            if (intersection == null)
            {
                return false;
            }

            return intersection.IsApproachingStop(lane, transform.position, _profile.StopLineDistance)
                && !intersection.AllowsTraffic(_isEmergency);
        }

        bool TryYieldToEmergency(TrafficSensorReading forward)
        {
            if (!forward.IsTrafficVehicle || forward.HitCollider == null)
            {
                return false;
            }

            var other = forward.HitCollider.GetComponentInParent<TrafficDrivingBrain>();
            return other != null && other._definition != null && other._definition.ClearsLanesForEmergency;
        }

        bool TryBeginOvertakeOrLaneChange()
        {
            var lane = _navigator.Lane;
            if (lane == null)
            {
                return false;
            }

            var roll = Random.value;
            if (lane.AllowsOvertake && lane.RightLane != null && roll < _definition.OvertakeAggression)
            {
                if (_sensors.Right.Distance >= _profile.MinGapForLaneChange)
                {
                    BeginLaneChange(lane.RightLane, true, TrafficDrivingState.Overtaking);
                    return true;
                }
            }

            if (roll < _definition.LaneChangeProbability && lane.LeftLane != null && _sensors.Left.Distance >= _profile.MinGapForLaneChange)
            {
                BeginLaneChange(lane.LeftLane, false, TrafficDrivingState.LaneChanging);
                return true;
            }

            return false;
        }

        void BeginLaneChange(TrafficLane targetLane, bool toRight, TrafficDrivingState nextState)
        {
            _pendingLane = targetLane;
            _laneChangeToRight = toRight;
            _laneChangeTimer = 0f;
            _state = nextState;
            _lights?.SetLaneChangeDirection(toRight);
            _targetSpeedKmh = ResolveCruiseSpeed() + (nextState == TrafficDrivingState.Overtaking
                ? _settings.OvertakeSpeedBonusKmh
                : 0f);
        }

        void TrackStuck()
        {
            if (_rigidbody.linearVelocity.magnitude > _profile.StuckSpeedThresholdMs)
            {
                _stuckTimer = 0f;
                return;
            }

            _stuckTimer += Time.fixedDeltaTime;
            if (_stuckTimer >= _profile.StuckTimeBeforeReverse)
            {
                _state = TrafficDrivingState.Reversing;
                _reverseTimer = 0f;
                _targetSpeedKmh = -_profile.ReverseSpeedKmh;
            }
        }

        void ApplySteering()
        {
            var target = _navigator.GetSteeringTarget(_profile);
            var toTarget = target - transform.position;
            toTarget.y = 0f;

            if (toTarget.sqrMagnitude < 0.01f)
            {
                return;
            }

            var desiredRot = Quaternion.LookRotation(toTarget.normalized, Vector3.up);
            var strength = _settings != null ? _settings.LaneFollowStrength : 4f;
            transform.rotation = Quaternion.Slerp(transform.rotation, desiredRot, Time.fixedDeltaTime * strength);

            // Lateral obstacle nudge.
            if (_sensors.Left.HasHit && !_sensors.Right.HasHit)
            {
                transform.position += transform.right * 0.02f;
            }
            else if (_sensors.Right.HasHit && !_sensors.Left.HasHit)
            {
                transform.position -= transform.right * 0.02f;
            }
        }

        void ApplyThrottleAndBrakes()
        {
            var speedMs = _rigidbody.linearVelocity.magnitude;
            var signedSpeed = Vector3.Dot(_rigidbody.linearVelocity, transform.forward);
            var targetSpeedMs = _targetSpeedKmh / 3.6f;

            if (_state == TrafficDrivingState.Reversing)
            {
                if (signedSpeed > -targetSpeedMs)
                {
                    _rigidbody.AddForce(-transform.forward * _definition.Acceleration, ForceMode.Acceleration);
                }

                return;
            }

            if (speedMs < targetSpeedMs)
            {
                _rigidbody.AddForce(transform.forward * _definition.Acceleration, ForceMode.Acceleration);
            }
            else if (speedMs > targetSpeedMs)
            {
                _rigidbody.AddForce(-transform.forward * _definition.BrakeForce, ForceMode.Acceleration);
            }
        }

        void UpdateLightFeedback()
        {
            var braking = _state is TrafficDrivingState.Decelerating
                or TrafficDrivingState.EmergencyBraking
                or TrafficDrivingState.WaitingAtLight
                or TrafficDrivingState.Yielding;
            var reversing = _state == TrafficDrivingState.Reversing;
            _lights?.ApplyState(_state, braking, reversing);
        }

        float ResolveCruiseSpeed()
        {
            var laneLimit = _navigator.Lane != null ? _navigator.Lane.SpeedLimitKmh : _settings.CruiseSpeedKmh;
            var vehicleMax = _definition.MaxSpeedKmh;
            var global = _settings != null ? _settings.CruiseSpeedKmh : laneLimit;
            return Mathf.Min(vehicleMax, laneLimit, global);
        }
    }
}
