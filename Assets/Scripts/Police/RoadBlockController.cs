using CarXStreet.Utilities.Constants;
using UnityEngine;

namespace CarXStreet.Police
{
    /// <summary>
    /// Static roadblock obstacle spawned during high wanted levels.
    /// </summary>
    public sealed class RoadBlockController : MonoBehaviour
    {
        [SerializeField] float _lifetime = 25f;
        [SerializeField] Collider[] _blockColliders;

        float _timer;

        void Awake()
        {
            gameObject.tag = GameTags.RoadBlock;
            if (_blockColliders == null || _blockColliders.Length == 0)
            {
                _blockColliders = GetComponentsInChildren<Collider>();
            }
        }

        void Update()
        {
            _timer += Time.deltaTime;
            if (_timer >= _lifetime)
            {
                Destroy(gameObject);
            }
        }
    }
}
