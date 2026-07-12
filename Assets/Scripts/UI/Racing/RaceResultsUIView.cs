using CarXStreet.Gameplay.Racing;
using CarXStreet.Racing.Data;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace CarXStreet.UI.Racing
{
    /// <summary>
    /// Post-race results summary with continue action.
    /// </summary>
    public sealed class RaceResultsUIView : MonoBehaviour
    {
        [SerializeField] RaceFlowController _raceFlow;
        [SerializeField] GameObject _panel;
        [SerializeField] TextMeshProUGUI _titleLabel;
        [SerializeField] TextMeshProUGUI _timeLabel;
        [SerializeField] TextMeshProUGUI _positionLabel;
        [SerializeField] TextMeshProUGUI _starsLabel;
        [SerializeField] Button _continueButton;
        [SerializeField] RaceRewardsUIView _rewardsView;

        void OnEnable()
        {
            if (_raceFlow != null)
            {
                _raceFlow.ResultsReady += ShowResults;
            }

            if (_continueButton != null)
            {
                _continueButton.onClick.AddListener(Hide);
            }

            Hide();
        }

        void OnDisable()
        {
            if (_raceFlow != null)
            {
                _raceFlow.ResultsReady -= ShowResults;
            }

            _continueButton?.onClick.RemoveAllListeners();
        }

        void ShowResults(RaceResultsData results)
        {
            if (_panel != null)
            {
                _panel.SetActive(true);
            }

            if (_titleLabel != null)
            {
                _titleLabel.text = results.Success ? "Victory" : "Defeat";
            }

            if (_timeLabel != null)
            {
                _timeLabel.text = $"Time {results.RaceTimeSeconds:0.00}s";
            }

            if (_positionLabel != null)
            {
                _positionLabel.text = $"Position P{results.FinishPosition}";
            }

            if (_starsLabel != null)
            {
                _starsLabel.text = new string('★', results.StarsEarned) + new string('☆', 3 - results.StarsEarned);
            }

            _rewardsView?.Show(results);
        }

        void Hide()
        {
            if (_panel != null)
            {
                _panel.SetActive(false);
            }
        }
    }
}
