using CarXStreet.Core.Events;
using UnityEngine;

namespace CarXStreet.Core.Events
{
    [CreateAssetMenu(fileName = "ChunkLoadedEvent", menuName = "CarXStreet/Events/Chunk Loaded Event")]
    public sealed class ChunkLoadedEvent : GameEventBase
    {
    }
}
