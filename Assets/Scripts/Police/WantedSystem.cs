using CarXStreet.Core.DI;
using CarXStreet.Core.Events;
using CarXStreet.Core.Interfaces;
using UnityEngine;

namespace CarXStreet.Police
{
    /// <summary>
    /// Tracks player offenses and escalates wanted level (0-5).
    /// </summary>
    public sealed class WantedSystem : MonoBehaviour, IGameService, IInitializable
    {
        [SerializeField] float _decayPerSecond = 0.08f;
        [SerializeField] float _speedingThresholdKmh = 110f;
        [SerializeField] WantedLevelChangedEvent _wantedChangedEvent;
        [SerializeField] Transform _playerTransform;

        int _wantedLevel;
        float _heat;

        public int WantedLevel => _wantedLevel;

        public void Initialize() => ServiceLocator.Registry.Register<WantedSystem>(this);

        void Awake() => Initialize();

        void Update()
        {
            if (_wantedLevel > 0)
            {
                _heat = Mathf.Max(0f, _heat - _decayPerSecond * Time.deltaTime);
                if (_heat <= 0.01f)
                {
                    SetWantedLevel(_wantedLevel - 1);
                }
            }
        }

        public void SetPlayerTransform(Transform player) => _playerTransform = player;

        public void ReportSpeeding(float speedKmh)
        {
            if (speedKmh > _speedingThresholdKmh)
            {
                AddHeat(0.15f);
            }
        }

        public void ReportCollision(float impulse)
        {
            AddHeat(Mathf.Clamp01(impulse / 20f) * 0.35f);
        }

        public void ReportRaceViolation() => AddHeat(0.5f);

        void AddHeat(float amount)
        {
            _heat = Mathf.Clamp01(_heat + amount);
            var target = Mathf.Clamp(Mathf.CeilToInt(_heat * 5f), 0, 5);
            SetWantedLevel(target);
        }

        void SetWantedLevel(int level)
        {
            level = Mathf.Clamp(level, 0, 5);
            if (level == _wantedLevel)
            {
                return;
            }

            _wantedLevel = level;
            _wantedChangedEvent?.Raise();
            ServiceLocator.TryGet<PoliceDispatchService>(out var dispatch);
            dispatch?.OnWantedLevelChanged(_wantedLevel);
        }
    }
}
