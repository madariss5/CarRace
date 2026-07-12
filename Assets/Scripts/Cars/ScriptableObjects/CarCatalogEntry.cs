using UnityEngine;

namespace CarXStreet.Cars.ScriptableObjects
{
    /// <summary>
    /// Catalog entry for garage car selection, purchase, and customization options.
    /// </summary>
    [CreateAssetMenu(fileName = "CarCatalogEntry", menuName = "CarXStreet/Garage/Car Catalog Entry")]
    public sealed class CarCatalogEntry : ScriptableObject
    {
        [Header("Identity")]
        [SerializeField] string _carId = "sport_01";
        [SerializeField] string _displayName = "Sport 01";
        [TextArea] [SerializeField] string _description;

        [Header("Economy")]
        [SerializeField] int _price = 25000;
        [SerializeField] bool _unlockedByDefault = true;

        [Header("Prefab")]
        [SerializeField] GameObject _previewPrefab;
        [SerializeField] CarDefinition _baseDefinition;

        [Header("Paint")]
        [SerializeField] Color[] _paintColors =
        {
            new(0.85f, 0.1f, 0.1f),
            new(0.1f, 0.35f, 0.9f),
            new(0.15f, 0.15f, 0.15f),
            new(0.95f, 0.95f, 0.95f),
            new(0.2f, 0.75f, 0.35f),
            new(1f, 0.75f, 0.1f)
        };

        [Header("Rims")]
        [SerializeField] RimOption[] _rimOptions;

        [Header("Suspension")]
        [SerializeField, Range(0.05f, 0.35f)] float _suspensionMinOffset = 0.05f;
        [SerializeField, Range(0.05f, 0.35f)] float _suspensionMaxOffset = 0.22f;

        [Header("Upgrades")]
        [SerializeField] UpgradeTrack _engineUpgrades;
        [SerializeField] UpgradeTrack _nitroUpgrades;
        [SerializeField] UpgradeTrack _brakeUpgrades;

        public string CarId => _carId;
        public string DisplayName => _displayName;
        public string Description => _description;
        public int Price => _price;
        public bool UnlockedByDefault => _unlockedByDefault;
        public GameObject PreviewPrefab => _previewPrefab;
        public CarDefinition BaseDefinition => _baseDefinition;
        public Color[] PaintColors => _paintColors;
        public RimOption[] RimOptions => _rimOptions;
        public float SuspensionMinOffset => _suspensionMinOffset;
        public float SuspensionMaxOffset => _suspensionMaxOffset;
        public UpgradeTrack EngineUpgrades => _engineUpgrades.MaxLevel <= 0
            ? UpgradeTrack.CreateDefault("Engine")
            : _engineUpgrades;
        public UpgradeTrack NitroUpgrades => _nitroUpgrades.MaxLevel <= 0
            ? UpgradeTrack.CreateDefault("Nitro")
            : _nitroUpgrades;
        public UpgradeTrack BrakeUpgrades => _brakeUpgrades.MaxLevel <= 0
            ? UpgradeTrack.CreateDefault("Brake")
            : _brakeUpgrades;

        public Color GetPaintColor(int index)
        {
            if (_paintColors == null || _paintColors.Length == 0)
            {
                return Color.white;
            }

            return _paintColors[Mathf.Clamp(index, 0, _paintColors.Length - 1)];
        }

        public RimOption GetRim(int index)
        {
            if (_rimOptions == null || _rimOptions.Length == 0)
            {
                return null;
            }

            return _rimOptions[Mathf.Clamp(index, 0, _rimOptions.Length - 1)];
        }
    }
}
