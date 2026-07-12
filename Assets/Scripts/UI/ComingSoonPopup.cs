using UnityEngine;
using UnityEngine.UI;

namespace CarXStreet.UI
{
    /// <summary>
    /// Simple runtime-built popup used for features that are not available yet.
    /// </summary>
    public sealed class ComingSoonPopup : MonoBehaviour
    {
        const string PopupName = "ComingSoonPopup";

        GameObject _popupRoot;

        public void Show()
        {
            EnsurePopup();
            _popupRoot.SetActive(true);
        }

        public void Hide()
        {
            if (_popupRoot != null)
            {
                _popupRoot.SetActive(false);
            }
        }

        void EnsurePopup()
        {
            if (_popupRoot != null)
            {
                return;
            }

            var font = Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf");

            _popupRoot = new GameObject(PopupName, typeof(RectTransform));
            _popupRoot.transform.SetParent(transform, false);

            var rootRect = _popupRoot.GetComponent<RectTransform>();
            rootRect.anchorMin = Vector2.zero;
            rootRect.anchorMax = Vector2.one;
            rootRect.offsetMin = Vector2.zero;
            rootRect.offsetMax = Vector2.zero;

            var overlay = CreateOverlay();
            overlay.transform.SetParent(_popupRoot.transform, false);
            Stretch(overlay.GetComponent<RectTransform>());
            overlay.GetComponent<Button>().onClick.AddListener(Hide);

            var panel = CreatePanel();
            panel.transform.SetParent(_popupRoot.transform, false);
            var panelRect = panel.GetComponent<RectTransform>();
            panelRect.anchorMin = panelRect.anchorMax = new Vector2(0.5f, 0.5f);
            panelRect.sizeDelta = new Vector2(520f, 280f);

            var message = CreateText("Coming Soon", 42, FontStyle.Bold);
            message.transform.SetParent(panel.transform, false);
            var messageRect = message.GetComponent<RectTransform>();
            messageRect.anchorMin = new Vector2(0.08f, 0.38f);
            messageRect.anchorMax = new Vector2(0.92f, 0.88f);
            messageRect.offsetMin = messageRect.offsetMax = Vector2.zero;
            message.GetComponent<Text>().font = font;

            var okButton = CreateButton("OK", font);
            okButton.transform.SetParent(panel.transform, false);
            var okRect = okButton.GetComponent<RectTransform>();
            okRect.anchorMin = okRect.anchorMax = new Vector2(0.5f, 0.14f);
            okRect.sizeDelta = new Vector2(180f, 58f);
            okButton.GetComponent<Button>().onClick.AddListener(Hide);

            _popupRoot.SetActive(false);
        }

        static GameObject CreateOverlay()
        {
            var overlay = new GameObject("Overlay", typeof(RectTransform), typeof(Image), typeof(Button));
            overlay.GetComponent<Image>().color = new Color(0f, 0f, 0f, 0.72f);
            return overlay;
        }

        static GameObject CreatePanel()
        {
            var panel = new GameObject("Panel", typeof(RectTransform), typeof(Image));
            panel.GetComponent<Image>().color = new Color(0.1f, 0.1f, 0.1f, 0.96f);
            return panel;
        }

        static GameObject CreateText(string value, int fontSize, FontStyle style)
        {
            var textObject = new GameObject("Text", typeof(RectTransform), typeof(Text));
            var text = textObject.GetComponent<Text>();
            text.text = value;
            text.fontSize = fontSize;
            text.fontStyle = style;
            text.alignment = TextAnchor.MiddleCenter;
            text.color = Color.white;
            text.horizontalOverflow = HorizontalWrapMode.Wrap;
            text.verticalOverflow = VerticalWrapMode.Overflow;
            return textObject;
        }

        static GameObject CreateButton(string label, Font font)
        {
            var buttonObject = new GameObject("Button", typeof(RectTransform), typeof(Image), typeof(Button));
            buttonObject.GetComponent<Image>().color = new Color(0.82f, 0.12f, 0.08f, 1f);

            var labelObject = CreateText(label, 28, FontStyle.Bold);
            labelObject.transform.SetParent(buttonObject.transform, false);
            var labelRect = labelObject.GetComponent<RectTransform>();
            Stretch(labelRect);
            labelObject.GetComponent<Text>().font = font;

            return buttonObject;
        }

        static void Stretch(RectTransform rect)
        {
            rect.anchorMin = Vector2.zero;
            rect.anchorMax = Vector2.one;
            rect.offsetMin = Vector2.zero;
            rect.offsetMax = Vector2.zero;
        }
    }
}
