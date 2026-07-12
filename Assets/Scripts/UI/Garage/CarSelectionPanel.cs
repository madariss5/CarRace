using CarXStreet.Cars.ScriptableObjects;
using CarXStreet.Gameplay.Garage;
using UnityEngine;

namespace CarXStreet.UI.Garage
{
    /// <summary>
    /// Builds a scrollable car list from the active catalog.
    /// </summary>
    [DisallowMultipleComponent]
    public sealed class CarSelectionPanel : MonoBehaviour
    {
        [SerializeField] GarageController _garageController;
        [SerializeField] Transform _listRoot;
        [SerializeField] CarSelectionListItem _itemPrefab;

        void Start() => RebuildList();

        public void RebuildList()
        {
            if (_listRoot == null || _itemPrefab == null || _garageController == null)
            {
                return;
            }

            for (var i = _listRoot.childCount - 1; i >= 0; i--)
            {
                Destroy(_listRoot.GetChild(i).gameObject);
            }

            var cars = _garageController.AllCars;
            for (var i = 0; i < cars.Length; i++)
            {
                var entry = cars[i];
                if (entry == null)
                {
                    continue;
                }

                var item = Instantiate(_itemPrefab, _listRoot);
                var owned = _garageController.IsOwned(entry);
                item.Bind(entry, owned, OnCarClicked);
            }
        }

        void OnCarClicked(CarCatalogEntry entry)
        {
            if (entry == null)
            {
                return;
            }

            _garageController.SelectCarById(entry.CarId);
        }
    }
}
