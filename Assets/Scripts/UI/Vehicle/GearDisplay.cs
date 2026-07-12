using TMPro;
using UnityEngine;

namespace CarXStreet.UI.Vehicle
{
    /// <summary>
    /// Current gear indicator (R, N, 1-6).
    /// </summary>
    [DisallowMultipleComponent]
    public sealed class GearDisplay : MonoBehaviour
    {
        [SerializeField] TextMeshProUGUI _gearText;
        [SerializeField] Color _reverseColor = Color.yellow;
        [SerializeField] Color _normalColor = Color.white;

        public void SetGear(string gear, bool isReversing)
        {
            if (_gearText == null)
            {
                return;
            }

            _gearText.text = gear;
            _gearText.color = isReversing ? _reverseColor : _normalColor;
        }
    }
}
