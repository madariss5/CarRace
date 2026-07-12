using CarXStreet.Utilities.Constants;
using UnityEngine;

namespace CarXStreet.Racing
{
    /// <summary>
    /// Checkpoint volume for circuit/sprint races.
    /// </summary>
    [RequireComponent(typeof(Collider))]
    public sealed class RaceCheckpoint : MonoBehaviour
    {
        [SerializeField] int _checkpointIndex;
        [SerializeField] RaceManager _raceManager;

        void Awake()
        {
            gameObject.tag = GameTags.Checkpoint;
            GetComponent<Collider>().isTrigger = true;
        }

        void OnTriggerEnter(Collider other)
        {
            if (!other.CompareTag(GameTags.PlayerVehicle))
            {
                return;
            }

            _raceManager ??= FindFirstObjectByType<RaceManager>();
            _raceManager?.RegisterCheckpoint(_checkpointIndex);
        }
    }
}
