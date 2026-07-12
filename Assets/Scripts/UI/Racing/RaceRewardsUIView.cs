using CarXStreet.Racing.Data;
using TMPro;
using UnityEngine;

namespace CarXStreet.UI.Racing
{
    /// <summary>
    /// Displays cash, XP, reputation, and unlock rewards.
    /// </summary>
    public sealed class RaceRewardsUIView : MonoBehaviour
    {
        [SerializeField] GameObject _panel;
        [SerializeField] TextMeshProUGUI _cashLabel;
        [SerializeField] TextMeshProUGUI _xpLabel;
        [SerializeField] TextMeshProUGUI _repLabel;
        [SerializeField] TextMeshProUGUI _bonusLabel;

        public void Show(RaceResultsData results)
        {
            if (_panel != null)
            {
                _panel.SetActive(results.Success);
            }

            if (_cashLabel != null)
            {
                _cashLabel.text = $"+${results.CashReward}";
            }

            if (_xpLabel != null)
            {
                _xpLabel.text = $"+{results.XpReward} XP";
            }

            if (_repLabel != null)
            {
                _repLabel.text = $"+{results.ReputationReward} Rep";
            }

            if (_bonusLabel != null)
            {
                var bonus = string.Empty;
                if (results.IsNewBestTime)
                {
                    bonus += "New Best Time! ";
                }

                if (results.IsNewBestDrift)
                {
                    bonus += "New Best Drift! ";
                }

                _bonusLabel.text = bonus;
            }
        }
    }
}
