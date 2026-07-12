using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace CarXStreet.UI.Vehicle
{
    /// <summary>
    /// RPM gauge with optional nitro highlight.
    /// </summary>
    [DisallowMultipleComponent]
    public sealed class RpmGaugeDisplay : MonoBehaviour
    {
        [SerializeField] TextMeshProUGUI _rpmText;
        [SerializeField] Image _needle;
        [SerializeField] Image _nitroGlow;
        [SerializeField] float _maxRpm = 8000f;
        [SerializeField] float _maxNeedleAngle = -210f;
        [SerializeField] float _minNeedleAngle = 30f;

        public void SetRpm(float rpm, bool nitroActive)
        {
            if (_rpmText != null)
            {
                _rpmText.text = Mathf.RoundToInt(rpm).ToString();
            }

            if (_needle != null)
            {
                var t = Mathf.Clamp01(rpm / _maxRpm);
                var angle = Mathf.Lerp(_minNeedleAngle, _maxNeedleAngle, t);
                _needle.rectTransform.localRotation = Quaternion.Euler(0f, 0f, angle);
            }

            if (_nitroGlow != null)
            {
                _nitroGlow.enabled = nitroActive;
            }
        }
    }
}
