using System;
using UnityEngine;

namespace CarXStreet.Traffic.Lanes
{
    /// <summary>
    /// Timed traffic light with intersection integration and state change events.
    /// </summary>
    public sealed class TrafficLightController : MonoBehaviour
    {
        public enum LightState
        {
            Green = 0,
            Yellow = 1,
            Red = 2
        }

        [SerializeField] float _greenDuration = 12f;
        [SerializeField] float _yellowDuration = 3f;
        [SerializeField] float _redDuration = 12f;
        [SerializeField] Renderer[] _bulbRenderers;
        [SerializeField] Color _greenColor = Color.green;
        [SerializeField] Color _yellowColor = Color.yellow;
        [SerializeField] Color _redColor = Color.red;
        [SerializeField] TrafficIntersection _intersection;

        LightState _state = LightState.Green;
        float _timer;

        public event Action<LightState> StateChanged;

        public LightState State => _state;
        public bool AllowsTraffic => _state == LightState.Green;
        public TrafficIntersection Intersection => _intersection;

        void Awake()
        {
            if (_intersection == null)
            {
                _intersection = GetComponentInParent<TrafficIntersection>();
            }

            ApplyVisual();
        }

        void Update()
        {
            _timer += Time.deltaTime;
            switch (_state)
            {
                case LightState.Green when _timer >= _greenDuration:
                    SetState(LightState.Yellow);
                    break;
                case LightState.Yellow when _timer >= _yellowDuration:
                    SetState(LightState.Red);
                    break;
                case LightState.Red when _timer >= _redDuration:
                    SetState(LightState.Green);
                    break;
            }
        }

        public void SetState(LightState state)
        {
            if (_state == state)
            {
                return;
            }

            _state = state;
            _timer = 0f;
            ApplyVisual();
            StateChanged?.Invoke(_state);
        }

        void ApplyVisual()
        {
            if (_bulbRenderers == null)
            {
                return;
            }

            var color = _state switch
            {
                LightState.Green => _greenColor,
                LightState.Yellow => _yellowColor,
                _ => _redColor
            };

            foreach (var renderer in _bulbRenderers)
            {
                if (renderer != null)
                {
                    renderer.material.color = color;
                }
            }
        }
    }
}
