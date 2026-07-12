using UnityEngine;

namespace CarXStreet.Racing
{
    /// <summary>
    /// Marks a race invitation point with grid slots for player and AI opponents.
    /// </summary>
    public sealed class RaceStartPoint : MonoBehaviour
    {
        [SerializeField] ScriptableObjects.RaceDefinition _raceDefinition;
        [SerializeField] Transform[] _gridSlots;
        [SerializeField] bool _autoStartOnTrigger;

        public ScriptableObjects.RaceDefinition RaceDefinition => _raceDefinition;
        public Transform[] GridSlots => _gridSlots != null && _gridSlots.Length > 0 ? _gridSlots : new[] { transform };
        public bool AutoStartOnTrigger => _autoStartOnTrigger;
    }
}
