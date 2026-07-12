using CarXStreet.Career.ScriptableObjects;
using CarXStreet.Gameplay.Career;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace CarXStreet.UI.Career
{
    /// <summary>
    /// Career map listing chapters, reputation gates, and boss markers.
    /// </summary>
    public sealed class CareerMapUIView : MonoBehaviour
    {
        [SerializeField] CareerController _careerController;
        [SerializeField] Transform _chapterListRoot;
        [SerializeField] GameObject _chapterItemPrefab;
        [SerializeField] TextMeshProUGUI _reputationLabel;
        [SerializeField] TextMeshProUGUI _levelLabel;

        void OnEnable()
        {
            if (_careerController != null)
            {
                _careerController.CareerStateChanged += Refresh;
            }

            Refresh();
        }

        void OnDisable()
        {
            if (_careerController != null)
            {
                _careerController.CareerStateChanged -= Refresh;
            }
        }

        void Refresh()
        {
            if (_careerController?.Save?.Career == null)
            {
                return;
            }

            var career = _careerController.Save.Career;
            if (_reputationLabel != null)
            {
                _reputationLabel.text = $"Rep {career.Reputation}";
            }

            if (_levelLabel != null)
            {
                _levelLabel.text = $"Lv {career.PlayerLevel}";
            }

            if (_chapterListRoot == null || _chapterItemPrefab == null)
            {
                return;
            }

            for (var i = _chapterListRoot.childCount - 1; i >= 0; i--)
            {
                Destroy(_chapterListRoot.GetChild(i).gameObject);
            }

            foreach (var chapter in _careerController.GetChapters())
            {
                if (chapter == null)
                {
                    continue;
                }

                var item = Instantiate(_chapterItemPrefab, _chapterListRoot);
                var label = item.GetComponentInChildren<TextMeshProUGUI>();
                if (label != null)
                {
                    var unlocked = _careerController.IsChapterUnlocked(chapter);
                    label.text = unlocked ? chapter.DisplayName : $"{chapter.DisplayName} (Locked)";
                }
            }
        }
    }
}
