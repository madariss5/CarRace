using System.Collections.Generic;
using CarXStreet.Racing.ScriptableObjects;
using UnityEngine;

namespace CarXStreet.Racing.Session
{
    /// <summary>
    /// Tracks live race positions using checkpoint progress and distance along the route.
    /// </summary>
    public sealed class RacePositionTracker : MonoBehaviour
    {
        [SerializeField] RaceManager _raceManager;

        Transform _player;
        RaceOpponentManager _opponents;

        public Transform Player => _player;

        public void Begin(RaceDefinition race, Transform player, RaceOpponentManager opponents)
        {
            _player = player;
            _opponents = opponents;
        }

        public int GetPlayerPosition()
        {
            if (_player == null)
            {
                return 1;
            }

            var racers = BuildRacerList();
            racers.Sort((a, b) => b.Progress.CompareTo(a.Progress));
            for (var i = 0; i < racers.Count; i++)
            {
                if (racers[i].Transform == _player)
                {
                    return i + 1;
                }
            }

            return 1;
        }

        List<RacerProgress> BuildRacerList()
        {
            var list = new List<RacerProgress>();
            if (_player != null)
            {
                list.Add(new RacerProgress
                {
                    Transform = _player,
                    Progress = EvaluateProgress(_player)
                });
            }

            if (_opponents?.ActiveOpponents != null)
            {
                foreach (var opponent in _opponents.ActiveOpponents)
                {
                    if (opponent == null)
                    {
                        continue;
                    }

                    list.Add(new RacerProgress
                    {
                        Transform = opponent.transform,
                        Progress = EvaluateProgress(opponent.transform)
                    });
                }
            }

            return list;
        }

        float EvaluateProgress(Transform racer)
        {
            if (_raceManager == null)
            {
                return racer.position.z;
            }

            var checkpointBonus = _raceManager.NextCheckpoint * 1000f;
            var lapBonus = _raceManager.CurrentLap * 10000f;
            return lapBonus + checkpointBonus - racer.position.z;
        }

        struct RacerProgress
        {
            public Transform Transform;
            public float Progress;
        }
    }
}
