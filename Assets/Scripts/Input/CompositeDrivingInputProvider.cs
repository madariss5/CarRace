using System.Collections.Generic;
using CarXStreet.Cars.Data;
using CarXStreet.Input.Interfaces;
using UnityEngine;

namespace CarXStreet.Input
{
    /// <summary>
    /// Merges multiple input sources (mobile UI overrides keyboard when active).
    /// </summary>
    [DisallowMultipleComponent]
    public sealed class CompositeDrivingInputProvider : MonoBehaviour, IDrivingInputSource
    {
        [SerializeField] int _priority = 100;
        [SerializeField] List<MonoBehaviour> _sources = new();

        readonly List<IDrivingInputSource> _resolved = new();

        public int Priority => _priority;

        void Awake()
        {
            ResolveSources();
        }

        void ResolveSources()
        {
            _resolved.Clear();

            foreach (var source in _sources)
            {
                if (source is IDrivingInputSource drivingSource)
                {
                    RegisterSourceInternal(drivingSource);
                }
            }

            foreach (var behaviour in GetComponents<MonoBehaviour>())
            {
                if (behaviour != null && behaviour != this && behaviour is IDrivingInputSource autoSource)
                {
                    RegisterSourceInternal(autoSource);
                }
            }
        }

        public void RegisterSource(IDrivingInputSource source) => RegisterSourceInternal(source);

        void RegisterSourceInternal(IDrivingInputSource source)
        {
            if (source == null || source == this || _resolved.Contains(source))
            {
                return;
            }

            _resolved.Add(source);
            _resolved.Sort((a, b) => b.Priority.CompareTo(a.Priority));
        }

        public DrivingInputState ReadInput()
        {
            var result = DrivingInputState.Zero;
            foreach (var source in _resolved)
            {
                var sample = source.ReadInput();
                result = Merge(result, sample);
            }

            return result;
        }

        static DrivingInputState Merge(DrivingInputState baseState, DrivingInputState overlay)
        {
            return new DrivingInputState
            {
                Steer = Mathf.Abs(overlay.Steer) > 0.01f ? overlay.Steer : baseState.Steer,
                Throttle = overlay.Throttle > 0f ? overlay.Throttle : baseState.Throttle,
                Brake = overlay.Brake > 0f ? overlay.Brake : baseState.Brake,
                Handbrake = overlay.Handbrake || baseState.Handbrake,
                Reverse = overlay.Reverse || baseState.Reverse,
                Nitro = overlay.Nitro || baseState.Nitro,
                ShiftUp = overlay.ShiftUp || baseState.ShiftUp,
                ShiftDown = overlay.ShiftDown || baseState.ShiftDown,
                SwitchCamera = overlay.SwitchCamera || baseState.SwitchCamera,
                ToggleTransmission = overlay.ToggleTransmission || baseState.ToggleTransmission
            };
        }
    }
}
