using CarXStreet.Input.Mobile;
using UnityEngine;
using UnityEngine.EventSystems;

namespace CarXStreet.UI.Mobile
{
    /// <summary>
    /// Touch UI for mobile driving. Wire button events to <see cref="MobileDrivingInputBridge"/> in Inspector.
    /// </summary>
    [DisallowMultipleComponent]
    public sealed class MobileDrivingControlsView : MonoBehaviour
    {
        [SerializeField] MobileDrivingInputBridge _inputBridge;
        [SerializeField] RectTransform _steeringWheel;
        [SerializeField] float _maxSteerAngle = 90f;
        [SerializeField] bool _hideOnDesktop = true;

        float _currentSteer;

        void Awake()
        {
            if (_hideOnDesktop && !Application.isMobilePlatform)
            {
                gameObject.SetActive(false);
            }
        }

        void Update()
        {
            _inputBridge?.SetSteer(_currentSteer);
        }

        public void OnThrottlePressed() => _inputBridge?.SetThrottle(1f);
        public void OnThrottleReleased() => _inputBridge?.SetThrottle(0f);
        public void OnBrakePressed() => _inputBridge?.SetBrake(1f);
        public void OnBrakeReleased() => _inputBridge?.SetBrake(0f);
        public void OnHandbrakePressed(bool pressed) => _inputBridge?.SetHandbrake(pressed);
        public void OnNitroPressed(bool pressed) => _inputBridge?.SetNitro(pressed);
        public void OnReversePressed(bool pressed) => _inputBridge?.SetReverse(pressed);

        public void OnSteerDrag(BaseEventData eventData)
        {
            if (_steeringWheel == null || _inputBridge == null)
            {
                return;
            }

            if (eventData is PointerEventData pointer)
            {
                RectTransformUtility.ScreenPointToLocalPointInRectangle(
                    _steeringWheel, pointer.position, pointer.pressEventCamera, out var local);

                var angle = Mathf.Clamp(local.x / (_steeringWheel.sizeDelta.x * 0.5f), -1f, 1f);
                _currentSteer = angle;
                _steeringWheel.localRotation = Quaternion.Euler(0f, 0f, -angle * _maxSteerAngle);
            }
        }

        public void OnSteerRelease()
        {
            _currentSteer = 0f;
            if (_steeringWheel != null)
            {
                _steeringWheel.localRotation = Quaternion.identity;
            }
        }
    }
}
