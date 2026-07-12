using CarXStreet.Cars.ScriptableObjects;
using UnityEngine;

namespace CarXStreet.Gameplay.Garage
{
    /// <summary>
    /// Loads catalog entries and exposes lookup helpers for the garage.
    /// </summary>
    [CreateAssetMenu(fileName = "CarCatalogService", menuName = "CarXStreet/Garage/Car Catalog Service")]
    public sealed class CarCatalogService : ScriptableObject
    {
        [SerializeField] CarCatalog _catalog;

        public CarCatalog Catalog => _catalog;

        public CarCatalogEntry GetEntry(string carId) => _catalog != null ? _catalog.GetById(carId) : null;

        public CarCatalogEntry[] GetAllEntries() =>
            _catalog != null && _catalog.Entries != null ? _catalog.Entries : System.Array.Empty<CarCatalogEntry>();
    }
}
