using System;
using CarXStreet.UI;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

/// <summary>
/// Adds Terms and Privacy links to the Garage main menu.
/// </summary>
public static class LegalMenuBootstrap
{
  const string GarageSceneName = "Garage";
  const string MainMenuName = "Main_Menu";
  const string LegalBarName = "Overtake_Legal_Links";

  [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.AfterSceneLoad)]
  static void Initialize()
  {
    SceneManager.sceneLoaded += OnSceneLoaded;
    TryCreateLegalLinks();
  }

  static void OnSceneLoaded(Scene scene, LoadSceneMode mode)
  {
    TryCreateLegalLinks();
  }

  static void TryCreateLegalLinks()
  {
    var scene = SceneManager.GetActiveScene();
    if (!scene.IsValid() || scene.name != GarageSceneName)
    {
      return;
    }

    var mainMenu = GameObject.Find(MainMenuName);
    if (mainMenu == null || mainMenu.transform.Find(LegalBarName) != null)
    {
      return;
    }

    var canvas = UnityEngine.Object.FindFirstObjectByType<Canvas>();
    if (canvas == null)
    {
      return;
    }

    var opener = canvas.GetComponent<LegalLinkOpener>();
    if (opener == null)
    {
      opener = canvas.gameObject.AddComponent<LegalLinkOpener>();
    }

    var bar = new GameObject(LegalBarName, typeof(RectTransform));
    bar.transform.SetParent(mainMenu.transform, false);

    var barRect = bar.GetComponent<RectTransform>();
    barRect.anchorMin = new Vector2(0.5f, 0f);
    barRect.anchorMax = new Vector2(0.5f, 0f);
    barRect.pivot = new Vector2(0.5f, 0f);
    barRect.anchoredPosition = new Vector2(0f, 18f);
    barRect.sizeDelta = new Vector2(640f, 40f);

    CreateLinkButton(bar.transform, "Terms & Conditions", new Vector2(-150f, 0f), opener.OpenTerms);
    CreateLinkButton(bar.transform, "Privacy Policy", new Vector2(150f, 0f), opener.OpenPrivacy);
  }

  static void CreateLinkButton(Transform parent, string label, Vector2 position, Action onClick)
  {
    var font = Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf");

    var buttonObject = new GameObject(label, typeof(RectTransform), typeof(Image), typeof(Button));
    buttonObject.transform.SetParent(parent, false);

    var rect = buttonObject.GetComponent<RectTransform>();
    rect.anchorMin = rect.anchorMax = new Vector2(0.5f, 0.5f);
    rect.pivot = new Vector2(0.5f, 0.5f);
    rect.anchoredPosition = position;
    rect.sizeDelta = new Vector2(280f, 34f);

    var image = buttonObject.GetComponent<Image>();
    image.color = new Color(0f, 0f, 0f, 0.35f);

    var colors = buttonObject.GetComponent<Button>().colors;
    colors.normalColor = new Color(1f, 1f, 1f, 0.92f);
    colors.highlightedColor = new Color(1f, 0.85f, 0.2f, 1f);
    colors.pressedColor = new Color(0.85f, 0.15f, 0.1f, 1f);
    buttonObject.GetComponent<Button>().colors = colors;
    buttonObject.GetComponent<Button>().onClick.AddListener(() => onClick());

    var textObject = new GameObject("Text", typeof(RectTransform), typeof(Text));
    textObject.transform.SetParent(buttonObject.transform, false);

    var textRect = textObject.GetComponent<RectTransform>();
    textRect.anchorMin = Vector2.zero;
    textRect.anchorMax = Vector2.one;
    textRect.offsetMin = Vector2.zero;
    textRect.offsetMax = Vector2.zero;

    var text = textObject.GetComponent<Text>();
    text.font = font;
    text.text = label;
    text.fontSize = 16;
    text.fontStyle = FontStyle.Bold;
    text.alignment = TextAnchor.MiddleCenter;
    text.color = Color.white;
  }
}
