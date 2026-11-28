using UnityEngine;
using UnityEditor;

namespace NAAD.Editor
{
    /// <summary>
    /// Mobile profiling and optimization utilities for Android builds.
    /// </summary>
    public static class MobileProfiler
    {
        [MenuItem("NAAD/Mobile/Run Mobile Profiling")]
        public static void RunMobileProfiling()
        {
            Debug.Log("[MobileProfiler] Starting mobile profiling...");
            
            // Check current quality settings
            var currentQuality = QualitySettings.GetQualityLevel();
            Debug.Log($"[MobileProfiler] Current quality level: {QualitySettings.names[currentQuality]}");

            // Check texture settings
            int maxTextureSize = QualitySettings.masterTextureLimit;
            Debug.Log($"[MobileProfiler] Master texture limit: {maxTextureSize}");

            // Check shadow settings
            Debug.Log($"[MobileProfiler] Shadows enabled: {QualitySettings.shadows != ShadowQuality.Disable}");
            Debug.Log($"[MobileProfiler] Shadow distance: {QualitySettings.shadowDistance}");
            Debug.Log($"[MobileProfiler] Shadow resolution: {QualitySettings.shadowResolution}");

            // Check anti-aliasing
            Debug.Log($"[MobileProfiler] Anti-aliasing: {QualitySettings.antiAliasing}");

            // Check pixel light count
            Debug.Log($"[MobileProfiler] Pixel light count: {QualitySettings.pixelLightCount}");

            // Check LOD bias
            Debug.Log($"[MobileProfiler] LOD bias: {QualitySettings.lodBias}");

            // Check anisotropic filtering
            Debug.Log($"[MobileProfiler] Anisotropic filtering: {QualitySettings.anisotropicFiltering}");

            // Check VSync
            Debug.Log($"[MobileProfiler] VSync count: {QualitySettings.vSyncCount}");

            // Check frame rate
            Debug.Log($"[MobileProfiler] Target frame rate: {Application.targetFrameRate}");

            Debug.Log("[MobileProfiler] Profiling complete. Review settings above for optimization opportunities.");
        }

        [MenuItem("NAAD/Mobile/Optimize for Mobile")]
        public static void OptimizeForMobile()
        {
            Debug.Log("[MobileProfiler] Applying mobile optimization settings...");

            // Set target frame rate to 60 FPS
            Application.targetFrameRate = 60;

            // Optimize quality settings for mobile
            QualitySettings.pixelLightCount = 2; // Reduce from default 4
            QualitySettings.shadows = ShadowQuality.HardOnly;
            QualitySettings.shadowDistance = 50f; // Reduce shadow distance
            QualitySettings.shadowResolution = ShadowResolution.Medium;
            QualitySettings.antiAliasing = 0; // Disable MSAA for mobile
            QualitySettings.anisotropicFiltering = AnisotropicFiltering.Disable;
            QualitySettings.vSyncCount = 0; // Disable VSync for mobile

            // Texture compression
            QualitySettings.globalTextureMipmapLimit = 1; // Reduce texture resolution by 50%

            // LOD settings
            QualitySettings.lodBias = 1.0f; // Standard LOD bias

            // Particle settings
            QualitySettings.softParticles = false;

            Debug.Log("[MobileProfiler] Mobile optimization applied successfully.");
            Debug.Log("[MobileProfiler] Changes:");
            Debug.Log("  - Target frame rate: 60 FPS");
            Debug.Log("  - Pixel light count: 2");
            Debug.Log("  - Shadows: HardOnly, 50m distance, Medium resolution");
            Debug.Log("  - Anti-aliasing: Disabled");
            Debug.Log("  - Anisotropic filtering: Disabled");
            Debug.Log("  - VSync: Disabled");
            Debug.Log("  - Texture mipmap limit: 1 (50% reduction)");
            Debug.Log("  - Soft particles: Disabled");
        }

