using CarXStreet.Gameplay.Garage;
using UnityEngine;
using UnityEngine.EventSystems;

namespace CarXStreet.UI.Garage
{
    /// <summary>
    /// Drag-to-rotate input for garage car preview. Works with mouse and touch.
    /// </summary>
    [DisallowMultipleComponent]
    public sealed class GarageRotateInput : MonoBehaviour, IPointerDownHandler, IDragHandler, IPointerUpHandler
    {
        [SerializeField] GaragePreviewController _previewController;

        public void OnPointerDown(PointerEventData eventData)
        {
            _previewController?.BeginDrag(eventData.position);
        }

        public void OnDrag(PointerEventData eventData)
        {
            _previewController?.Drag(eventData.position);
        }

        public void OnPointerUp(PointerEventData eventData)
        {
            _previewController?.EndDrag();
        }
    }
}
