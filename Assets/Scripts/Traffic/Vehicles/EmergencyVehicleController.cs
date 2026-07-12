using CarXStreet.Traffic.Data;
using CarXStreet.Traffic.Lanes;
using CarXStreet.Traffic.ScriptableObjects;
using UnityEngine;

namespace CarXStreet.Traffic.Vehicles
{
    /// <summary>
    /// Emergency vehicle with siren audio and traffic priority behavior.
    /// </summary>
    public class EmergencyVehicleController : TrafficVehicleController
    {
        [SerializeField] AudioSource _sirenSource;

        public void ActivateSiren(bool enabled)
        {
            if (_sirenSource == null)
            {
                return;
            }

            if (enabled && !_sirenSource.isPlaying)
            {
                _sirenSource.Play();
            }
            else if (!enabled && _sirenSource.isPlaying)
            {
                _sirenSource.Stop();
            }
        }

        public override void Initialize(
            TrafficLane lane,
            TrafficSettings settings,
            TrafficVehicleDefinition definition,
            bool emergency = false,
            Transform playerTransform = null)
        {
            base.Initialize(lane, settings, definition, true, playerTransform);
            ActivateSiren(true);
        }

        public override void OnReturnedToPool()
        {
            ActivateSiren(false);
            base.OnReturnedToPool();
        }
    }
}
