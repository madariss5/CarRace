using UnityEngine;

namespace CarXStreet.Core.Interfaces
{
    /// <summary>
    /// Camera rig contract for cycling driving views without coupling to Cinemachine.
    /// </summary>
    public interface IPlayerCameraRig
    {
        void CycleView();
        void SetFollowTarget(Transform target);
    }
}
