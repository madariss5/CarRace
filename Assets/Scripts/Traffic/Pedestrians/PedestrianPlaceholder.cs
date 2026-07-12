using UnityEngine;

namespace CarXStreet.Traffic.Pedestrians
{
    /// <summary>
    /// Placeholder pedestrian actor for future animation/NPC systems.
    /// </summary>
    public sealed class PedestrianPlaceholder : MonoBehaviour
    {
        [SerializeField] float _wanderRadius = 4f;
        [SerializeField] float _moveSpeed = 1.2f;

        Vector3 _origin;
        Vector3 _target;

        void Start()
        {
            _origin = transform.position;
            PickNewTarget();
        }

        void Update()
        {
            transform.position = Vector3.MoveTowards(transform.position, _target, _moveSpeed * Time.deltaTime);
            if (Vector3.Distance(transform.position, _target) < 0.1f)
            {
                PickNewTarget();
            }
        }

        void PickNewTarget()
        {
            var offset = Random.insideUnitSphere * _wanderRadius;
            offset.y = 0f;
            _target = _origin + offset;
        }
    }
}