        [MenuItem("NAAD/Mobile/Create Mobile Build Settings")]
        public static void CreateMobileBuildSettings()
        {
            Debug.Log("[MobileProfiler] Creating mobile build settings...");

            // Android build settings
            PlayerSettings.Android.targetArchitectures = AndroidArchitecture.ARM64;
            PlayerSettings.Android.minSdkVersion = AndroidSdkVersions.AndroidApiLevel24;
            PlayerSettings.Android.targetSdkVersion = AndroidSdkVersions.AndroidApiLevel33;

            // IL2CPP settings
            PlayerSettings.SetScriptingBackend(NamedBuildTarget.Android, ScriptingImplementation.IL2CPP);
            PlayerSettings.SetManagedStrippingLevel(NamedBuildTarget.Android, ManagedStrippingLevel.Medium);

            // Graphics settings
            PlayerSettings.Android.gpuSkinning = true;
            PlayerSettings.Android.useCustomGradleProperties = false;

            // Texture compression
            EditorUserBuildSettings.androidBuildSubtarget = MobileTextureSubtarget.ASTC;

            Debug.Log("[MobileProfiler] Mobile build settings configured:");
            Debug.Log("  - Architecture: ARM64");
            Debug.Log("  - Min SDK: Android API 24 (Android 7.0)");
            Debug.Log("  - Target SDK: Android API 33 (Android 13)");
            Debug.Log("  - Scripting backend: IL2CPP");
            Debug.Log("  - Managed stripping: Medium");
            Debug.Log("  - GPU skinning: Enabled");
            Debug.Log("  - Texture compression: ASTC");
        }

        [MenuItem("NAAD/Mobile/Generate Performance Report")]
        public static void GeneratePerformanceReport()
        {
            Debug.Log("[MobileProfiler] Generating performance report...");

            var report = new System.Text.StringBuilder();
            report.AppendLine("=== NAAD Mobile Performance Report ===");
            report.AppendLine($"Generated: {System.DateTime.Now:yyyy-MM-dd HH:mm:ss}");
            report.AppendLine();

            // Device info
            report.AppendLine("Device Info:");
            report.AppendLine($"  Platform: {Application.platform}");
            report.AppendLine($"  Graphics API: {SystemInfo.graphicsDeviceType}");
            report.AppendLine($"  Graphics Device: {SystemInfo.graphicsDeviceName}");
            report.AppendLine($"  System Memory: {SystemInfo.systemMemorySize} MB");
            report.AppendLine($"  Graphics Memory: {SystemInfo.graphicsMemorySize} MB");
            report.AppendLine($"  Processor: {SystemInfo.processorType}");
            report.AppendLine($"  Processor Count: {SystemInfo.processorCount}");
            report.AppendLine();

            // Quality settings
            report.AppendLine("Quality Settings:");
            var currentQuality = QualitySettings.GetQualityLevel();
            report.AppendLine($"  Current Level: {QualitySettings.names[currentQuality]}");
            report.AppendLine($"  Pixel Light Count: {QualitySettings.pixelLightCount}");
            report.AppendLine($"  Shadow Quality: {QualitySettings.shadows}");
            report.AppendLine($"  Shadow Distance: {QualitySettings.shadowDistance}m");
            report.AppendLine($"  Anti-Aliasing: {QualitySettings.antiAliasing}x");
            report.AppendLine($"  Texture Limit: {QualitySettings.masterTextureLimit}");
            report.AppendLine($"  LOD Bias: {QualitySettings.lodBias}");
            report.AppendLine($"  Anisotropic Filtering: {QualitySettings.anisotropicFiltering}");
            report.AppendLine();

            // Rendering info
            report.AppendLine("Rendering Info:");
            report.AppendLine($"  Target Frame Rate: {Application.targetFrameRate}");
            report.AppendLine($"  VSync Count: {QualitySettings.vSyncCount}");
            report.AppendLine($"  Fog Enabled: {RenderSettings.fog}");
            report.AppendLine($"  Fog Mode: {RenderSettings.fogMode}");
            report.AppendLine();

            // Scene info
            report.AppendLine("Scene Info:");
            report.AppendLine($"  Active Scene: {UnityEngine.SceneManagement.SceneManager.GetActiveScene().name}");
            report.AppendLine($"  Scene Count: {UnityEngine.SceneManagement.SceneManager.sceneCount}");
            report.AppendLine();

            // Object counts
            report.AppendLine("Object Counts:");
            report.AppendLine($"  Total GameObjects: {Object.FindObjectsByType<GameObject>(FindObjectsSortMode.None).Length}");
            report.AppendLine($"  Total Renderers: {Object.FindObjectsByType<Renderer>(FindObjectsSortMode.None).Length}");
            report.AppendLine($"  Total Lights: {Object.FindObjectsByType<Light>(FindObjectsSortMode.None).Length}");
            report.AppendLine($"  Total Cameras: {Object.FindObjectsByType<Camera>(FindObjectsSortMode.None).Length}");

            var reportPath = "Logs/mobile-performance-report.txt";
            System.IO.File.WriteAllText(reportPath, report.ToString());
            
            Debug.Log($"[MobileProfiler] Performance report saved to {reportPath}");
            Debug.Log(report.ToString());
        }
    }
}
