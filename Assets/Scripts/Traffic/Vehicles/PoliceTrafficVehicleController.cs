using CarXStreet.Traffic.Data;
using CarXStreet.Traffic.Lanes;
using CarXStreet.Traffic.ScriptableObjects;
using UnityEngine;

namespace CarXStreet.Traffic.Vehicles
{
    /// <summary>
    /// Police traffic unit — emergency priority with pursuit-ready tuning.
    /// </summary>
    public sealed class PoliceTrafficVehicleController : EmergencyVehicleController
    {
        public override void Initialize(
            TrafficLane lane,
            TrafficSettings settings,
            TrafficVehicleDefinition definition,
            bool emergency = false,
            Transform playerTransform = null)
        {
            var policeDefinition = definition;
            if (policeDefinition == null && settings?.SpawnTable != null)
            {
                policeDefinition = settings.SpawnTable.FindByType(TrafficVehicleType.Police);
            }

            base.Initialize(lane, settings, policeDefinition, true, playerTransform);
        }
    }
}
