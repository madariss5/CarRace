using System;
using CarXStreet.Core.Data;
using CarXStreet.Career.ScriptableObjects;
using CarXStreet.Career.Services;
using CarXStreet.Core.DI;
using CarXStreet.Core.Interfaces;
using CarXStreet.Gameplay.Racing;
using CarXStreet.Managers;
using CarXStreet.Racing.Data;
using CarXStreet.Racing.ScriptableObjects;
using UnityEngine;

namespace CarXStreet.Gameplay.Career
{
    /// <summary>
    /// Career mode orchestrator: chapters, clubs, missions, and race launching.
    /// </summary>
    public sealed class CareerController : MonoBehaviour, IInitializable
    {
        [SerializeField] CareerCatalog _catalog;
        [SerializeField] MissionService _missionService;
        [SerializeField] CareerProgressionService _progressionService;
        [SerializeField] RaceFlowController _raceFlow;
        [SerializeField] GameStateMachine _gameStateMachine;
        [SerializeField] Transform _careerRaceSpawnPoint;
        [SerializeField] Transform[] _careerGridSlots;

        ISaveService _save;

        public event Action CareerStateChanged;
        public event Action<MissionDefinition> MissionCompleted;

        public CareerCatalog Catalog => _catalog;
        public ISaveService Save => _save;

        public void Initialize()
        {
            _save = ServiceLocator.TryGet<ISaveService>(out var save) ? save : null;
            _gameStateMachine?.SetState(GameState.OpenWorld);
            _missionService?.RefreshRotatingMissions();
        }

        void Awake() => Initialize();

        public CareerChapterDefinition[] GetChapters() => _catalog != null ? _catalog.Chapters : Array.Empty<CareerChapterDefinition>();

        public bool IsChapterUnlocked(CareerChapterDefinition chapter) =>
            _progressionService != null && _progressionService.IsChapterUnlocked(chapter);

        public MissionStatus GetMissionStatus(MissionDefinition mission) =>
            _missionService != null ? _missionService.GetMissionStatus(mission) : MissionStatus.Locked;

        public void StartCareerRace(RaceDefinition race, Transform playerOverride = null)
        {
            if (race == null || _raceFlow == null)
            {
                return;
            }

            var player = playerOverride != null ? playerOverride : _careerRaceSpawnPoint;
            if (player == null)
            {
                return;
            }

            _raceFlow.RequestRaceStart(race, player, _careerGridSlots);
        }

        public void CompleteMission(MissionDefinition mission)
        {
            _missionService?.CompleteMission(mission);
            MissionCompleted?.Invoke(mission);
            CareerStateChanged?.Invoke();
        }

        public void OnBossDefeated(BossRaceDefinition boss, RaceResultsData results)
        {
            _progressionService?.OnBossDefeated(boss, results);
            CareerStateChanged?.Invoke();
        }
    }
}
