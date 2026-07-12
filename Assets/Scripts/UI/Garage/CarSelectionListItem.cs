using CarXStreet.Cars.ScriptableObjects;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace CarXStreet.UI.Garage
{
    /// <summary>
    /// Simple horizontal car list item for garage selection UI.
    /// </summary>
    [DisallowMultipleComponent]
    public sealed class CarSelectionListItem : MonoBehaviour
    {
        [SerializeField] TextMeshProUGUI _nameText;
        [SerializeField] TextMeshProUGUI _priceText;
        [SerializeField] Image _lockIcon;
        [SerializeField] Button _button;

        CarCatalogEntry _entry;
        System.Action<CarCatalogEntry> _onClick;

        public void Bind(CarCatalogEntry entry, bool owned, System.Action<CarCatalogEntry> onClick)
        {
            _entry = entry;
            _onClick = onClick;

            if (_nameText != null)
            {
                _nameText.text = entry != null ? entry.DisplayName : "-";
            }

            if (_priceText != null)
            {
                _priceText.text = owned ? "OWNED" : $"${entry?.Price ?? 0:N0}";
            }

            if (_lockIcon != null)
            {
                _lockIcon.enabled = !owned;
            }

            if (_button != null)
            {
                _button.onClick.RemoveAllListeners();
                _button.onClick.AddListener(() => _onClick?.Invoke(_entry));
            }
        }
    }
}
