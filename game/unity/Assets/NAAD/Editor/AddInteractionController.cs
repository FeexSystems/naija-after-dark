using UnityEngine;
using UnityEditor;
using NAAD.Gameplay.Interaction;

namespace NAAD.Editor
{
    /// <summary>
    /// Adds PlayerInteractionController to PlayerRig prefab for Gate D scene interactions.
    /// </summary>
    public static class AddInteractionController
    {
        [MenuItem("NAAD/Gate D/Add Interaction Controller to PlayerRig")]
        public static void AddToPlayerRig()
        {
            var prefabPath = "Assets/NAAD/Animation/Characters/Player/PlayerRig.prefab";
            var prefab = AssetDatabase.LoadAssetAtPath<GameObject>(prefabPath);
            
            if (prefab == null)
            {
                Debug.LogError($"[NAAD][GateD] PlayerRig prefab not found at {prefabPath}");
                return;
            }

            // Load prefab contents
            var contents = PrefabUtility.LoadPrefabContents(prefabPath);
            
            // Check if PlayerInteractionController already exists
            var existingController = contents.GetComponent<PlayerInteractionController>();
            if (existingController != null)
            {
                Debug.Log("[NAAD][GateD] PlayerInteractionController already exists on PlayerRig prefab");
                PrefabUtility.UnloadPrefabContents(contents);
                return;
            }

            // Add PlayerInteractionController
            var controller = contents.AddComponent<PlayerInteractionController>();
            controller.pollRadius = 3.0f;
            controller.interactKey = KeyCode.E;
            controller.interactOnFire1 = true;

            // Save prefab
            PrefabUtility.SaveAsPrefabAsset(contents, prefabPath);
            PrefabUtility.UnloadPrefabContents(contents);

            Debug.Log("[NAAD][GateD] Added PlayerInteractionController to PlayerRig prefab");
            AssetDatabase.SaveAssets();
        }

        [MenuItem("NAAD/Gate D/Verify Interaction Controller")]
        public static void VerifyInteractionController()
        {
            var prefabPath = "Assets/NAAD/Animation/Characters/Player/PlayerRig.prefab";
            var prefab = AssetDatabase.LoadAssetAtPath<GameObject>(prefabPath);
            
            if (prefab == null)
            {
                Debug.LogError($"[NAAD][GateD] PlayerRig prefab not found at {prefabPath}");
                return;
            }

            var controller = prefab.GetComponent<PlayerInteractionController>();
            if (controller != null)
            {
                Debug.Log("[NAAD][GateD] PlayerInteractionController is present on PlayerRig prefab");
                Debug.Log($"[NAAD][GateD] Poll Radius: {controller.pollRadius}");
                Debug.Log($"[NAAD][GateD] Interact Key: {controller.interactKey}");
                Debug.Log($"[NAAD][GateD] Interact On Fire1: {controller.interactOnFire1}");
            }
            else
            {
                Debug.LogError("[NAAD][GateD] PlayerInteractionController is NOT present on PlayerRig prefab");
            }
        }
    }
}
