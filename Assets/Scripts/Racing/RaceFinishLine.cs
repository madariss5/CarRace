using CarXStreet.Utilities.Constants;
using UnityEngine;

namespace CarXStreet.Racing
{
    /// <summary>
    /// Finish line trigger that completes the race with live position tracking.
    /// </summary>
    [RequireComponent(typeof(Collider))]
    public sealed class RaceFinishLine : MonoBehaviour
    {
        [SerializeField] RaceManager _raceManager;
        [SerializeField] Session.RacePositionTracker _positionTracker;

        void Awake()
        {
            gameObject.tag = GameTags.FinishLine;
            GetComponent<Collider>().isTrigger = true;
        }

        void OnTriggerEnter(Collider other)
        {
            if (!other.CompareTag(GameTags.PlayerVehicle))
            {
                return;
            }

            _raceManager ??= FindFirstObjectByType<RaceManager>();
            if (_raceManager == null || !_raceManager.IsRaceActive)
            {
                return;
            }

            _positionTracker ??= FindFirstObjectByType<Session.RacePositionTracker>();
            var position = _positionTracker != null ? _positionTracker.GetPlayerPosition() : 1;
            _raceManager.ForceFinish(position);
        }
    }
}
