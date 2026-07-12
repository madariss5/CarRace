using CarXStreet.Core.Interfaces;
using CarXStreet.Traffic.AI;
using CarXStreet.Traffic.Data;
using CarXStreet.Traffic.Lanes;
using CarXStreet.Traffic.ScriptableObjects;
using CarXStreet.Utilities.Constants;
using UnityEngine;

namespace CarXStreet.Traffic.Vehicles
{
    /// <summary>
    /// Traffic vehicle facade: pooling lifecycle, definition binding, and AI brain delegation.
    /// </summary>
    [DisallowMultipleComponent]
    [RequireComponent(typeof(Rigidbody))]
    [RequireComponent(typeof(TrafficDrivingBrain))]
    [RequireComponent(typeof(TrafficSensorSuite))]
    public class TrafficVehicleController : MonoBehaviour, IPoolable
    {
        [SerializeField] TrafficVehicleDefinition _defaultDefinition;

        Rigidbody _rigidbody;
        TrafficDrivingBrain _brain;
        TrafficVehicleDefinition _activeDefinition;
        TrafficSettings _settings;
        bool _isEmergency;

        public TrafficVehicleType VehicleType => _activeDefinition != null
            ? _activeDefinition.VehicleType
            : TrafficVehicleType.Car;

        public bool IsEmergency => _isEmergency;
        public TrafficDrivingBrain Brain => _brain;
        public TrafficVehicleDefinition Definition => _activeDefinition;

        protected virtual void Awake()
        {
            _rigidbody = GetComponent<Rigidbody>();
            _brain = GetComponent<TrafficDrivingBrain>();
            GetComponent<TrafficSensorSuite>();
            GetComponent<TrafficVehicleLights>();
        }

        public virtual void Initialize(
            TrafficLane lane,
            TrafficSettings settings,
            TrafficVehicleDefinition definition,
            bool emergency = false,
            Transform playerTransform = null)
        {
            _settings = settings;
            _activeDefinition = definition != null ? definition : _defaultDefinition;
            _isEmergency = emergency || _activeDefinition != null && _activeDefinition.IgnoresTrafficLights;

            gameObject.tag = GameTags.TrafficVehicle;
            gameObject.layer = LayerMask.NameToLayer(GameLayers.Traffic);

            _brain.Configure(settings, _activeDefinition, _isEmergency);
            _brain.SetPlayerTransform(playerTransform);
            _brain.BeginDriving(lane);
        }

        public void OnSpawnedFromPool()
        {
            gameObject.SetActive(true);
            _rigidbody.isKinematic = false;
        }

        public virtual void OnReturnedToPool()
        {
            _brain.StopDriving();
            _rigidbody.linearVelocity = Vector3.zero;
            _rigidbody.angularVelocity = Vector3.zero;
            gameObject.SetActive(false);
        }
    }
}
