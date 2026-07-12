using UnityEngine;

namespace CarXStreet.Racing.Session
{
    /// <summary>
    /// Places the player on the starting grid.
    /// </summary>
    public sealed class RaceGridSpawner : MonoBehaviour
    {
        Transform[] _lastGridSlots;

        public Transform[] LastGridSlots => _lastGridSlots;

        public void SpawnPlayer(Transform player, Transform[] gridSlots)
        {
            _lastGridSlots = gridSlots;
            if (player == null)
            {
                return;
            }

            var slot = gridSlots != null && gridSlots.Length > 0 ? gridSlots[0] : transform;
            player.SetPositionAndRotation(slot.position, slot.rotation);

            var rb = player.GetComponent<Rigidbody>();
            if (rb != null)
            {
                rb.linearVelocity = Vector3.zero;
                rb.angularVelocity = Vector3.zero;
            }
        }
    }
}
