using System;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.InputSystem.UI;
using UnityEngine.UI;

namespace CarXStreet.UI.Mobile
{
    /// <summary>Scene-local, multitouch driving controls for Android free drive.</summary>
    public sealed class MobileDriveHud : MonoBehaviour, IPointerDownHandler, IPointerUpHandler, IDragHandler
    {
        static readonly Color IdleColor = new(0.06f, 0.1f, 0.14f, 0.82f);
        static readonly Color ActiveColor = new(0.06f, 0.42f, 0.49f, 0.95f);

        Action<float> _apply;
        Image _image;
        RectTransform _rect;
        bool _analog;
        int? _pointer;

        public static GameObject Create(Transform owner, Action<float> steer, Action<float> gas,
            Action<float> brake, Action<float> handbrake, Action<float> nitro,
            Action changeCamera = null, Action returnToGarage = null)
        {
            if (EventSystem.current == null && FindFirstObjectByType<EventSystem>() == null)
            {
                var events = new GameObject("Driving Events", typeof(EventSystem), typeof(InputSystemUIInputModule));
                UnityEngine.SceneManagement.SceneManager.MoveGameObjectToScene(events, owner.gameObject.scene);
            }

            var root = new GameObject("Overtake Touch Controls", typeof(RectTransform),
                typeof(Canvas), typeof(CanvasScaler), typeof(GraphicRaycaster));
            root.transform.SetParent(owner, false);
            var canvas = root.GetComponent<Canvas>();
            canvas.renderMode = RenderMode.ScreenSpaceOverlay;
            canvas.sortingOrder = 20;
            var scaler = root.GetComponent<CanvasScaler>();
            scaler.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
            scaler.referenceResolution = new Vector2(1280, 720);
            scaler.screenMatchMode = CanvasScaler.ScreenMatchMode.MatchWidthOrHeight;
            scaler.matchWidthOrHeight = 1f;

            var safeArea = Screen.safeArea;
            var safe = new GameObject("Safe Area", typeof(RectTransform)).GetComponent<RectTransform>();
            safe.SetParent(root.transform, false);
            safe.anchorMin = new Vector2(safeArea.xMin / Screen.width, safeArea.yMin / Screen.height);
            safe.anchorMax = new Vector2(safeArea.xMax / Screen.width, safeArea.yMax / Screen.height);
            safe.offsetMin = safe.offsetMax = Vector2.zero;

            var font = Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf");
            var left = Vector2.zero;
            var right = Vector2.right;
            var steerPad = Add(safe, font, "LENKEN", left, new Vector2(24, 24),
                new Vector2(248, 108), steer, true);
            bool holdLeft = false;
            bool holdRight = false;
            void UpdateArrows() => steer((holdRight ? 1f : 0f) - (holdLeft ? 1f : 0f));
            var steerLeft = Add(safe, font, "<", left, new Vector2(24, 24),
                new Vector2(112, 108), v => { holdLeft = v > 0f; UpdateArrows(); });
            var steerRight = Add(safe, font, ">", left, new Vector2(148, 24),
                new Vector2(112, 108), v => { holdRight = v > 0f; UpdateArrows(); });
            var wheelMode = PlayerPrefs.GetInt("Overtake.Touch.DragSteer", 0) != 0;
            void ApplySteeringMode()
            {
                steerPad.gameObject.SetActive(wheelMode);
                steerLeft.gameObject.SetActive(!wheelMode);
                steerRight.gameObject.SetActive(!wheelMode);
            }

            Add(safe, font, "LENKART", left, new Vector2(24, 145), new Vector2(126, 54),
                v =>
                {
                    if (v == 0f) return;
                    wheelMode = !wheelMode;
                    PlayerPrefs.SetInt("Overtake.Touch.DragSteer", wheelMode ? 1 : 0);
                    ApplySteeringMode();
                });
            ApplySteeringMode();

            Add(safe, font, "GAS", right, new Vector2(-24, 24), new Vector2(116, 154), gas);
            Add(safe, font, "BREMSE / R", right, new Vector2(-152, 24), new Vector2(140, 108), brake);
            Add(safe, font, "HANDBREMSE", right, new Vector2(-152, 145), new Vector2(140, 58), handbrake);
            Add(safe, font, "NITRO", right, new Vector2(-24, 190), new Vector2(116, 58), nitro);
            if (changeCamera != null)
                Add(safe, font, "KAMERA", right, new Vector2(-24, 260), new Vector2(116, 58),
                    v => { if (v > 0) changeCamera(); });
            if (returnToGarage != null)
                Add(safe, font, "GARAGE", new Vector2(0, 1), new Vector2(24, -24),
                    new Vector2(126, 54), v => { if (v > 0) returnToGarage(); });
            return root;
        }

        static MobileDriveHud Add(RectTransform parent, Font font, string title, Vector2 anchor,
            Vector2 position, Vector2 size, Action<float> apply, bool analog = false)
        {
            var obj = new GameObject(title, typeof(RectTransform), typeof(Image), typeof(MobileDriveHud));
            var rect = obj.GetComponent<RectTransform>();
            rect.SetParent(parent, false);
            rect.anchorMin = rect.anchorMax = rect.pivot = anchor;
            rect.anchoredPosition = position;
            rect.sizeDelta = size;

            var control = obj.GetComponent<MobileDriveHud>();
            control._rect = rect;
            control._image = obj.GetComponent<Image>();
            control._image.color = IdleColor;
            control._apply = apply;
            control._analog = analog;

            var text = new GameObject("Label", typeof(RectTransform), typeof(Text)).GetComponent<Text>();
            text.rectTransform.SetParent(rect, false);
            text.rectTransform.anchorMin = Vector2.zero;
            text.rectTransform.anchorMax = Vector2.one;
            text.rectTransform.offsetMin = text.rectTransform.offsetMax = Vector2.zero;
            text.font = font;
            text.fontSize = 21;
            text.fontStyle = FontStyle.Bold;
            text.alignment = TextAnchor.MiddleCenter;
            text.text = title;
            text.color = Color.white;
            text.raycastTarget = false;
            return control;
        }

        public void OnPointerDown(PointerEventData e)
        {
            if (_pointer.HasValue || e.button != PointerEventData.InputButton.Left) return;
            _pointer = e.pointerId;
            _image.color = ActiveColor;
            if (_analog) OnDrag(e);
            else _apply(1f);
        }

        public void OnDrag(PointerEventData e)
        {
            if (!_analog || _pointer != e.pointerId) return;
            if (RectTransformUtility.ScreenPointToLocalPointInRectangle(_rect, e.position,
                    e.pressEventCamera, out var local))
                _apply(Mathf.Clamp(2f * (local.x - _rect.rect.center.x) / _rect.rect.width, -1f, 1f));
        }

        public void OnPointerUp(PointerEventData e)
        {
            if (_pointer == e.pointerId) Release();
        }

        void OnDisable() => Release();
        void OnApplicationFocus(bool focused) { if (!focused) Release(); }
        void OnApplicationPause(bool paused) { if (paused) Release(); }

        void Release()
        {
            if (!_pointer.HasValue) return;
            _pointer = null;
            _image.color = IdleColor;
            _apply(0f);
        }
    }
}


