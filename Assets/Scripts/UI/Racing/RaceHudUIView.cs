using CarXStreet.Gameplay.Racing;
using CarXStreet.Racing;
using CarXStreet.Racing.Data;
using CarXStreet.Racing.Session;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace CarXStreet.UI.Racing
{
    /// <summary>
    /// In-race HUD: timer, lap, position, drift score, pause/restart.
    /// </summary>
    public sealed class RaceHudUIView : MonoBehaviour
    {
        [SerializeField] RaceManager _raceManager;
        [SerializeField] RaceSessionController _sessionController;
        [SerializeField] RacePositionTracker _positionTracker;
        [SerializeField] RaceFlowController _raceFlow;
        [SerializeField] TextMeshProUGUI _timerLabel;
        [SerializeField] TextMeshProUGUI _lapLabel;
        [SerializeField] TextMeshProUGUI _positionLabel;
        [SerializeField] TextMeshProUGUI _driftLabel;
        [SerializeField] TextMeshProUGUI _countdownLabel;
        [SerializeField] Button _pauseButton;
        [SerializeField] Button _restartButton;
        [SerializeField] GameObject _rootPanel;

        void OnEnable()
        {
            if (_pauseButton != null)
            {
                _pauseButton.onClick.AddListener(() => _raceFlow?.PauseRace());
            }

            if (_restartButton != null)
            {
                _restartButton.onClick.AddListener(() => _raceFlow?.RestartRace());
            }
        }

        void OnDisable()
        {
            _pauseButton?.onClick.RemoveAllListeners();
            _restartButton?.onClick.RemoveAllListeners();
        }

        void Update()
        {
            var active = _raceManager != null && (_raceManager.IsRaceActive || _sessionController?.Phase == RacePhase.Countdown);
            if (_rootPanel != null)
            {
                _rootPanel.SetActive(active);
            }

            if (!active)
            {
                return;
            }

            if (_timerLabel != null)
            {
                _timerLabel.text = $"{_raceManager.RaceTimer:0.0}s";
            }

            if (_lapLabel != null)
            {
                _lapLabel.text = $"Lap {_raceManager.CurrentLap}";
            }

            if (_positionLabel != null && _positionTracker != null)
            {
                _positionLabel.text = $"P{_positionTracker.GetPlayerPosition()}";
            }

            if (_driftLabel != null)
            {
                _driftLabel.text = $"Drift {_raceManager.DriftScore:0}";
            }

            if (_countdownLabel != null)
            {
                _countdownLabel.gameObject.SetActive(_sessionController != null && _sessionController.Phase == RacePhase.Countdown);
            }
        }
    }
}
