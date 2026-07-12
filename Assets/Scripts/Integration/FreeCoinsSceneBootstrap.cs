using CarXStreet.UI;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

/// <summary>
/// Ensures the Garage "Free Coins" button always opens the Coming Soon popup.
/// </summary>
public static class FreeCoinsSceneBootstrap
{
    const string GarageSceneName = "Garage";
    const string FreeCoinsButtonName = "Free Coins";

    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.AfterSceneLoad)]
    static void Initialize()
    {
        SceneManager.sceneLoaded += OnSceneLoaded;
        TryWireFreeCoinsButton();
    }

    static void OnSceneLoaded(Scene scene, LoadSceneMode mode)
    {
        TryWireFreeCoinsButton();
    }

    static void TryWireFreeCoinsButton()
    {
        var scene = SceneManager.GetActiveScene();
        if (!scene.IsValid() || scene.name != GarageSceneName)
        {
            return;
        }

        var freeCoins = GameObject.Find(FreeCoinsButtonName);
        if (freeCoins == null)
        {
            return;
        }

        var button = freeCoins.GetComponent<Button>();
        if (button == null)
        {
            return;
        }

        button.onClick.RemoveListener(ShowComingSoon);
        button.onClick.AddListener(ShowComingSoon);
    }

    static void ShowComingSoon()
    {
        var canvas = Object.FindFirstObjectByType<Canvas>();
        if (canvas == null)
        {
            return;
        }

        var popup = canvas.GetComponent<ComingSoonPopup>();
        if (popup == null)
        {
            popup = canvas.gameObject.AddComponent<ComingSoonPopup>();
        }

        popup.Show();
    }
}
