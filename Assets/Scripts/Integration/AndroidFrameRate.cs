using UnityEngine;

namespace Overtake.Integration
{
    internal static class AndroidFrameRate
    {
        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.BeforeSceneLoad)]
        private static void Configure()
        {
#if UNITY_ANDROID && !UNITY_EDITOR
            var refresh = Screen.currentResolution.refreshRateRatio.value;
            Application.targetFrameRate = refresh >= 119.0 ? 120 :
                refresh >= 89.0 ? 90 : 60;
#endif
        }
    }
}
