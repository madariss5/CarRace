#if UNITY_EDITOR
using System;
using System.Diagnostics;
using System.IO;
using System.Linq;
using System.Text;
using UnityEditor;
using UnityEditor.Build.Reporting;
using UnityEngine;
using Debug = UnityEngine.Debug;

namespace CarXStreet.Editor
{
    public static class PlayStoreBuildEditor
    {
        const string OutputDir = "Builds/Android";
        const string KeystoreRelativePath = "Build/overtake-release.keystore";
        const string SigningInfoPath = "Build/signing.local.txt";
        const string KeyAlias = "overtake";

        [MenuItem("CarXStreet/Build/Create Release Keystore", false, 90)]
        public static void CreateReleaseKeystore()
        {
            var projectRoot = Directory.GetParent(Application.dataPath)!.FullName;
            var keystorePath = Path.Combine(projectRoot, KeystoreRelativePath);
            var signingInfoPath = Path.Combine(projectRoot, SigningInfoPath);

            if (File.Exists(keystorePath))
            {
                Debug.LogWarning($"[Build] Keystore already exists: {keystorePath}");
                return;
            }

            Directory.CreateDirectory(Path.GetDirectoryName(keystorePath)!);
            var storePass = GeneratePassword();
            var keyPass = storePass;

            var keytool = FindKeytoolPath();
            if (string.IsNullOrEmpty(keytool))
            {
                Debug.LogError("[Build] keytool not found. Install Android SDK or use Unity's bundled JDK.");
                return;
            }

            var args = new StringBuilder();
            args.Append("-genkeypair -v ");
            args.Append($"-keystore \"{keystorePath}\" ");
            args.Append($"-alias {KeyAlias} ");
            args.Append("-keyalg RSA -keysize 2048 -validity 10000 ");
            args.Append($"-storepass {storePass} ");
            args.Append($"-keypass {keyPass} ");
            args.Append("-dname \"CN=Overtake, OU=overtake.sbs, O=overtake.sbs, L=India, ST=India, C=IN\"");

            var startInfo = new ProcessStartInfo
            {
                FileName = keytool,
                Arguments = args.ToString(),
                UseShellExecute = false,
                RedirectStandardOutput = true,
                RedirectStandardError = true,
                CreateNoWindow = true
            };

            using var process = Process.Start(startInfo);
            process!.WaitForExit();
            var output = process.StandardOutput.ReadToEnd();
            var error = process.StandardError.ReadToEnd();

            if (process.ExitCode != 0 || !File.Exists(keystorePath))
            {
                Debug.LogError($"[Build] Keystore creation failed.\n{output}\n{error}");
                return;
            }

            File.WriteAllText(signingInfoPath,
                $"storepass={storePass}{Environment.NewLine}keypass={keyPass}{Environment.NewLine}alias={KeyAlias}{Environment.NewLine}keystore={KeystoreRelativePath}{Environment.NewLine}");
            AssetDatabase.Refresh();
            Debug.Log($"[Build] Release keystore created.\nSAVE THIS FILE: {signingInfoPath}\nPlay Store updates require the same keystore forever.");
        }

        [MenuItem("CarXStreet/Build/Build AAB (Play Store)", false, 100)]
        public static void BuildAabMenu() => BuildAndroid(playStoreBundle: true);

        [MenuItem("CarXStreet/Build/Build APK (Testing)", false, 101)]
        public static void BuildApkMenu() => BuildAndroid(playStoreBundle: false);

        [MenuItem("CarXStreet/Build/Build AAB + APK", false, 102)]
        public static void BuildAllMenu()
        {
            BuildAndroid(playStoreBundle: true);
            BuildAndroid(playStoreBundle: false);
        }

        public static void BuildAabFromCommandLine() => BuildAndroid(playStoreBundle: true);

        public static void BuildApkFromCommandLine() => BuildAndroid(playStoreBundle: false);

        public static void BuildAllFromCommandLine()
        {
            BuildAndroid(playStoreBundle: true);
            BuildAndroid(playStoreBundle: false);
        }

