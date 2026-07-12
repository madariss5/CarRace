using CarXStreet.Core.Events;
using CarXStreet.Racing.Data;
using UnityEngine;

namespace CarXStreet.Racing.Events
{
    [CreateAssetMenu(fileName = "RacePhaseChangedEvent", menuName = "CarXStreet/Events/Race Phase Changed Event")]
    public sealed class RacePhaseChangedEvent : GameEventBase<RacePhase> { }
}
