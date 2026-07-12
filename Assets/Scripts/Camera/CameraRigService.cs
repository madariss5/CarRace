using CarXStreet.Core.Interfaces;
using UnityEngine;

namespace CarXStreet.Camera
{
    /// <summary>
    /// Registers and tracks the active player vehicle camera rig.
    /// </summary>
    public sealed class CameraRigService : MonoBehaviour, IGameService, IInitializable
    {
        [SerializeField] VehicleCameraRig _rig;
        [SerializeField] Transform _followTarget;

        public VehicleCameraRig Rig => _rig;

        public void Initialize()
        {
            if (_rig == null)
            {
                _rig = FindFirstObjectByType<VehicleCameraRig>();
            }

            if (_followTarget != null && _rig != null)
            {
                _rig.SetFollowTarget(_followTarget);
            }
        }

        public void SetFollowTarget(Transform target)
        {
            _followTarget = target;
            _rig?.SetFollowTarget(target);
        }
    }
}
