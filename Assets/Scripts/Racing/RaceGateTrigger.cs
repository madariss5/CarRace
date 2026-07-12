using CarXStreet.Racing.Session;
using CarXStreet.Utilities.Constants;
using UnityEngine;

namespace CarXStreet.Racing
{
    /// <summary>
    /// Trigger volume that starts a full race session when the player enters a race gate.
    /// </summary>
    [RequireComponent(typeof(Collider))]
    public sealed class RaceGateTrigger : MonoBehaviour
    {
        [SerializeField] RaceStartPoint _startPoint;
        [SerializeField] RaceSessionController _sessionController;

        void Awake()
        {
            gameObject.tag = GameTags.RaceGate;
            GetComponent<Collider>().isTrigger = true;
        }

        void OnTriggerEnter(Collider other)
        {
            if (!other.CompareTag(GameTags.PlayerVehicle) || _startPoint == null)
            {
                return;
            }

            _sessionController ??= FindFirstObjectByType<RaceSessionController>();
            _sessionController?.StartSession(_startPoint.RaceDefinition, other.transform, _startPoint.GridSlots);
        }
    }
}
