using CarXStreet.Camera.Data;
using CarXStreet.Core.Interfaces;
using Unity.Cinemachine;
using UnityEngine;

namespace CarXStreet.Camera
{
    /// <summary>
    /// Cinemachine 3 camera rig with Follow, Hood, and Cockpit views. Priorities swap active camera.
    /// </summary>
    [DisallowMultipleComponent]
    public sealed class VehicleCameraRig : MonoBehaviour, IPlayerCameraRig
    {
        const int ActivePriority = 20;
        const int InactivePriority = 10;

        [Header("Virtual Cameras")]
        [SerializeField] CinemachineCamera _followCamera;
        [SerializeField] CinemachineCamera _hoodCamera;
        [SerializeField] CinemachineCamera _cockpitCamera;

        [Header("Targets")]
        [SerializeField] Transform _followTarget;
        [SerializeField] Transform _hoodAnchor;
        [SerializeField] Transform _cockpitAnchor;

        [Header("Settings")]
        [SerializeField] VehicleCameraView _startView = VehicleCameraView.Follow;

        VehicleCameraView _currentView;

        void Awake()
        {
            _currentView = _startView;
            ApplyView(_currentView, instant: true);
        }

        public void SetFollowTarget(Transform target)
        {
            _followTarget = target;
            BindTargets();
        }

        public void CycleView()
        {
            _currentView = (VehicleCameraView)(((int)_currentView + 1) % 3);
            ApplyView(_currentView, instant: false);
        }

        public void SetView(VehicleCameraView view) => ApplyView(view, instant: false);

        void ApplyView(VehicleCameraView view, bool instant)
        {
            _currentView = view;
            BindTargets();

            SetPriority(_followCamera, view == VehicleCameraView.Follow ? ActivePriority : InactivePriority);
            SetPriority(_hoodCamera, view == VehicleCameraView.Hood ? ActivePriority : InactivePriority);
            SetPriority(_cockpitCamera, view == VehicleCameraView.Cockpit ? ActivePriority : InactivePriority);
        }

        void BindTargets()
        {
            AssignTarget(_followCamera, _followTarget);
            AssignTarget(_hoodCamera, _hoodAnchor != null ? _hoodAnchor : _followTarget);
            AssignTarget(_cockpitCamera, _cockpitAnchor != null ? _cockpitAnchor : _followTarget);
        }

        static void AssignTarget(CinemachineCamera camera, Transform target)
        {
            if (camera == null || target == null)
            {
                return;
            }

            camera.Target.TrackingTarget = target;
            camera.Target.LookAtTarget = target;
        }

        static void SetPriority(CinemachineCamera camera, int priority)
        {
            if (camera != null)
            {
                camera.Priority = priority;
            }
        }
    }
}
