using CarXStreet.Cars.Interfaces;
using UnityEngine;

namespace CarXStreet.AI.Police
{
    /// <summary>
    /// Pursuit AI for police units chasing the player vehicle.
    /// </summary>
    public sealed class PoliceChaseAI : MonoBehaviour
    {
        [SerializeField] MonoBehaviour _vehicleComponent;
        [SerializeField] Driving.LaneFollowAgent _laneAgent;
        [SerializeField] Transform _target;
        [SerializeField] float _catchDistance = 6f;
        [SerializeField] float _aggression = 1.2f;

        IVehicleController _vehicle;

        void Awake()
        {
            _vehicle = _vehicleComponent as IVehicleController ?? GetComponent<IVehicleController>();
        }

        void Update()
        {
            if (_vehicle == null || _target == null)
            {
                return;
            }

            var toTarget = _target.position - transform.position;
            toTarget.y = 0f;
            var local = transform.InverseTransformDirection(toTarget.normalized);
            var input = _laneAgent != null
                ? _laneAgent.BuildInput(transform)
                : new Cars.Data.DrivingInputState();

            input.Steer = Mathf.Clamp(local.x * 2f, -1f, 1f);
            input.Throttle = Mathf.Clamp01(_aggression);
            input.Handbrake = false;
            _vehicle.ApplyInput(in input);

            if (toTarget.magnitude <= _catchDistance)
            {
                // Pursuit success handled by WantedSystem via events/dispatch.
            }
        }

        public void SetTarget(Transform target) => _target = target;
    }
}
