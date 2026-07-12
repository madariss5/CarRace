using System;
using CarXStreet.Career.Services;
using CarXStreet.Core.Interfaces;
using CarXStreet.Racing;
using CarXStreet.Racing.Data;
using CarXStreet.Racing.ScriptableObjects;
using CarXStreet.Racing.Session;
using UnityEngine;

namespace CarXStreet.Gameplay.Racing
{
    /// <summary>
    /// Gameplay-layer orchestrator for race sessions, drift scoring, and career hooks.
    /// </summary>
    public sealed class RaceFlowController : MonoBehaviour, IInitializable
    {
        [SerializeField] RaceSessionController _sessionController;
        [SerializeField] RaceManager _raceManager;
        [SerializeField] CareerProgressionService _careerProgression;
        [SerializeField] DriftScoreReporter _driftReporter;

        RaceDefinition _pendingRace;

        public event Action<RaceResultsData> ResultsReady;

        public void Initialize()
        {
            if (_sessionController != null)
            {
                _sessionController.SessionEnded += OnSessionEnded;
            }
        }

        void Awake() => Initialize();

        void OnDestroy()
        {
            if (_sessionController != null)
            {
                _sessionController.SessionEnded -= OnSessionEnded;
            }
        }

        void Update()
        {
            if (_raceManager == null || !_raceManager.IsRaceActive || _driftReporter == null)
            {
                return;
            }

            var delta = _driftReporter.ConsumeDriftDelta();
            if (delta > 0f)
            {
                _raceManager.AddDriftScore(delta);
            }
        }

        public void RequestRaceStart(RaceStartPoint startPoint, Transform player)
        {
            if (startPoint == null || player == null)
            {
                return;
            }

            _pendingRace = startPoint.RaceDefinition;
            _sessionController?.StartSession(startPoint.RaceDefinition, player, startPoint.GridSlots);
        }

        public void RequestRaceStart(RaceDefinition race, Transform player, Transform[] gridSlots)
        {
            _pendingRace = race;
            _sessionController?.StartSession(race, player, gridSlots);
        }

        public void PauseRace() => _sessionController?.Pause();

        public void ResumeRace() => _sessionController?.Resume();

        public void RestartRace() => _sessionController?.Restart();

        void OnSessionEnded(RaceResultsData results)
        {
            if (_pendingRace != null)
            {
                _careerProgression?.OnRaceCompleted(_pendingRace, results);
            }

            ResultsReady?.Invoke(results);
            _pendingRace = null;
        }
    }
}
