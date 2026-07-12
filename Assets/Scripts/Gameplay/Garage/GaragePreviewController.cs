using CarXStreet.Cars.Customization;
using CarXStreet.Cars.ScriptableObjects;
using CarXStreet.Core.Data;
using CarXStreet.Utilities.Constants;
using UnityEngine;

namespace CarXStreet.Gameplay.Garage
{
    /// <summary>
    /// Spawns garage preview vehicles, handles rotation, and applies customization.
    /// </summary>
    public sealed class GaragePreviewController : MonoBehaviour
    {
        [Header("Scene")]
        [SerializeField] Transform _previewSlot;
        [SerializeField] float _rotationSpeed = 120f;
        [SerializeField] float _dragRotateSensitivity = 0.35f;

        GameObject _activeInstance;
        GarageVehicleConfigurator _activeConfigurator;
        float _manualYaw;
        bool _isDragging;
        Vector2 _lastPointer;

        public GameObject ActiveInstance => _activeInstance;
        public GarageVehicleConfigurator ActiveConfigurator => _activeConfigurator;

        public void ShowCar(CarCatalogEntry entry, CarCustomizationSaveData customization)
        {
            ClearPreview();

            if (entry?.PreviewPrefab == null)
            {
                Debug.LogWarning("[GaragePreview] Missing preview prefab.");
                return;
            }

            var slot = _previewSlot != null ? _previewSlot : transform;
            _activeInstance = Instantiate(entry.PreviewPrefab, slot.position, slot.rotation, slot);
            _activeInstance.tag = GameTags.GarageSlot;

            DisableDrivingComponents(_activeInstance);

            _activeConfigurator = _activeInstance.GetComponent<GarageVehicleConfigurator>();
            if (_activeConfigurator == null)
            {
                _activeConfigurator = _activeInstance.AddComponent<GarageVehicleConfigurator>();
            }

            _activeConfigurator.Apply(entry, customization);
            _manualYaw = slot.eulerAngles.y;
        }

        public void ClearPreview()
        {
            if (_activeInstance != null)
            {
                Destroy(_activeInstance);
                _activeInstance = null;
                _activeConfigurator = null;
            }
        }

        public void RotateLeft(float deltaTime) => AddYaw(-_rotationSpeed * deltaTime);
        public void RotateRight(float deltaTime) => AddYaw(_rotationSpeed * deltaTime);

        public void BeginDrag(Vector2 screenPosition)
        {
            _isDragging = true;
            _lastPointer = screenPosition;
        }

        public void Drag(Vector2 screenPosition)
        {
            if (!_isDragging)
            {
                return;
            }

            var delta = screenPosition.x - _lastPointer.x;
            _lastPointer = screenPosition;
            AddYaw(-delta * _dragRotateSensitivity);
        }

        public void EndDrag() => _isDragging = false;

        public void AutoRotate(float deltaTime) => AddYaw(_rotationSpeed * 0.35f * deltaTime);

        void AddYaw(float degrees)
        {
            if (_activeInstance == null)
            {
                return;
            }

            _manualYaw += degrees;
            _activeInstance.transform.rotation = Quaternion.Euler(0f, _manualYaw, 0f);
        }

        static void DisableDrivingComponents(GameObject instance)
        {
            foreach (var controller in instance.GetComponentsInChildren<MonoBehaviour>())
            {
                var typeName = controller.GetType().Name;
                if (typeName.Contains("PlayerVehicleController") || typeName.Contains("DrivingInputReader"))
                {
                    controller.enabled = false;
                }
            }

            var rigidbody = instance.GetComponent<Rigidbody>();
            if (rigidbody != null)
            {
                rigidbody.isKinematic = true;
            }
        }
    }
}
