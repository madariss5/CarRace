using System;
using CarXStreet.Cars.ScriptableObjects;
using CarXStreet.Core.DI;
using CarXStreet.Core.Interfaces;
using CarXStreet.Managers;
using CarXStreet.Core.Data;
using UnityEngine;

namespace CarXStreet.Gameplay.Garage
{
    /// <summary>
    /// Central garage orchestrator: selection, purchase, customization, preview, and persistence.
    /// </summary>
    public sealed class GarageController : MonoBehaviour, IInitializable
    {
        [Header("Data")]
        [SerializeField] CarCatalogService _catalogService;

        [Header("Scene")]
        [SerializeField] GaragePreviewController _previewController;
        [SerializeField] GameStateMachine _gameStateMachine;

        [Header("Options")]
        [SerializeField] bool _autoSelectSavedCarOnStart = true;

        ISaveService _saveService;
        CarCatalogEntry _selectedEntry;
        CarCustomizationSaveData _workingCustomization;
        int _selectedCarIndex;

        public event Action<CarCatalogEntry> CarSelected;
        public event Action<CarCatalogEntry, bool> OwnershipChanged;
        public event Action<CarCustomizationSaveData> CustomizationChanged;
        public event Action<int> CurrencyChanged;

        public CarCatalogEntry SelectedEntry => _selectedEntry;
        public CarCustomizationSaveData WorkingCustomization => _workingCustomization;
        public CarCatalogEntry[] AllCars => _catalogService != null ? _catalogService.GetAllEntries() : Array.Empty<CarCatalogEntry>();

        public void Initialize()
        {
            _saveService = ServiceLocator.TryGet<ISaveService>(out var save) ? save : null;
            _gameStateMachine?.SetState(GameState.Garage);

            if (_autoSelectSavedCarOnStart && _saveService != null)
            {
                SelectCarById(_saveService.GetSelectedCarId());
            }
            else if (AllCars.Length > 0)
            {
                SelectCar(0);
            }

            CurrencyChanged?.Invoke(_saveService?.Data.Currency ?? 0);
        }

        void Awake() => Initialize();

        public bool IsOwned(CarCatalogEntry entry)
        {
            if (entry == null)
            {
                return false;
            }

            if (entry.UnlockedByDefault)
            {
                return true;
            }

            return _saveService != null && _saveService.OwnsCar(entry.CarId);
        }

        public bool IsLocked(CarCatalogEntry entry) => !IsOwned(entry);

        public void SelectCar(int index)
        {
            var cars = AllCars;
            if (cars.Length == 0)
            {
                return;
            }

            _selectedCarIndex = Mathf.Clamp(index, 0, cars.Length - 1);
            SelectCar(cars[_selectedCarIndex]);
        }

        public void SelectCarById(string carId)
        {
            var cars = AllCars;
            for (var i = 0; i < cars.Length; i++)
            {
                if (cars[i] != null && cars[i].CarId == carId)
                {
                    SelectCar(i);
                    return;
                }
            }

            if (cars.Length > 0)
            {
                SelectCar(0);
            }
        }

        public void SelectNextCar()
        {
            var count = AllCars.Length;
            if (count == 0) return;
            SelectCar((_selectedCarIndex + 1) % count);
        }

        public void SelectPreviousCar()
        {
            var count = AllCars.Length;
            if (count == 0) return;
            SelectCar((_selectedCarIndex - 1 + count) % count);
        }

        void SelectCar(CarCatalogEntry entry)
        {
            _selectedEntry = entry;
            if (entry == null)
            {
                return;
            }

            _workingCustomization = _saveService != null
                ? _saveService.GetOrCreateCustomization(entry.CarId)
                : new CarCustomizationSaveData { CarId = entry.CarId };

            _previewController?.ShowCar(entry, _workingCustomization);
            CarSelected?.Invoke(entry);
            CustomizationChanged?.Invoke(_workingCustomization);
        }

        public bool TryPurchaseSelectedCar(out string error)
        {
            error = string.Empty;
            if (_selectedEntry == null)
            {
                error = "No car selected.";
                return false;
            }

            if (IsOwned(_selectedEntry))
            {
                error = "Already owned.";
                return false;
            }

            if (_saveService == null)
            {
                error = "Save service unavailable.";
                return false;
            }

            if (!_saveService.TryPurchaseCar(_selectedEntry.CarId, _selectedEntry.Price, out error))
            {
                return false;
            }

            OwnershipChanged?.Invoke(_selectedEntry, true);
            CurrencyChanged?.Invoke(_saveService.Data.Currency);
            _saveService.Save();
            return true;
        }

