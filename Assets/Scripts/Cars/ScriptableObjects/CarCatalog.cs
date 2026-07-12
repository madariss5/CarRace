using UnityEngine;

namespace CarXStreet.Cars.ScriptableObjects
{
    /// <summary>
    /// Master list of cars available in the garage.
    /// </summary>
    [CreateAssetMenu(fileName = "CarCatalog", menuName = "CarXStreet/Garage/Car Catalog")]
    public sealed class CarCatalog : ScriptableObject
    {
        [SerializeField] CarCatalogEntry[] _entries;

        public CarCatalogEntry[] Entries => _entries;

        public CarCatalogEntry GetById(string carId)
        {
            if (_entries == null || string.IsNullOrEmpty(carId))
            {
                return null;
            }

            foreach (var entry in _entries)
            {
                if (entry != null && entry.CarId == carId)
                {
                    return entry;
                }
            }

            return null;
        }
    }
}
