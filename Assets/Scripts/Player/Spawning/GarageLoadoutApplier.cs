using CarXStreet.Cars.ScriptableObjects;
using CarXStreet.Core.DI;
using CarXStreet.Core.Interfaces;
using CarXStreet.Gameplay.Garage;
using CarXStreet.Player;
using CarXStreet.Core.Data;
using UnityEngine;

namespace CarXStreet.Player.Spawning
{
    /// <summary>
    /// Applies saved garage loadout (selected car + customization) to a spawned player vehicle.
    /// </summary>
    public sealed class GarageLoadoutApplier : MonoBehaviour
    {
        [SerializeField] CarCatalogService _catalogService;

        public void ApplyToVehicle(GameObject vehicleInstance, string carId = null)
        {
            if (vehicleInstance == null || _catalogService == null)
            {
                return;
            }

            if (!ServiceLocator.TryGet<ISaveService>(out var save))
            {
                return;
            }

            carId ??= save.GetSelectedCarId();
            var entry = _catalogService.GetEntry(carId);
            if (entry == null)
            {
                return;
            }

            var customization = save.GetOrCreateCustomization(carId);
            var configurator = vehicleInstance.GetComponent<Cars.Customization.GarageVehicleConfigurator>();
            if (configurator == null)
            {
                configurator = vehicleInstance.AddComponent<Cars.Customization.GarageVehicleConfigurator>();
            }

            configurator.Apply(entry, customization);
        }
    }
}
