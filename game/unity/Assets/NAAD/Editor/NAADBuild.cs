using UnityEngine;
using UnityEditor;
using UnityEditor.SceneManagement;
using System.Collections.Generic;
using System.IO;

namespace NAAD.Editor
{
    /// <summary>
    /// Build verification utilities for Gate 21/22 CI integration.
    /// </summary>
    public static class NAADBuild
    {
        private static readonly string[] RequiredScenes =
        {
            "Assets/Scenes/Bootstrap.unity",
            "Assets/NAAD/Scenes/Apartment.unity",
            "Assets/NAAD/Scenes/CityStreet.unity",
            "Assets/NAAD/Scenes/SuyaSpot.unity",
            "Assets/NAAD/Scenes/Nightclub.unity",
            "Assets/NAAD/Scenes/Beach.unity"
        };

        private static readonly string[] RequiredScripts =
        {
            "Assets/NAAD/Core/Bootstrap/NAADApplicationRoot.cs",
            "Assets/NAAD/Networking/Interfaces/ICommandService.cs",
            "Assets/NAAD/Networking/Interfaces/IDialogueService.cs",
            "Assets/NAAD/Gameplay/FirstNight/FirstNightController.cs",
            "Assets/NAAD/Gameplay/Interaction/PlayerInteractionController.cs",
            "Assets/NAAD/Animation/PlayerLocomotionController.cs",
            "Assets/NAAD/World/SceneAnchor.cs",
            "Assets/NAAD/Services/CachedDialogueService.cs",
            "Assets/NAAD/Services/FallbackDialogueService.cs",
            "Assets/NAAD/Contracts/CommandContracts.cs"
        };

        [MenuItem("NAAD/Build/Verify Project")]
        public static void Verify()
        {
            Debug.Log("[NAADBuild] Starting project verification...");
            
            int errors = 0;
            int warnings = 0;

            // Verify scenes
            errors += VerifyScenes();
            
            // Verify scripts
            errors += VerifyScripts();
            
            // Verify build settings
            errors += VerifyBuildSettings();
            
            // Verify assets
            warnings += VerifyAssets();
            
            // Verify compilation
            errors += VerifyCompilation();

            if (errors == 0)
            {
                Debug.Log($"[NAADBuild] VERIFY_PASS: {warnings} warnings, {errors} errors");
                if (Application.isBatchMode)
                {
                    EditorApplication.Exit(0);
                }
            }
            else
            {
                Debug.LogError($"[NAADBuild] VERIFY_FAIL: {warnings} warnings, {errors} errors");
                if (Application.isBatchMode)
                {
                    EditorApplication.Exit(1);
                }
            }
        }

        private static int VerifyScenes()
        {
            int errors = 0;
            Debug.Log("[NAADBuild] Verifying scenes...");

            var buildScenes = EditorBuildSettings.scenes;
            var buildScenePaths = new HashSet<string>();
            
            foreach (var scene in buildScenes)
            {
                buildScenePaths.Add(scene.path);
            }

            foreach (var requiredScene in RequiredScenes)
            {
                if (!File.Exists(requiredScene))
                {
                    Debug.LogError($"[NAADBuild] Scene file missing: {requiredScene}");
                    errors++;
                    continue;
                }

                if (!buildScenePaths.Contains(requiredScene))
                {
                    Debug.LogError($"[NAADBuild] Scene not in build settings: {requiredScene}");
                    errors++;
                }
                else
                {
                    Debug.Log($"[NAADBuild] Scene OK: {requiredScene}");
                }
            }

            return errors;
        }

        private static int VerifyScripts()
        {
            int errors = 0;
            Debug.Log("[NAADBuild] Verifying scripts...");

            foreach (var scriptPath in RequiredScripts)
            {
                if (!File.Exists(scriptPath))
                {
                    Debug.LogError($"[NAADBuild] Script file missing: {scriptPath}");
                    errors++;
                    continue;
                }

                var script = AssetDatabase.LoadAssetAtPath<MonoScript>(scriptPath);
                if (script == null)
                {
                    Debug.LogError($"[NAADBuild] Script not loadable: {scriptPath}");
                    errors++;
                    continue;
                }

                Debug.Log($"[NAADBuild] Script OK: {scriptPath}");
            }

            return errors;
        }

        private static int VerifyBuildSettings()
        {
            int errors = 0;
            Debug.Log("[NAADBuild] Verifying build settings...");

            // Check build target
            var buildTarget = EditorUserBuildSettings.activeBuildTarget;
            Debug.Log($"[NAADBuild] Active build target: {buildTarget}");

            // Check scripting backend
            var scriptingBackend = PlayerSettings.GetScriptingBackend(NamedBuildTarget.FromBuildTargetGroup(EditorUserBuildSettings.selectedBuildTargetGroup));
            Debug.Log($"[NAADBuild] Scripting backend: {scriptingBackend}");

            // Check API compatibility level
            var apiLevel = PlayerSettings.GetApiCompatibilityLevel(NamedBuildTarget.FromBuildTargetGroup(EditorUserBuildSettings.selectedBuildTargetGroup));
            Debug.Log($"[NAADBuild] API compatibility level: {apiLevel}");

            // Check company name and product name
            if (string.IsNullOrEmpty(PlayerSettings.companyName))
            {
                Debug.LogWarning("[NAADBuild] Company name not set");
            }
            else
            {
                Debug.Log($"[NAADBuild] Company name: {PlayerSettings.companyName}");
            }

            if (string.IsNullOrEmpty(PlayerSettings.productName))
            {
                Debug.LogWarning("[NAADBuild] Product name not set");
            }
            else
            {
                Debug.Log($"[NAADBuild] Product name: {PlayerSettings.productName}");
            }

            return errors;
        }

