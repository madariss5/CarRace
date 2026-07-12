using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace CarXStreet.UI.Vehicle
{
    /// <summary>
    /// Digital or analog speed readout in km/h.
    /// </summary>
    [DisallowMultipleComponent]
    public sealed class SpeedometerDisplay : MonoBehaviour
    {
        [SerializeField] TextMeshProUGUI _speedText;
        [SerializeField] Image _needle;
        [SerializeField] float _maxNeedleAngle = -220f;
        [SerializeField] float _minNeedleAngle = 45f;
        [SerializeField] float _maxSpeedKmh = 280f;
        [SerializeField] string _format = "{0:0}";

        public void SetSpeed(float speedKmh)
        {
            if (_speedText != null)
            {
                _speedText.text = string.Format(_format, speedKmh);
            }

            if (_needle != null)
            {
                var t = Mathf.Clamp01(speedKmh / _maxSpeedKmh);
                var angle = Mathf.Lerp(_minNeedleAngle, _maxNeedleAngle, t);
                _needle.rectTransform.localRotation = Quaternion.Euler(0f, 0f, angle);
            }
        }
    }
}
