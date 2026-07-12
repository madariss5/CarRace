using System;
using CarXStreet.Core.Interfaces;
using UnityEngine;

namespace CarXStreet.Managers
{
    /// <summary>
    /// Lightweight state machine shell. Gameplay systems subscribe to state changes.
    /// </summary>
    public sealed class GameStateMachine : MonoBehaviour, IGameService, IInitializable
    {
        public event Action<GameState, GameState> StateChanged;

        [SerializeField] GameState _initialState = GameState.Bootstrapping;

        public GameState CurrentState { get; private set; }

        public void Initialize() => SetState(_initialState);

        public void SetState(GameState newState)
        {
            if (CurrentState == newState)
            {
                return;
            }

            var previous = CurrentState;
            CurrentState = newState;
            StateChanged?.Invoke(previous, newState);
        }
    }
}
