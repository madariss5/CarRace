using CarXStreet.Gameplay.Career;
using CarXStreet.Racing.ScriptableObjects;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace CarXStreet.UI.Career
{
    /// <summary>
    /// Race picker for career chapters and clubs.
    /// </summary>
    public sealed class RaceSelectionUIView : MonoBehaviour
    {
        [SerializeField] CareerController _careerController;
        [SerializeField] Transform _listRoot;
        [SerializeField] GameObject _itemPrefab;
        [SerializeField] Button _closeButton;

        void OnEnable()
        {
            if (_closeButton != null)
            {
                _closeButton.onClick.AddListener(() => gameObject.SetActive(false));
            }

            Refresh();
        }

        void OnDisable() => _closeButton?.onClick.RemoveAllListeners();

        void Refresh()
        {
            if (_careerController == null || _listRoot == null || _itemPrefab == null)
            {
                return;
            }

            for (var i = _listRoot.childCount - 1; i >= 0; i--)
            {
                Destroy(_listRoot.GetChild(i).gameObject);
            }

            foreach (var chapter in _careerController.GetChapters())
            {
                if (chapter?.Races == null || !_careerController.IsChapterUnlocked(chapter))
                {
                    continue;
                }

                foreach (var race in chapter.Races)
                {
                    CreateRaceItem(race);
                }
            }
        }

        void CreateRaceItem(RaceDefinition race)
        {
            var item = Instantiate(_itemPrefab, _listRoot);
            var label = item.GetComponentInChildren<TextMeshProUGUI>();
            if (label != null)
            {
                label.text = $"{race.DisplayName} ({race.RaceType})";
            }

            var button = item.GetComponentInChildren<Button>();
            if (button != null)
            {
                button.onClick.AddListener(() => _careerController.StartCareerRace(race));
            }
        }
    }
}
