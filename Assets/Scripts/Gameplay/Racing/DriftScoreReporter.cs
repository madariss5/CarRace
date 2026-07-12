using CarXStreet.Cars.Interfaces;
using UnityEngine;

namespace CarXStreet.Gameplay.Racing
{
    /// <summary>
    /// Estimates drift score from live skid telemetry for drift races and challenges.
    /// </summary>
    public sealed class DriftScoreReporter : MonoBehaviour
    {
        [SerializeField] MonoBehaviour _vehicleComponent;
        [SerializeField] float _scorePerKmhPerSecond = 2.5f;

        IVehicleController _vehicle;

        public void BindVehicle(MonoBehaviour vehicle)
        {
            _vehicleComponent = vehicle;
            _vehicle = vehicle as IVehicleController ?? vehicle.GetComponent<IVehicleController>();
        }

        public float ConsumeDriftDelta()
        {
            if (_vehicle == null)
            {
                return 0f;
            }

            var telemetry = _vehicle.Telemetry;
            if (!telemetry.IsSkidding)
            {
                return 0f;
            }

            return telemetry.SpeedKmh * Time.deltaTime * _scorePerKmhPerSecond;
        }
    }
}
