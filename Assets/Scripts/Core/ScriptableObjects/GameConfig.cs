using UnityEngine;

namespace CarXStreet.Core.ScriptableObjects
{
    /// <summary>
    /// Root game configuration asset. Extend with tuning values as systems are implemented.
    /// </summary>
    [CreateAssetMenu(fileName = "GameConfig", menuName = "CarXStreet/Config/Game Config")]
    public sealed class GameConfig : ScriptableObject
    {
        [Header("Performance Targets")]
        [SerializeField, Range(30, 120)] int _targetFrameRate = 60;
        [SerializeField] bool _useMobileQualityByDefault = true;

        [Header("Open World")]
        [SerializeField, Min(1f)] float _streamingCellSize = 256f;

        public int TargetFrameRate => _targetFrameRate;
        public bool UseMobileQualityByDefault => _useMobileQualityByDefault;
        public float StreamingCellSize => _streamingCellSize;
    }
}