        private static int VerifyAssets()
        {
            int warnings = 0;
            Debug.Log("[NAADBuild] Verifying assets...");

            // Check for missing scripts
            var allGameObjects = Object.FindObjectsByType<GameObject>(FindObjectsSortMode.None);
            int missingScripts = 0;
            
            foreach (var go in allGameObjects)
            {
                var components = go.GetComponents<Component>();
                foreach (var component in components)
                {
                    if (component == null)
                    {
                        missingScripts++;
                    }
                }
            }

            if (missingScripts > 0)
            {
                Debug.LogWarning($"[NAADBuild] Found {missingScripts} missing scripts in open scenes");
                warnings += missingScripts;
            }

            // Check for unassigned references in key scripts
            var applicationRoot = Object.FindFirstObjectByType<NAAD.Core.Bootstrap.NAADApplicationRoot>();
            if (applicationRoot != null)
            {
                var configField = typeof(NAAD.Core.Bootstrap.NAADApplicationRoot)
                    .GetField("supabaseConfig", System.Reflection.BindingFlags.NonPublic | System.Reflection.BindingFlags.Instance);
                
                if (configField != null)
                {
                    var config = configField.GetValue(applicationRoot) as NAAD.Networking.Config.SupabaseConfig;
                    if (config == null)
                    {
                        Debug.LogWarning("[NAADBuild] SupabaseConfig not assigned on NAADApplicationRoot");
                        warnings++;
                    }
                    else if (!config.IsConfigured)
                    {
                        Debug.LogWarning("[NAADBuild] SupabaseConfig is not properly configured");
                        warnings++;
                    }
                }
            }

            return warnings;
        }

        private static int VerifyCompilation()
        {
            int errors = 0;
            Debug.Log("[NAADBuild] Verifying compilation...");

            // Check for compilation errors in Console
            // This is a basic check - in practice, Unity compilation errors would prevent execution
            
            // Check for type load exceptions
            try
            {
                // Force type loading to catch any missing types
                var testType = typeof(NAAD.Core.Bootstrap.NAADApplicationRoot);
                Debug.Log("[NAADBuild] Type loading OK");
            }
            catch (System.TypeLoadException ex)
            {
                Debug.LogError($"[NAADBuild] Type load error: {ex.Message}");
                errors++;
            }

            return errors;
        }

        [MenuItem("NAAD/Build/Generate Build Report")]
        public static void GenerateBuildReport()
        {
            Debug.Log("[NAADBuild] Generating build report...");

            var report = new System.Text.StringBuilder();
            report.AppendLine("=== NAAD Build Report ===");
            report.AppendLine($"Generated: {System.DateTime.Now:yyyy-MM-dd HH:mm:ss}");
            report.AppendLine();

            // Project info
            report.AppendLine("Project Info:");
            report.AppendLine($"  Unity Version: {Application.unityVersion}");
            report.AppendLine($"  Platform: {Application.platform}");
            report.AppendLine($"  Graphics API: {SystemInfo.graphicsDeviceType}");
            report.AppendLine();

            // Build settings
            report.AppendLine("Build Settings:");
            var buildTarget = EditorUserBuildSettings.activeBuildTarget;
            report.AppendLine($"  Active Build Target: {buildTarget}");
            var scriptingBackend = PlayerSettings.GetScriptingBackend(NamedBuildTarget.FromBuildTargetGroup(EditorUserBuildSettings.selectedBuildTargetGroup));
            report.AppendLine($"  Scripting Backend: {scriptingBackend}");
            report.AppendLine();

            // Scenes
            report.AppendLine("Scenes in Build:");
            foreach (var scene in EditorBuildSettings.scenes)
            {
                report.AppendLine($"  - {scene.path} (enabled: {scene.enabled})");
            }
            report.AppendLine();

            // Packages
            report.AppendLine("Key Packages:");
            report.AppendLine($"  Input System: {(PlayerSettings.activeInputHandler == InputHandler.InputManagerOptions.InputSystemPackage ? "Enabled" : "Disabled")}");
            report.AppendLine();

            var reportPath = "Logs/build-report.txt";
            Directory.CreateDirectory(Path.GetDirectoryName(reportPath));
            File.WriteAllText(reportPath, report.ToString());
            
            Debug.Log($"[NAADBuild] Build report saved to {reportPath}");
            Debug.Log(report.ToString());
        }
    }
}
