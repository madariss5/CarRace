#if UNITY_EDITOR
using System.IO;
using System.Text.RegularExpressions;
using UnityEditor;
using UnityEditor.Android;
using UnityEditor.Build;
using UnityEngine;

namespace CarXStreet.Editor
{
    /// <summary>
    /// Applies Overtake branding: splash logo, app icon, app name, and bundle id (overtake.sbs).
    /// </summary>
    public static class OvertakeBrandingSetup
    {
        const string MenuPath = "CarXStreet/Setup/Apply Overtake Branding";
        const string LogoPath = "Assets/Branding/OvertakeLogo.png";
        const string IconFolder = "Assets/Branding/AppIcons";
        const string RootLogoPath = "logo.png";
        const string BundleId = "com.overtake.sbs";

        [MenuItem(MenuPath, false, 0)]
        public static void Apply()
        {
            if (!TryResolveLogo(out var sprite, out var texture))
            {
                Debug.LogError($"[Overtake] Logo not found at {LogoPath}. Place logo.png in project root or Assets/Branding/OvertakeLogo.png.");
                return;
            }

            PlayerSettings.companyName = "overtake.sbs";
            PlayerSettings.productName = "Overtake";
            PlayerSettings.SetApplicationIdentifier(NamedBuildTarget.Android, BundleId);
            PlayerSettings.SetApplicationIdentifier(NamedBuildTarget.Standalone, BundleId);
            PlayerSettings.SetApplicationIdentifier(NamedBuildTarget.iOS, BundleId);

            ApplySplash(sprite);
            ApplyAppIcons(texture);

            AssetDatabase.SaveAssets();
            AssetDatabase.Refresh();
            Debug.Log("[Overtake] Branding applied: splash, app icons, app name 'Overtake', bundle id com.overtake.sbs");
        }

        static bool TryResolveLogo(out Sprite sprite, out Texture2D texture)
        {
            sprite = null;
            texture = null;

            EnsureLogoAssetExists();
            EnsureSpriteImport(LogoPath);

            texture = AssetDatabase.LoadAssetAtPath<Texture2D>(LogoPath);
            foreach (var asset in AssetDatabase.LoadAllAssetsAtPath(LogoPath))
            {
                if (asset is Sprite loadedSprite)
                {
                    sprite = loadedSprite;
                    break;
                }
            }

            if (texture != null && sprite == null)
            {
                var readable = GetReadableCopy(texture);
                sprite = Sprite.Create(
                    readable,
                    new Rect(0f, 0f, readable.width, readable.height),
                    new Vector2(0.5f, 0.5f),
                    100f);
            }

            return sprite != null && texture != null;
        }

        static void EnsureLogoAssetExists()
        {
            var assetFullPath = Path.Combine(Application.dataPath, "Branding", "OvertakeLogo.png");
            if (File.Exists(assetFullPath))
            {
                return;
            }

            Directory.CreateDirectory(Path.GetDirectoryName(assetFullPath)!);

            var rootLogo = Path.Combine(Directory.GetParent(Application.dataPath)!.FullName, RootLogoPath);
            if (!File.Exists(rootLogo))
            {
                return;
            }

            File.Copy(rootLogo, assetFullPath, true);
            AssetDatabase.ImportAsset(LogoPath, ImportAssetOptions.ForceUpdate);
        }

        static void EnsureSpriteImport(string assetPath)
        {
            RemoveInvalidMetaIfNeeded(assetPath);

            var importer = AssetImporter.GetAtPath(assetPath) as TextureImporter;
            if (importer == null)
            {
                AssetDatabase.Refresh();
                AssetDatabase.ImportAsset(assetPath, ImportAssetOptions.ForceUpdate);
                importer = AssetImporter.GetAtPath(assetPath) as TextureImporter;
            }

            if (importer == null)
            {
                return;
            }

            var changed = false;
            if (importer.textureType != TextureImporterType.Sprite)
            {
                importer.textureType = TextureImporterType.Sprite;
                changed = true;
            }

            if (importer.spriteImportMode != SpriteImportMode.Single)
            {
                importer.spriteImportMode = SpriteImportMode.Single;
                changed = true;
            }

            if (!importer.alphaIsTransparency)
            {
                importer.alphaIsTransparency = true;
                changed = true;
            }

            if (changed)
            {
                importer.SaveAndReimport();
            }
            else
            {
                AssetDatabase.ImportAsset(assetPath, ImportAssetOptions.ForceSynchronousImport);
            }
        }

        static void RemoveInvalidMetaIfNeeded(string assetPath)
        {
            var metaPath = Path.Combine(Directory.GetParent(Application.dataPath)!.FullName, assetPath + ".meta");
            if (!File.Exists(metaPath))
            {
                return;
            }

            foreach (var line in File.ReadAllLines(metaPath))
            {
                if (!line.StartsWith("guid: "))
                {
                    continue;
                }

                var guid = line.Substring(6).Trim();
                if (guid.Length == 32 && Regex.IsMatch(guid, @"^[0-9a-fA-F]{32}$"))
                {
                    return;
                }

                File.Delete(metaPath);
                Debug.LogWarning($"[Overtake] Removed invalid .meta for {assetPath}; Unity will regenerate it.");
                return;
            }
        }

