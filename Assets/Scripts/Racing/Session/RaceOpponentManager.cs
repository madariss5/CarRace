using CarXStreet.AI.Racing;
using CarXStreet.Racing.ScriptableObjects;
using UnityEngine;

namespace CarXStreet.Racing.Session
{
    /// <summary>
    /// Spawns AI opponent prefabs on grid slots with difficulty from the active race.
    /// </summary>
    public sealed class RaceOpponentManager : MonoBehaviour
    {
        [SerializeField] GameObject _opponentPrefab;
        [SerializeField] Transform _opponentRoot;

        readonly System.Collections.Generic.List<GameObject> _active = new();

        public System.Collections.Generic.IReadOnlyList<GameObject> ActiveOpponents => _active;

        public void SpawnOpponents(RaceDefinition race, Transform[] gridSlots, Transform player)
        {
            ClearOpponents();
            if (race == null || _opponentPrefab == null || gridSlots == null)
            {
                return;
            }

            var count = Mathf.Min(race.OpponentCount, gridSlots.Length - 1);
            for (var i = 0; i < count; i++)
            {
                var slotIndex = Mathf.Min(i + 1, gridSlots.Length - 1);
                var slot = gridSlots[slotIndex];
                if (slot == null)
                {
                    continue;
                }

                var instance = Instantiate(_opponentPrefab, slot.position, slot.rotation, _opponentRoot);
                ConfigureOpponent(instance, race, player);
                _active.Add(instance);
            }
        }

        void ConfigureOpponent(GameObject instance, RaceDefinition race, Transform player)
        {
            var racer = instance.GetComponent<RacerAIController>() ?? instance.AddComponent<RacerAIController>();
            var profile = race.DifficultyProfile;
            var tier = profile != null
                ? profile.GetTier(race.BaseDifficulty)
                : new RaceDifficultyProfile.TierSettings();

            racer.Configure(player, new RaceAIConfig
            {
                SpeedMultiplier = tier.AiSpeedMultiplier,
                Aggression = tier.Aggression,
                RubberBandStrength = tier.RubberBandStrength,
                OvertakeProbability = tier.OvertakeProbability
            });
        }

        public void ClearOpponents()
        {
            foreach (var opponent in _active)
            {
                if (opponent != null)
                {
                    Destroy(opponent);
                }
            }

            _active.Clear();
        }
    }
}
