using UnityEngine;

namespace CarXStreet.Core.Pooling
{
    [CreateAssetMenu(fileName = "PoolConfig", menuName = "CarXStreet/Core/Pool Config")]
    public sealed class PoolConfig : ScriptableObject
    {
        [SerializeField] GameObject _prefab;
        [SerializeField, Min(0)] int _prewarmCount = 8;
        [SerializeField, Min(1)] int _maxSize = 64;

        public GameObject Prefab => _prefab;
        public int PrewarmCount => _prewarmCount;
        public int MaxSize => _maxSize;
    }
}
