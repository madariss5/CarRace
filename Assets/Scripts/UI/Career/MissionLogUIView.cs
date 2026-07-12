using CarXStreet.Career.ScriptableObjects;
using CarXStreet.Career.Services;
using CarXStreet.Core.Data;
using CarXStreet.Gameplay.Career;
using TMPro;
using UnityEngine;

namespace CarXStreet.UI.Career
{
    /// <summary>
    /// Mission log for daily, weekly, and story missions.
    /// </summary>
    public sealed class MissionLogUIView : MonoBehaviour
    {
        [SerializeField] CareerController _careerController;
        [SerializeField] MissionService _missionService;
        [SerializeField] Transform _listRoot;
        [SerializeField] GameObject _itemPrefab;

        void OnEnable()
        {
            if (_missionService != null)
            {
                _missionService.MissionStateChanged += Refresh;
            }

            Refresh();
        }

        void OnDisable()
        {
            if (_missionService != null)
            {
                _missionService.MissionStateChanged -= Refresh;
            }
        }

        void Refresh()
        {
            if (_listRoot == null || _itemPrefab == null || _missionService == null)
            {
                return;
            }

            for (var i = _listRoot.childCount - 1; i >= 0; i--)
            {
                Destroy(_listRoot.GetChild(i).gameObject);
            }

            AddMissionGroup("Daily", _missionService.GetActiveDailyMissions());
            AddMissionGroup("Weekly", _missionService.GetActiveWeeklyMissions());
        }

        void AddMissionGroup(string header, System.Collections.Generic.IReadOnlyList<MissionDefinition> missions)
        {
            var headerGo = Instantiate(_itemPrefab, _listRoot);
            var headerLabel = headerGo.GetComponentInChildren<TextMeshProUGUI>();
            if (headerLabel != null)
            {
                headerLabel.text = $"-- {header} --";
            }

            foreach (var mission in missions)
            {
                if (mission == null)
                {
                    continue;
                }

                var item = Instantiate(_itemPrefab, _listRoot);
                var label = item.GetComponentInChildren<TextMeshProUGUI>();
                if (label != null)
                {
                    var status = _careerController != null
                        ? _careerController.GetMissionStatus(mission)
                        : MissionStatus.Locked;
                    label.text = $"{mission.DisplayName} [{status}]";
                }
            }
        }
    }
}
