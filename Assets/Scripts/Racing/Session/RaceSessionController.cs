using System.Collections;
using CarXStreet.Core.DI;
using CarXStreet.Core.Interfaces;
using CarXStreet.Racing.Data;
using CarXStreet.Racing.Events;
using CarXStreet.Racing.ScriptableObjects;
using UnityEngine;

namespace CarXStreet.Racing.Session
{
    /// <summary>
    /// Full race flow: grid spawn, countdown, AI opponents, pause/restart, and finish handoff.
    /// </summary>
    public sealed class RaceSessionController : MonoBehaviour, IGameService, IInitializable
    {
        [SerializeField] RaceManager _raceManager;
        [SerializeField] RaceGridSpawner _gridSpawner;
        [SerializeField] RaceOpponentManager _opponentManager;
        [SerializeField] RacePositionTracker _positionTracker;
        [SerializeField] RacePhaseChangedEvent _phaseChangedEvent;
        [SerializeField] float _countdownSeconds = 3f;

        RacePhase _phase = RacePhase.Idle;
        Coroutine _countdownRoutine;

        public RacePhase Phase => _phase;
        public event System.Action<RaceResultsData> SessionEnded;

        public void Initialize() => ServiceLocator.Registry.Register<RaceSessionController>(this);

        void Awake()
        {
            Initialize();
            if (_raceManager != null)
            {
                _raceManager.RaceEnded += OnRaceEnded;
            }
        }

        void OnDestroy()
        {
            if (_raceManager != null)
            {
                _raceManager.RaceEnded -= OnRaceEnded;
            }
        }

        public void StartSession(RaceDefinition race, Transform player, Transform[] gridSlots)
        {
            if (race == null || player == null)
            {
                return;
            }

            SetPhase(RacePhase.GridSpawn);
            _gridSpawner?.SpawnPlayer(player, gridSlots);
            _raceManager?.PrepareRace(race, player);
            _opponentManager?.SpawnOpponents(race, gridSlots, player);
            _positionTracker?.Begin(race, player, _opponentManager);

            if (_countdownRoutine != null)
            {
                StopCoroutine(_countdownRoutine);
            }

            _countdownRoutine = StartCoroutine(CountdownRoutine());
        }

        IEnumerator CountdownRoutine()
        {
            SetPhase(RacePhase.Countdown);
            var remaining = _countdownSeconds;
            while (remaining > 0f)
            {
                remaining -= Time.deltaTime;
                yield return null;
            }

            SetPhase(RacePhase.Racing);
            _raceManager?.BeginGo();
        }

        public void Pause() => _raceManager?.PauseRace();

        public void Resume() => _raceManager?.ResumeRace();

        public void Restart()
        {
            if (_raceManager?.ActiveRace == null || _positionTracker?.Player == null)
            {
                return;
            }

            var race = _raceManager.ActiveRace;
            var player = _positionTracker.Player;
            var slots = _gridSpawner != null ? _gridSpawner.LastGridSlots : null;
            _opponentManager?.ClearOpponents();
            StartSession(race, player, slots);
        }

        public void AbortSession()
        {
            if (_countdownRoutine != null)
            {
                StopCoroutine(_countdownRoutine);
            }

            _opponentManager?.ClearOpponents();
            SetPhase(RacePhase.Idle);
        }

        void OnRaceEnded(RaceResultsData results)
        {
            SetPhase(RacePhase.Finished);
            _opponentManager?.ClearOpponents();
            SessionEnded?.Invoke(results);
        }

        void SetPhase(RacePhase phase)
        {
            _phase = phase;
            _phaseChangedEvent?.Raise(phase);
        }
    }
}