        static void BuildAndroid(bool playStoreBundle)
        {
            AndroidBuildSetup.Apply();
            ApplySigning();

            EditorUserBuildSettings.buildAppBundle = playStoreBundle;
            EditorUserBuildSettings.androidBuildSystem = AndroidBuildSystem.Gradle;
            EditorUserBuildSettings.SwitchActiveBuildTarget(BuildTargetGroup.Android, BuildTarget.Android);

            var scenes = EditorBuildSettings.scenes
                .Where(scene => scene.enabled)
                .Select(scene => scene.path)
                .ToArray();

            if (scenes.Length == 0)
            {
                Fail("[Build] No enabled scenes in File > Build Settings.");
                return;
            }

            var projectRoot = Directory.GetParent(Application.dataPath)!.FullName;
            var outputDir = Path.Combine(projectRoot, OutputDir);
            Directory.CreateDirectory(outputDir);

            var fileName = playStoreBundle ? "Overtake-release.aab" : "Overtake-release.apk";
            var outputPath = Path.Combine(outputDir, fileName);

            Debug.Log($"[Build] Starting {(playStoreBundle ? "AAB" : "APK")} build -> {outputPath}");
            Debug.Log($"[Build] Scenes: {string.Join(", ", scenes.Select(Path.GetFileName))}");

            var report = BuildPipeline.BuildPlayer(
                scenes,
                outputPath,
                BuildTarget.Android,
                BuildOptions.CompressWithLz4HC);

            if (report.summary.result != BuildResult.Succeeded)
            {
                Fail($"[Build] Failed: {report.summary.result} ({report.summary.totalErrors} errors)");
                return;
            }

            Debug.Log($"[Build] Success: {outputPath} ({report.summary.totalSize / (1024f * 1024f):F1} MB)");
            EditorUtility.RevealInFinder(outputPath);
        }

        static void ApplySigning()
        {
            var projectRoot = Directory.GetParent(Application.dataPath)!.FullName;
            var keystorePath = Path.Combine(projectRoot, KeystoreRelativePath);
            if (!File.Exists(keystorePath))
            {
                Debug.LogWarning("[Build] No release keystore found. Using Unity debug signing (OK for APK test, NOT for Play Store).");
                PlayerSettings.Android.useCustomKeystore = false;
                return;
            }

            if (!TryReadSigningInfo(projectRoot, out var storePass, out var keyPass, out var alias))
            {
                storePass = Environment.GetEnvironmentVariable("OVERTAKE_KEYSTORE_PASS");
                keyPass = Environment.GetEnvironmentVariable("OVERTAKE_KEY_PASS") ?? storePass;
                alias = KeyAlias;
            }

            if (string.IsNullOrEmpty(storePass))
            {
                Debug.LogWarning("[Build] Keystore found but no password. Set Build/signing.local.txt or OVERTAKE_KEYSTORE_PASS.");
                return;
            }

            PlayerSettings.Android.useCustomKeystore = true;
            PlayerSettings.Android.keystoreName = keystorePath;
            PlayerSettings.Android.keystorePass = storePass;
            PlayerSettings.Android.keyaliasName = alias;
            PlayerSettings.Android.keyaliasPass = keyPass;
            Debug.Log("[Build] Release signing configured.");
        }

        static bool TryReadSigningInfo(string projectRoot, out string storePass, out string keyPass, out string alias)
        {
            storePass = string.Empty;
            keyPass = string.Empty;
            alias = KeyAlias;

            var signingPath = Path.Combine(projectRoot, SigningInfoPath);
            if (!File.Exists(signingPath))
                return false;

            foreach (var line in File.ReadAllLines(signingPath))
            {
                var parts = line.Split('=', 2);
                if (parts.Length != 2)
                    continue;

                switch (parts[0].Trim().ToLowerInvariant())
                {
                    case "storepass": storePass = parts[1].Trim(); break;
                    case "keypass": keyPass = parts[1].Trim(); break;
                    case "alias": alias = parts[1].Trim(); break;
                }
            }

            if (string.IsNullOrEmpty(keyPass))
                keyPass = storePass;

            return !string.IsNullOrEmpty(storePass);
        }

        static string FindKeytoolPath()
        {
            var candidates = new[]
            {
                Path.Combine(EditorApplication.applicationContentsPath, "PlaybackEngines/AndroidPlayer/OpenJDK/bin/keytool.exe"),
                Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.ProgramFiles), "Unity/Hub/Editor", Application.unityVersion, "Editor/Data/PlaybackEngines/AndroidPlayer/OpenJDK/bin/keytool.exe"),
                "keytool"
            };

            foreach (var candidate in candidates)
            {
                if (candidate == "keytool" || File.Exists(candidate))
                    return candidate;
            }

            return string.Empty;
        }

        static string GeneratePassword()
        {
            const string chars = "ABCDEFGHJKLMNPQRSTUVWXYZabcdefghijkmnopqrstuvwxyz23456789";
            var random = new System.Random();
            var buffer = new char[16];
            for (var i = 0; i < buffer.Length; i++)
                buffer[i] = chars[random.Next(chars.Length)];
            return new string(buffer);
        }

        static void Fail(string message)
        {
            Debug.LogError(message);
            EditorApplication.Exit(1);
        }
    }
}
#endif
