using CarXStreet.Cars.Interfaces;
using CarXStreet.Core.DI;
using UnityEngine;

namespace CarXStreet.Police
{
    /// <summary>
    /// Listens to player vehicle telemetry/collisions and reports offenses to WantedSystem.
    /// </summary>
    public sealed class OffenseDetector : MonoBehaviour
    {
        [SerializeField] MonoBehaviour _vehicleComponent;
        [SerializeField] WantedSystem _wantedSystem;

        IVehicleController _vehicle;

        void Awake()
        {
            _vehicle = _vehicleComponent as IVehicleController ?? GetComponent<IVehicleController>();
            _wantedSystem ??= FindFirstObjectByType<WantedSystem>();
        }

        /// <summary>
        /// Binds the tracked vehicle and wanted system after player spawn.
        /// </summary>
        public void Configure(MonoBehaviour vehicleComponent, WantedSystem wantedSystem)
        {
            _vehicleComponent = vehicleComponent;
            _wantedSystem = wantedSystem;
            _vehicle = vehicleComponent as IVehicleController ?? vehicleComponent.GetComponent<IVehicleController>();
        }

        void Update()
        {
            if (_vehicle == null || _wantedSystem == null)
            {
                return;
            }

            _wantedSystem.ReportSpeeding(_vehicle.Telemetry.SpeedKmh);
        }

        void OnCollisionEnter(Collision collision)
        {
            if (_wantedSystem != null)
            {
                _wantedSystem.ReportCollision(collision.impulse.magnitude);
            }
        }
    }
}