        static Texture2D GetReadableCopy(Texture2D source)
        {
            var rt = RenderTexture.GetTemporary(source.width, source.height, 0, RenderTextureFormat.ARGB32);
            var previous = RenderTexture.active;
            Graphics.Blit(source, rt);
            RenderTexture.active = rt;

            var copy = new Texture2D(source.width, source.height, TextureFormat.RGBA32, false);
            copy.ReadPixels(new Rect(0f, 0f, source.width, source.height), 0, 0);
            copy.Apply();

            RenderTexture.active = previous;
            RenderTexture.ReleaseTemporary(rt);
            return copy;
        }

        static void ApplySplash(Sprite sprite)
        {
            PlayerSettings.SplashScreen.show = true;
            PlayerSettings.SplashScreen.showUnityLogo = false;
            PlayerSettings.SplashScreen.backgroundColor = Color.black;
            PlayerSettings.SplashScreen.background = sprite;
            PlayerSettings.SplashScreen.backgroundPortrait = sprite;
            PlayerSettings.SplashScreen.animationMode = PlayerSettings.SplashScreen.AnimationMode.Static;
            PlayerSettings.SplashScreen.blurBackgroundImage = false;
            PlayerSettings.SplashScreen.drawMode = PlayerSettings.SplashScreen.DrawMode.AllSequential;
            PlayerSettings.SplashScreen.logos = new[]
            {
                PlayerSettings.SplashScreenLogo.Create(2.5f, sprite)
            };
        }

        static void ApplyAppIcons(Texture2D source)
        {
            if (source == null)
            {
                return;
            }

            EnsureIconFolder();

            ApplyDefaultIcon(source);
            ApplyLegacyIcons(NamedBuildTarget.Standalone, source);
            ApplyLegacyIcons(NamedBuildTarget.Android, source);
            ApplyLegacyIcons(NamedBuildTarget.iOS, source);
            ApplyAndroidPlatformIcons(source);
        }

        static void EnsureIconFolder()
        {
            if (AssetDatabase.IsValidFolder(IconFolder))
            {
                return;
            }

            if (!AssetDatabase.IsValidFolder("Assets/Branding"))
            {
                AssetDatabase.CreateFolder("Assets", "Branding");
            }

            AssetDatabase.CreateFolder("Assets/Branding", "AppIcons");
        }

        static void ApplyDefaultIcon(Texture2D source)
        {
            var defaultTarget = NamedBuildTarget.FromBuildTargetGroup(BuildTargetGroup.Unknown);
            var sizes = PlayerSettings.GetIconSizes(defaultTarget, IconKind.Application);
            if (sizes == null || sizes.Length == 0)
            {
                return;
            }

            var textures = new Texture2D[sizes.Length];
            for (var i = 0; i < sizes.Length; i++)
            {
                textures[i] = SaveIconAsset(CreateSquareIcon(source, sizes[i]), sizes[i], $"Default_{sizes[i]}");
            }

            PlayerSettings.SetIcons(defaultTarget, textures, IconKind.Application);
        }

        static void ApplyAndroidPlatformIcons(Texture2D source)
        {
            SetAndroidIconsOfKind(source, AndroidPlatformIconKind.Adaptive, true);
            SetAndroidIconsOfKind(source, AndroidPlatformIconKind.Round, false);
            SetAndroidIconsOfKind(source, AndroidPlatformIconKind.Legacy, false);
        }

        static void SetAndroidIconsOfKind(Texture2D source, PlatformIconKind kind, bool adaptiveLayers)
        {
            var icons = PlayerSettings.GetPlatformIcons(NamedBuildTarget.Android, kind);
            if (icons == null || icons.Length == 0)
            {
                return;
            }

            for (var i = 0; i < icons.Length; i++)
            {
                var size = icons[i].width;
                var iconName = $"{kind}_{size}";

                if (adaptiveLayers && icons[i].maxLayerCount > 1)
                {
                    // Unity expects [background, foreground] — wrong order shows a black circle on device.
                    var background = SaveIconAsset(null, size, $"{iconName}_bg", new Color(0.02f, 0.02f, 0.02f, 1f));
                    var foreground = SaveIconAsset(CreateAdaptiveForeground(source, size), size, $"{iconName}_fg");
                    icons[i].SetTextures(new[] { background, foreground });
                }
                else
                {
                    icons[i].SetTexture(SaveIconAsset(CreateSquareIcon(source, size), size, iconName));
                }
            }

            PlayerSettings.SetPlatformIcons(NamedBuildTarget.Android, kind, icons);
        }

