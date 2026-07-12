using CarXStreet.Cars.ScriptableObjects;
using CarXStreet.Core.Data;
using CarXStreet.Gameplay.Garage;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace CarXStreet.UI.Garage
{
    /// <summary>
    /// Main garage UI binder. Wires buttons and labels to <see cref="GarageController"/>.
    /// </summary>
    [DisallowMultipleComponent]
    public sealed class GarageUIView : MonoBehaviour
    {
        [Header("Controller")]
        [SerializeField] GarageController _garageController;
        [SerializeField] GaragePreviewController _previewController;

        [Header("Car Selection")]
        [SerializeField] TextMeshProUGUI _carNameText;
        [SerializeField] TextMeshProUGUI _carDescriptionText;
        [SerializeField] TextMeshProUGUI _carStatusText;
        [SerializeField] TextMeshProUGUI _currencyText;
        [SerializeField] Button _previousCarButton;
        [SerializeField] Button _nextCarButton;
        [SerializeField] Button _purchaseButton;
        [SerializeField] Button _equipButton;

        [Header("Customization")]
        [SerializeField] Slider _suspensionSlider;
        [SerializeField] Button _paintNextButton;
        [SerializeField] Button _rimNextButton;
        [SerializeField] Button _engineUpgradeButton;
        [SerializeField] Button _nitroUpgradeButton;
        [SerializeField] Button _brakeUpgradeButton;
        [SerializeField] TextMeshProUGUI _engineLevelText;
        [SerializeField] TextMeshProUGUI _nitroLevelText;
        [SerializeField] TextMeshProUGUI _brakeLevelText;

        [Header("Navigation")]
        [SerializeField] Button _openWorldButton;
        [SerializeField] Button _mainMenuButton;

        [Header("Preview Rotate")]
        [SerializeField] GarageRotateInput _rotateInput;

        void OnEnable()
        {
            BindButtons();
            if (_garageController != null)
            {
                _garageController.CarSelected += OnCarSelected;
                _garageController.CustomizationChanged += OnCustomizationChanged;
                _garageController.CurrencyChanged += OnCurrencyChanged;
                _garageController.OwnershipChanged += OnOwnershipChanged;
            }

            RefreshAll();
        }

        void OnDisable()
        {
            if (_garageController != null)
            {
                _garageController.CarSelected -= OnCarSelected;
                _garageController.CustomizationChanged -= OnCustomizationChanged;
                _garageController.CurrencyChanged -= OnCurrencyChanged;
                _garageController.OwnershipChanged -= OnOwnershipChanged;
            }
        }

        void BindButtons()
        {
            if (_previousCarButton != null)
            {
                _previousCarButton.onClick.RemoveAllListeners();
                _previousCarButton.onClick.AddListener(() => _garageController?.SelectPreviousCar());
            }

            if (_nextCarButton != null)
            {
                _nextCarButton.onClick.RemoveAllListeners();
                _nextCarButton.onClick.AddListener(() => _garageController?.SelectNextCar());
            }

            Bind(_purchaseButton, OnPurchaseClicked);
            if (_equipButton != null)
            {
                _equipButton.onClick.RemoveAllListeners();
                _equipButton.onClick.AddListener(() => _garageController?.EquipSelectedCar());
            }

            Bind(_paintNextButton, OnPaintNext);
            Bind(_rimNextButton, OnRimNext);
            Bind(_engineUpgradeButton, () => TryUpgrade(UpgradeKind.Engine));
            Bind(_nitroUpgradeButton, () => TryUpgrade(UpgradeKind.Nitro));
            Bind(_brakeUpgradeButton, () => TryUpgrade(UpgradeKind.Brake));

            if (_openWorldButton != null)
            {
                _openWorldButton.onClick.RemoveAllListeners();
                _openWorldButton.onClick.AddListener(() => _garageController?.ExitToOpenWorld());
            }

            if (_mainMenuButton != null)
            {
                _mainMenuButton.onClick.RemoveAllListeners();
                _mainMenuButton.onClick.AddListener(() => _garageController?.ExitToMainMenu());
            }

            if (_suspensionSlider != null)
            {
                _suspensionSlider.onValueChanged.RemoveListener(OnSuspensionChanged);
                _suspensionSlider.onValueChanged.AddListener(OnSuspensionChanged);
            }
        }

        void OnPurchaseClicked()
        {
            if (_garageController == null)
            {
                return;
            }

            if (_garageController.TryPurchaseSelectedCar(out var error))
            {
                RefreshCarStatus();
            }
            else if (!string.IsNullOrEmpty(error))
            {
                SetStatus(error);
            }
        }

        void OnPaintNext()
        {
            var entry = _garageController?.SelectedEntry;
            var custom = _garageController?.WorkingCustomization;
            if (entry == null || custom == null)
            {
                return;
            }

            var count = entry.PaintColors?.Length ?? 1;
            var next = (custom.PaintColorIndex + 1) % count;
            _garageController.SetPaintColorIndex(next);
        }

        void OnRimNext()
        {
            var entry = _garageController?.SelectedEntry;
            var custom = _garageController?.WorkingCustomization;
            if (entry == null || custom == null)
            {
                return;
            }

            var count = Mathf.Max(1, entry.RimOptions?.Length ?? 1);
            var next = (custom.RimIndex + 1) % count;
            _garageController.SetRimIndex(next);
        }

        void OnSuspensionChanged(float value) => _garageController?.SetSuspensionHeight(value);

        enum UpgradeKind { Engine, Nitro, Brake }

        void TryUpgrade(UpgradeKind kind)
        {
            string error;
            var ok = kind switch
            {
                UpgradeKind.Nitro => _garageController.TryUpgradeNitro(out error),
                UpgradeKind.Brake => _garageController.TryUpgradeBrake(out error),
                _ => _garageController.TryUpgradeEngine(out error)
            };

            if (!ok && !string.IsNullOrEmpty(error))
            {
                SetStatus(error);
            }

            RefreshUpgradeLabels();
        }

        void OnCarSelected(CarCatalogEntry _) => RefreshAll();
        void OnCustomizationChanged(CarCustomizationSaveData _) => RefreshUpgradeLabels();
        void OnCurrencyChanged(int _) => RefreshCurrency();
        void OnOwnershipChanged(CarCatalogEntry _, bool __) => RefreshCarStatus();

        void RefreshAll()
        {
            RefreshCarInfo();
            RefreshCarStatus();
            RefreshCurrency();
            RefreshUpgradeLabels();
            RefreshSuspensionSlider();
        }

        void RefreshCarInfo()
        {
            var entry = _garageController?.SelectedEntry;
            if (_carNameText != null)
            {
                _carNameText.text = entry != null ? entry.DisplayName : "-";
            }

            if (_carDescriptionText != null)
            {
                _carDescriptionText.text = entry != null ? entry.Description : string.Empty;
            }
        }

        void RefreshCarStatus()
        {
            var entry = _garageController?.SelectedEntry;
            if (entry == null)
            {
                SetStatus("No car");
                return;
            }

            if (_garageController.IsOwned(entry))
            {
                SetStatus("OWNED");
                if (_purchaseButton != null) _purchaseButton.interactable = false;
                if (_equipButton != null) _equipButton.interactable = true;
            }
            else
            {
                SetStatus($"LOCKED — ${entry.Price:N0}");
                if (_purchaseButton != null) _purchaseButton.interactable = true;
                if (_equipButton != null) _equipButton.interactable = false;
            }
        }

        void RefreshCurrency()
        {
            if (_currencyText != null && _garageController != null)
            {
                var amount = _garageController.WorkingCustomization != null
                    ? FindCurrency()
                    : 0;
                _currencyText.text = $"${amount:N0}";
            }
        }

        int FindCurrency()
        {
            if (Core.DI.ServiceLocator.TryGet<Core.Interfaces.ISaveService>(out var save))
            {
                return save.Data.Currency;
            }

            return 0;
        }

        void RefreshUpgradeLabels()
        {
            var custom = _garageController?.WorkingCustomization;
            if (custom == null)
            {
                return;
            }

            if (_engineLevelText != null) _engineLevelText.text = $"Engine Lv {custom.EngineUpgradeLevel}";
            if (_nitroLevelText != null) _nitroLevelText.text = $"Nitro Lv {custom.NitroUpgradeLevel}";
            if (_brakeLevelText != null) _brakeLevelText.text = $"Brake Lv {custom.BrakeUpgradeLevel}";
        }

        void RefreshSuspensionSlider()
        {
            if (_suspensionSlider == null)
            {
                return;
            }

            var custom = _garageController?.WorkingCustomization;
            if (custom == null)
            {
                return;
            }

            _suspensionSlider.SetValueWithoutNotify(custom.SuspensionHeight);
        }

        void SetStatus(string message)
        {
            if (_carStatusText != null)
            {
                _carStatusText.text = message;
            }
        }

        static void Bind(Button button, UnityEngine.Events.UnityAction action)
        {
            if (button == null || action == null)
            {
                return;
            }

            button.onClick.RemoveAllListeners();
            button.onClick.AddListener(action);
        }
    }
}
