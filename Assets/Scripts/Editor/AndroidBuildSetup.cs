#if UNITY_EDITOR
using System.Linq;
using CarXStreet.Utilities.Constants;
using UnityEditor;
using UnityEditor.Build;
using UnityEngine;
using UnityEngine.Rendering;

namespace CarXStreet.Editor
{
    public static class AndroidBuildSetup
    {
        const string MenuPath = "CarXStreet/Setup/Apply Android Build Settings";

        [MenuItem(MenuPath)]
        public static void Apply()
        {
            OvertakeBrandingSetup.Apply();

            PlayerSettings.Android.minSdkVersion = AndroidSdkVersions.AndroidApiLevel25;
            PlayerSettings.Android.targetSdkVersion = AndroidSdkVersions.AndroidApiLevel34;
            PlayerSettings.SetScriptingBackend(NamedBuildTarget.Android, ScriptingImplementation.IL2CPP);
            PlayerSettings.Android.targetArchitectures = AndroidArchitecture.ARM64;
            PlayerSettings.SetUseDefaultGraphicsAPIs(BuildTarget.Android, false);
            PlayerSettings.SetGraphicsAPIs(BuildTarget.Android, new[] { GraphicsDeviceType.Vulkan, GraphicsDeviceType.OpenGLES3 });
            PlayerSettings.SetMobileMTRendering(NamedBuildTarget.Android, true);
            PlayerSettings.defaultInterfaceOrientation = UIOrientation.AutoRotation;
            PlayerSettings.allowedAutorotateToLandscapeLeft = true;
            PlayerSettings.allowedAutorotateToLandscapeRight = true;
            PlayerSettings.allowedAutorotateToPortrait = false;
            PlayerSettings.allowedAutorotateToPortraitUpsideDown = false;

            EditorUserBuildSettings.androidBuildSystem = AndroidBuildSystem.Gradle;
            EditorUserBuildSettings.buildAppBundle = false;
            EditorUserBuildSettings.SwitchActiveBuildTarget(BuildTargetGroup.Android, BuildTarget.Android);

            Debug.Log("[Android] Build settings applied. Primary platform: Android (ARM64, IL2CPP).");
        }

        [MenuItem("CarXStreet/Setup/Configure Editor Build Scenes")]
        public static void ConfigureBuildScenes()
        {
            var scenes = new[]
            {
                SceneNames.Bootstrap,
                SceneNames.MainMenu,
                SceneNames.Garage,
                SceneNames.OpenWorld,
                SceneNames.Race01,
                SceneNames.Race02,
                SceneNames.Test
            };

            var buildScenes = scenes
                .Select(name => new EditorBuildSettingsScene($"Assets/Scenes/{name}.unity", true))
                .ToArray();

            EditorBuildSettings.scenes = buildScenes;
            Debug.Log("[Build] Editor build scenes configured.");
        }
    }
}
#endif
