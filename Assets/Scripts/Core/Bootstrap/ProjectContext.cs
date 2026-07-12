using UnityEngine;

namespace CarXStreet.Core.Bootstrap
{
    /// <summary>
    /// Persistent root context for cross-scene references and service hosting.
    /// </summary>
    public sealed class ProjectContext : MonoBehaviour
    {
        public static ProjectContext Instance { get; private set; }

        [SerializeField] Transform _poolRoot;
        [SerializeField] Transform _audioRoot;

        public Transform PoolRoot => _poolRoot != null ? _poolRoot : transform;
        public Transform AudioRoot => _audioRoot != null ? _audioRoot : transform;

        void Awake()
        {
            if (Instance != null && Instance != this)
            {
                Destroy(gameObject);
                return;
            }

            Instance = this;
            DontDestroyOnLoad(gameObject);
        }
    }
}
