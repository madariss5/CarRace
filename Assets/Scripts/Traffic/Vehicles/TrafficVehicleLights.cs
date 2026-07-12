using CarXStreet.Traffic.Data;
using UnityEngine;

namespace CarXStreet.Traffic.Vehicles
{
    /// <summary>
    /// Visual feedback for brake, turn indicator, and reverse lights.
    /// All renderers are inspector-assigned — no hardcoded scene references.
    /// </summary>
    public sealed class TrafficVehicleLights : MonoBehaviour
    {
        [Header("Brake")]
        [SerializeField] Renderer[] _brakeLightRenderers;
        [SerializeField] Color _brakeOnColor = new(1f, 0.15f, 0.05f);
        [SerializeField] Color _brakeOffColor = new(0.35f, 0.02f, 0.02f);

        [Header("Indicators")]
        [SerializeField] Renderer[] _leftIndicatorRenderers;
        [SerializeField] Renderer[] _rightIndicatorRenderers;
        [SerializeField] Color _indicatorOnColor = new(1f, 0.75f, 0.1f);
        [SerializeField] Color _indicatorOffColor = Color.black;

        [Header("Reverse")]
        [SerializeField] Renderer[] _reverseLightRenderers;
        [SerializeField] Color _reverseOnColor = Color.white;
        [SerializeField] Color _reverseOffColor = new(0.2f, 0.2f, 0.2f);

        [SerializeField] float _indicatorBlinkHz = 2f;

        TrafficDrivingState _state;
        bool _leftIndicator;
        bool _rightIndicator;
        float _blinkTimer;

        public void ApplyState(TrafficDrivingState state, bool braking, bool reversing)
        {
            _state = state;
            SetColor(_brakeLightRenderers, braking ? _brakeOnColor : _brakeOffColor);
            SetColor(_reverseLightRenderers, reversing ? _reverseOnColor : _reverseOffColor);
            UpdateIndicators();
        }

        public void SetLaneChangeDirection(bool toRight)
        {
            _leftIndicator = !toRight;
            _rightIndicator = toRight;
        }

        public void ClearIndicators()
        {
            _leftIndicator = false;
            _rightIndicator = false;
            SetColor(_leftIndicatorRenderers, _indicatorOffColor);
            SetColor(_rightIndicatorRenderers, _indicatorOffColor);
        }

        void Update()
        {
            if (_leftIndicator || _rightIndicator)
            {
                _blinkTimer += Time.deltaTime * _indicatorBlinkHz;
                var on = Mathf.PingPong(_blinkTimer, 1f) > 0.5f;
                SetColor(_leftIndicatorRenderers, _leftIndicator && on ? _indicatorOnColor : _indicatorOffColor);
                SetColor(_rightIndicatorRenderers, _rightIndicator && on ? _indicatorOnColor : _indicatorOffColor);
            }
        }

        void UpdateIndicators()
        {
            if (!_leftIndicator && !_rightIndicator)
            {
                SetColor(_leftIndicatorRenderers, _indicatorOffColor);
                SetColor(_rightIndicatorRenderers, _indicatorOffColor);
            }
        }

        static void SetColor(Renderer[] renderers, Color color)
        {
            if (renderers == null)
            {
                return;
            }

            foreach (var renderer in renderers)
            {
                if (renderer != null)
                {
                    renderer.material.color = color;
                }
            }
        }

        public void ResetLights()
        {
            _state = TrafficDrivingState.FollowLane;
            ClearIndicators();
            SetColor(_brakeLightRenderers, _brakeOffColor);
            SetColor(_reverseLightRenderers, _reverseOffColor);
        }
    }
}
