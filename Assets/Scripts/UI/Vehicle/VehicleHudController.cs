using CarXStreet.Cars.Interfaces;
using CarXStreet.Cars.Physics;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace CarXStreet.UI.Vehicle
{
    /// <summary>
    /// Binds vehicle telemetry to HUD widgets. Assign motor/controller in Inspector.
    /// </summary>
    [DisallowMultipleComponent]
    public sealed class VehicleHudController : MonoBehaviour
    {
        [Header("Vehicle Source")]
        [SerializeField] MonoBehaviour _vehicleSource;
        [SerializeField] WheelColliderVehicleMotor _motorFallback;

        [Header("Widgets")]
        [SerializeField] SpeedometerDisplay _speedometer;
        [SerializeField] RpmGaugeDisplay _rpmGauge;
        [SerializeField] GearDisplay _gearDisplay;
        [SerializeField] Image _nitroFillBar;

        IVehicleController _vehicle;

        void Awake()
        {
            _vehicle = _vehicleSource as IVehicleController ?? _motorFallback;
        }

        void Update()
        {
            if (_vehicle == null)
            {
                return;
            }

            var telemetry = _vehicle.Telemetry;
            _speedometer?.SetSpeed(telemetry.SpeedKmh);
            _rpmGauge?.SetRpm(telemetry.EngineRpm, telemetry.NitroActive);
            _gearDisplay?.SetGear(telemetry.GearDisplay, telemetry.IsReversing);

            if (_nitroFillBar != null)
            {
                _nitroFillBar.fillAmount = telemetry.NitroFill;
            }
        }

        public void BindVehicle(IVehicleController vehicle) => _vehicle = vehicle;
    }
}
