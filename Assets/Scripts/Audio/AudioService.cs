using CarXStreet.Core.Interfaces;
using UnityEngine;

namespace CarXStreet.Audio
{
    /// <summary>
    /// Audio mixer routing shell. Hook into pooled AudioSources and Addressables clips.
    /// </summary>
    public sealed class AudioService : MonoBehaviour, IGameService, IInitializable
    {
        public void Initialize()
        {
            // Initialize mixer snapshots and bus volumes.
        }
    }
}
