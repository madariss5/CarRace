using System;
using CarXStreet.Core.DI;
using CarXStreet.Core.Events;
using CarXStreet.Core.Interfaces;
using CarXStreet.Managers;
using CarXStreet.Racing.Data;
using CarXStreet.Racing.Events;
using CarXStreet.Racing.ScriptableObjects;
using UnityEngine;

namespace CarXStreet.Racing
{
    /// <summary>
    /// Core race rules engine: checkpoints, laps, drift, elimination, and finish evaluation.
    /// </summary>
    public sealed class RaceManager : MonoBehaviour, IGameService, IInitializable
    {
        [SerializeField] GameStateMachine _gameStateMachine;
        [SerializeField] RaceStartedEvent _raceStartedEvent;
        [SerializeField] RaceEndedEvent _raceEndedEvent;
        [SerializeField] Traffic.TrafficManager _trafficManager;

        RaceDefinition _activeRace;
        Transform _player;
        float _raceTimer;
        int _currentLap = 1;
        int _nextCheckpoint;
        float _driftScore;
        float _highwaySpeedAccumulator;
        int _highwaySpeedSamples;
        int _activeOpponents = 3;
        bool _isActive;
        bool _isPaused;
        bool _waitingForGo;

        public event Action<RaceResultsData> RaceEnded;

        public bool IsRaceActive => _isActive;
        public bool IsPaused => _isPaused;
        public bool WaitingForGo => _waitingForGo;
        public RaceDefinition ActiveRace => _activeRace;
        public float RaceTimer => _raceTimer;
        public int CurrentLap => _currentLap;
        public int NextCheckpoint => _nextCheckpoint;
        public float DriftScore => _driftScore;
        public int ActiveOpponents => _activeOpponents;

        public void Initialize() => ServiceLocator.Registry.Register<RaceManager>(this);

        void Awake() => Initialize();

        void Update()
        {
            if (!_isActive || _activeRace == null || _isPaused || _waitingForGo)
            {
                return;
            }

            _raceTimer += Time.deltaTime;
            SampleHighwaySpeed();

            if (_activeRace.TimeLimitSeconds > 0f && _raceTimer > _activeRace.TimeLimitSeconds
                && _activeRace.RaceType != RaceType.TimeTrial)
            {
                EndRace(false, 99);
            }
        }

        public void PrepareRace(RaceDefinition definition, Transform player)
        {
            _activeRace = definition;
            _player = player;
            _raceTimer = 0f;
            _currentLap = 1;
            _nextCheckpoint = 0;
            _driftScore = 0f;
            _highwaySpeedAccumulator = 0f;
            _highwaySpeedSamples = 0;
            _activeOpponents = definition != null ? definition.OpponentCount : 0;
            _isActive = true;
            _isPaused = false;
            _waitingForGo = true;
            _gameStateMachine?.SetState(GameState.Racing);
            _trafficManager?.SetTrafficEnabled(ShouldEnableTraffic(definition));
        }

        public void BeginGo()
        {
            _waitingForGo = false;
            _raceStartedEvent?.Raise();
        }

        public void PauseRace()
        {
            if (!_isActive)
            {
                return;
            }

            _isPaused = true;
            Time.timeScale = 0f;
            _gameStateMachine?.SetState(GameState.Paused);
        }

        public void ResumeRace()
        {
            if (!_isActive)
            {
                return;
            }

            _isPaused = false;
            Time.timeScale = 1f;
            _gameStateMachine?.SetState(GameState.Racing);
        }

        public void RestartRace()
        {
            if (_activeRace == null || _player == null)
            {
                return;
            }

            var definition = _activeRace;
            Time.timeScale = 1f;
            EndRace(false, 99, silent: true);
            PrepareRace(definition, _player);
            BeginGo();
        }

        public void RegisterCheckpoint(int checkpointIndex)
        {
            if (!_isActive || _waitingForGo || checkpointIndex != _nextCheckpoint)
            {
                return;
            }

            _nextCheckpoint++;
            var required = GetRequiredCheckpoints();
            if (_nextCheckpoint >= required)
            {
                OnLapCompleted();
            }
        }

        public void AddDriftScore(float points) => _driftScore += points;

        public void RegisterOpponentEliminated()
        {
            _activeOpponents = Mathf.Max(0, _activeOpponents - 1);
        }

        public void ForceFinish(int playerPosition)
        {
            var success = EvaluateSuccess(playerPosition);
            EndRace(success, playerPosition);
        }

        void OnLapCompleted()
        {
            if (_activeRace.RaceType == RaceType.Elimination && _currentLap < _activeRace.Laps)
            {
                RegisterOpponentEliminated();
            }

            if (IsFinalLap())
            {
                ForceFinish(1);
                return;
            }

            _currentLap++;
            _nextCheckpoint = 0;
        }

        bool IsFinalLap()
        {
            return _activeRace.RaceType switch
            {
                RaceType.Sprint or RaceType.CheckpointRace or RaceType.Drag => true,
                RaceType.TimeTrial => true,
                RaceType.Drift => true,
                RaceType.HighwayRace => true,
                _ => _currentLap >= _activeRace.Laps
            };
        }

        int GetRequiredCheckpoints()
        {
            return _activeRace.RaceType switch
            {
                RaceType.Drag => 1,
                _ => _activeRace.CheckpointCount
            };
        }

        void SampleHighwaySpeed()
        {
            if (_activeRace.RaceType != RaceType.HighwayRace || _player == null)
            {
                return;
            }

            var rb = _player.GetComponent<Rigidbody>();
            if (rb == null)
            {
                return;
            }

            _highwaySpeedAccumulator += rb.linearVelocity.magnitude * 3.6f;
            _highwaySpeedSamples++;
        }

        bool EvaluateSuccess(int position)
        {
            if (_activeRace == null)
            {
                return false;
            }

            return _activeRace.RaceType switch
            {
                RaceType.Drift => _driftScore >= _activeRace.TargetDriftScore,
                RaceType.TimeTrial => _activeRace.TimeLimitSeconds <= 0f || _raceTimer <= _activeRace.TimeLimitSeconds,
                RaceType.HighwayRace => GetAverageHighwaySpeed() >= _activeRace.HighwayTargetSpeedKmh,
                RaceType.Elimination => position <= 3,
                RaceType.Drag => _raceTimer > 0f,
                _ => position <= 3
            };
        }

        float GetAverageHighwaySpeed()
        {
            return _highwaySpeedSamples > 0 ? _highwaySpeedAccumulator / _highwaySpeedSamples : 0f;
        }

        void EndRace(bool success, int position, bool silent = false)
        {
            _isActive = false;
            _waitingForGo = false;
            Time.timeScale = 1f;

            RaceResultsData results = default;
            if (_activeRace != null)
            {
                var stars = RaceRewardCalculator.CalculateStars(_activeRace, success, _raceTimer, _driftScore, position);
                results = RaceRewardCalculator.BuildResults(_activeRace, success, position, _raceTimer, _driftScore, stars);
                if (success && !silent)
                {
                    RaceRewardService.GrantRewards(results);
                }

                if (!silent)
                {
                    RaceEnded?.Invoke(results);
                    _raceEndedEvent?.Raise(results);
                }
            }

            _gameStateMachine?.SetState(GameState.OpenWorld);
            _trafficManager?.SetTrafficEnabled(true);
            _activeRace = null;
        }

        static bool ShouldEnableTraffic(RaceDefinition definition)
        {
            if (definition == null)
            {
                return true;
            }

            return definition.RaceType is not (RaceType.Drift or RaceType.Drag);
        }
    }
}
