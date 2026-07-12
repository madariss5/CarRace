using CarXStreet.Core.Events;
using CarXStreet.Racing.Data;
using UnityEngine;

namespace CarXStreet.Racing.Events
{
    [CreateAssetMenu(fileName = "RaceEndedEvent", menuName = "CarXStreet/Events/Race Ended Event")]
    public sealed class RaceEndedEvent : GameEventBase<RaceResultsData> { }
}
