using CarXStreet.Cars.Physics;
using CarXStreet.Cars.ScriptableObjects;
using UnityEngine;

namespace CarXStreet.Cars.Customization
{
    /// <summary>
    /// Applies paint, rims, and suspension visuals/physics to a spawned vehicle.
    /// </summary>
    [DisallowMultipleComponent]
    public sealed class VehicleVisualCustomizer : MonoBehaviour
    {
        static readonly int BaseColorId = Shader.PropertyToID("_BaseColor");

        [Header("Targets")]
        [SerializeField] Renderer[] _bodyRenderers;
        [SerializeField] WheelColliderVehicleMotor _motor;
        [SerializeField] string _bodyChildName = "Body";

        Vector3[] _defaultWheelLocalPositions;
        float[] _defaultSuspensionDistances;

        void Awake()
        {
            _motor ??= GetComponent<WheelColliderVehicleMotor>();
            if (_bodyRenderers == null || _bodyRenderers.Length == 0)
            {
                var body = transform.Find(_bodyChildName);
                if (body != null)
                {
                    _bodyRenderers = body.GetComponentsInChildren<Renderer>();
                }
            }

            CacheWheelDefaults();
        }

        void CacheWheelDefaults()
        {
            var wheels = GetWheels();
            if (wheels == null)
            {
                return;
            }

            _defaultWheelLocalPositions = new Vector3[wheels.Length];
            _defaultSuspensionDistances = new float[wheels.Length];
            for (var i = 0; i < wheels.Length; i++)
            {
                var collider = wheels[i]?.Collider;
                if (collider == null)
                {
                    continue;
                }

                _defaultWheelLocalPositions[i] = collider.transform.localPosition;
                _defaultSuspensionDistances[i] = collider.suspensionDistance;
            }
        }

        /// <summary>Apply full customization from catalog entry and state.</summary>
        public void Apply(CarCatalogEntry catalogEntry, in VehicleCustomizationState state)
        {
            if (catalogEntry == null)
            {
                return;
            }

            ApplyPaint(catalogEntry.GetPaintColor(state.PaintColorIndex));
            ApplyRims(catalogEntry.GetRim(state.RimIndex));
            ApplySuspension(catalogEntry, state.SuspensionHeight);
        }

        public void ApplyPaint(Color color)
        {
            if (_bodyRenderers == null)
            {
                return;
            }

            foreach (var renderer in _bodyRenderers)
            {
                if (renderer == null)
                {
                    continue;
                }

                var block = new MaterialPropertyBlock();
                renderer.GetPropertyBlock(block);
                block.SetColor(BaseColorId, color);
                renderer.SetPropertyBlock(block);
            }
        }

        public void ApplyRims(RimOption rim)
        {
            var wheels = GetWheels();
            if (wheels == null || rim == null)
            {
                return;
            }

            foreach (var wheel in wheels)
            {
                var visual = wheel?.Visual;
                if (visual == null)
                {
                    continue;
                }

                var meshFilter = visual.GetComponent<MeshFilter>();
                if (rim.RimMesh != null && meshFilter != null)
                {
                    meshFilter.sharedMesh = rim.RimMesh;
                }

                visual.localScale = rim.RimScale;

                var renderer = visual.GetComponent<Renderer>();
                if (renderer != null && rim.RimMaterial != null)
                {
                    renderer.sharedMaterial = rim.RimMaterial;
                }
            }
        }

        public void ApplySuspension(CarCatalogEntry catalogEntry, float normalizedHeight)
        {
            var wheels = GetWheels();
            if (wheels == null || catalogEntry == null || _defaultWheelLocalPositions == null)
            {
                return;
            }

            var t = Mathf.Clamp(normalizedHeight, -1f, 1f);
            var offset = Mathf.Lerp(catalogEntry.SuspensionMinOffset, catalogEntry.SuspensionMaxOffset, (t + 1f) * 0.5f);

            for (var i = 0; i < wheels.Length; i++)
            {
                var wheel = wheels[i];
                var collider = wheel?.Collider;
                if (collider == null)
                {
                    continue;
                }

                var basePos = _defaultWheelLocalPositions[i];
                collider.transform.localPosition = basePos + Vector3.down * offset;
                collider.suspensionDistance = _defaultSuspensionDistances[i] + offset * 0.5f;
            }
        }

        VehicleWheel[] GetWheels() => _motor != null ? _motor.Wheels : null;
    }
}