        public void EquipSelectedCar()
        {
            if (_selectedEntry == null || _saveService == null || IsLocked(_selectedEntry))
            {
                return;
            }

            _saveService.SetSelectedCar(_selectedEntry.CarId);
            PersistCustomization();
        }

        public void SetPaintColorIndex(int index)
        {
            if (_workingCustomization == null || _selectedEntry == null)
            {
                return;
            }

            var max = _selectedEntry.PaintColors?.Length ?? 1;
            _workingCustomization.PaintColorIndex = Mathf.Clamp(index, 0, max - 1);
            ApplyWorkingCustomization();
        }

        public void SetRimIndex(int index)
        {
            if (_workingCustomization == null || _selectedEntry == null)
            {
                return;
            }

            var max = _selectedEntry.RimOptions?.Length ?? 1;
            _workingCustomization.RimIndex = Mathf.Clamp(index, 0, Mathf.Max(0, max - 1));
            ApplyWorkingCustomization();
        }

        public void SetSuspensionHeight(float normalized)
        {
            if (_workingCustomization == null)
            {
                return;
            }

            _workingCustomization.SuspensionHeight = Mathf.Clamp(normalized, -1f, 1f);
            ApplyWorkingCustomization();
        }

        public bool TryUpgradeEngine(out string error) => TryUpgrade(UpgradeType.Engine, out error);
        public bool TryUpgradeNitro(out string error) => TryUpgrade(UpgradeType.Nitro, out error);
        public bool TryUpgradeBrake(out string error) => TryUpgrade(UpgradeType.Brake, out error);

        enum UpgradeType { Engine, Nitro, Brake }

        bool TryUpgrade(UpgradeType type, out string error)
        {
            error = string.Empty;
            if (_selectedEntry == null || _workingCustomization == null || _saveService == null)
            {
                error = "Garage not ready.";
                return false;
            }

            if (IsLocked(_selectedEntry))
            {
                error = "Car not owned.";
                return false;
            }

            var track = type switch
            {
                UpgradeType.Engine => _selectedEntry.EngineUpgrades,
                UpgradeType.Nitro => _selectedEntry.NitroUpgrades,
                UpgradeType.Brake => _selectedEntry.BrakeUpgrades,
                _ => default
            };

            ref var level = ref GetUpgradeLevelRef(type);
            if (track.MaxLevel <= 0)
            {
                error = "Upgrade unavailable.";
                return false;
            }

            if (level >= track.MaxLevel)
            {
                error = "Max level reached.";
                return false;
            }

            var cost = track.GetUpgradeCost(level + 1);
            if (!_saveService.CanAfford(cost))
            {
                error = "Not enough currency.";
                return false;
            }

            _saveService.Data.Currency -= cost;
            level++;
            ApplyWorkingCustomization();
            CurrencyChanged?.Invoke(_saveService.Data.Currency);
            _saveService.Save();
            return true;
        }

        ref int GetUpgradeLevelRef(UpgradeType type)
        {
            switch (type)
            {
                case UpgradeType.Nitro: return ref _workingCustomization.NitroUpgradeLevel;
                case UpgradeType.Brake: return ref _workingCustomization.BrakeUpgradeLevel;
                default: return ref _workingCustomization.EngineUpgradeLevel;
            }
        }

        void ApplyWorkingCustomization()
        {
            if (_selectedEntry == null || _workingCustomization == null)
            {
                return;
            }

            _previewController?.ShowCar(_selectedEntry, _workingCustomization);
            CustomizationChanged?.Invoke(_workingCustomization);
            PersistCustomization();
        }

        void PersistCustomization()
        {
            _saveService?.Save();
        }

        public void ExitToOpenWorld()
        {
            EquipSelectedCar();
            if (ServiceLocator.TryGet<ISceneFlowService>(out var flow))
            {
                flow.LoadOpenWorld();
            }
        }

        public void ExitToMainMenu()
        {
            EquipSelectedCar();
            if (ServiceLocator.TryGet<ISceneFlowService>(out var flow))
            {
                flow.LoadMainMenu();
            }
        }
    }
}