        static void ApplyLegacyIcons(NamedBuildTarget target, Texture2D source)
        {
            var sizes = PlayerSettings.GetIconSizes(target, IconKind.Application);
            if (sizes == null || sizes.Length == 0)
            {
                return;
            }

            var textures = new Texture2D[sizes.Length];
            for (var i = 0; i < sizes.Length; i++)
            {
                textures[i] = SaveIconAsset(CreateSquareIcon(source, sizes[i]), sizes[i], $"{target}_{sizes[i]}");
            }

            PlayerSettings.SetIcons(target, textures, IconKind.Application);
        }

        static Texture2D SaveIconAsset(Texture2D source, int size, string name, Color? solidColor = null)
        {
            var assetPath = $"{IconFolder}/{name}.png";
            var fullPath = Path.Combine(Directory.GetParent(Application.dataPath)!.FullName, assetPath);

            Texture2D pixels;
            if (solidColor.HasValue)
            {
                pixels = CreateSolidTexture(size, solidColor.Value);
            }
            else if (source.width == size && source.height == size)
            {
                pixels = source;
            }
            else
            {
                pixels = ResizeTexture(source, size, size);
            }

            File.WriteAllBytes(fullPath, pixels.EncodeToPNG());
            Object.DestroyImmediate(pixels);

            AssetDatabase.ImportAsset(assetPath, ImportAssetOptions.ForceUpdate);
            ConfigureIconImporter(assetPath);

            return AssetDatabase.LoadAssetAtPath<Texture2D>(assetPath);
        }

        static void ConfigureIconImporter(string assetPath)
        {
            var importer = AssetImporter.GetAtPath(assetPath) as TextureImporter;
            if (importer == null)
            {
                return;
            }

            importer.textureType = TextureImporterType.Default;
            importer.npotScale = TextureImporterNPOTScale.None;
            importer.alphaIsTransparency = true;
            importer.mipmapEnabled = false;
            importer.isReadable = false;

            var android = new TextureImporterPlatformSettings
            {
                name = "Android",
                overridden = true,
                maxTextureSize = 512,
                resizeAlgorithm = TextureResizeAlgorithm.Mitchell,
                format = TextureImporterFormat.RGBA32,
                textureCompression = TextureImporterCompression.Uncompressed
            };
            importer.SetPlatformTextureSettings(android);
            importer.SaveAndReimport();
        }

        static Texture2D CreateSquareIcon(Texture2D source, int size)
        {
            var readable = GetReadableCopy(source);
            var icon = CreateSolidTexture(size, Color.clear);

            var scale = Mathf.Min(size / (float)readable.width, size / (float)readable.height);
            var drawWidth = Mathf.Max(1, Mathf.RoundToInt(readable.width * scale));
            var drawHeight = Mathf.Max(1, Mathf.RoundToInt(readable.height * scale));
            var scaled = ResizeTexture(readable, drawWidth, drawHeight);

            var offsetX = (size - drawWidth) / 2;
            var offsetY = (size - drawHeight) / 2;
            icon.SetPixels(offsetX, offsetY, drawWidth, drawHeight, scaled.GetPixels());
            icon.Apply();

            Object.DestroyImmediate(scaled);
            Object.DestroyImmediate(readable);
            return icon;
        }

        static Texture2D CreateAdaptiveForeground(Texture2D source, int size)
        {
            var readable = GetReadableCopy(source);
            var icon = CreateSolidTexture(size, Color.clear);

            // Android adaptive safe zone ~72% of the canvas.
            var safeSize = Mathf.RoundToInt(size * 0.82f);
            var scale = Mathf.Min(safeSize / (float)readable.width, safeSize / (float)readable.height);
            var drawWidth = Mathf.Max(1, Mathf.RoundToInt(readable.width * scale));
            var drawHeight = Mathf.Max(1, Mathf.RoundToInt(readable.height * scale));
            var scaled = ResizeTexture(readable, drawWidth, drawHeight);

            var offsetX = (size - drawWidth) / 2;
            var offsetY = (size - drawHeight) / 2;
            icon.SetPixels(offsetX, offsetY, drawWidth, drawHeight, scaled.GetPixels());
            icon.Apply();

            Object.DestroyImmediate(scaled);
            Object.DestroyImmediate(readable);
            return icon;
        }

        static Texture2D ResizeTexture(Texture2D source, int width, int height)
        {
            var rt = RenderTexture.GetTemporary(width, height, 0, RenderTextureFormat.ARGB32);
            var previous = RenderTexture.active;
            Graphics.Blit(source, rt);
            RenderTexture.active = rt;

            var resized = new Texture2D(width, height, TextureFormat.RGBA32, false);
            resized.ReadPixels(new Rect(0, 0, width, height), 0, 0);
            resized.Apply();

            RenderTexture.active = previous;
            RenderTexture.ReleaseTemporary(rt);
            return resized;
        }

        static Texture2D CreateSolidTexture(int size, Color color)
        {
            var texture = new Texture2D(size, size, TextureFormat.RGBA32, false);
            var pixels = new Color[size * size];
            for (var i = 0; i < pixels.Length; i++)
            {
                pixels[i] = color;
            }

            texture.SetPixels(pixels);
            texture.Apply();
            return texture;
        }
    }
}
#endif
