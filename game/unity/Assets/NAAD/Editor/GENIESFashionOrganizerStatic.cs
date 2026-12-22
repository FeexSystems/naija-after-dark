using UnityEngine;
using UnityEditor;
using System.IO;
using System.Collections.Generic;

namespace NAAD.Editor
{
    /// <summary>
    /// Static GENIES fashion asset organizer.
    /// Run via Unity menu: NAAD → Fashion → Organize Assets
    /// Recursively extracts every mesh/skinned-mesh node in the FBX as its
    /// own prefab so the wardrobe catalog gets one entry per garment.
    /// </summary>
    public static class GENIESFashionOrganizerStatic
    {
        private const string SourcePath = "Assets/NAAD/Content/Fashion/genies_fashionKit.fbx";
        private const string MannequinPath = "Assets/NAAD/Content/Fashion/genies_mannequin_guides.fbx";
        private const string OutputRoot = "Assets/NAAD/Content/Fashion/Extracted";
        private const string ClothingPath = OutputRoot + "/Clothing";
        private const string GuidesPath = OutputRoot + "/MannequinGuides";

        [MenuItem("NAAD/Fashion/Organize Assets")]
        public static void OrganizeFashionAssets()
        {
            Debug.Log("[GENIES] Starting fashion asset organization...");

            EnsureFolder("Assets/NAAD/Content/Fashion", "Extracted");
            EnsureFolder(OutputRoot, "Clothing");
            EnsureFolder(OutputRoot, "MannequinGuides");
            EnsureFolder(OutputRoot, "Materials");

            var fashionKit = AssetDatabase.LoadAssetAtPath<GameObject>(SourcePath);
            if (fashionKit == null)
            {
                Debug.LogError($"[GENIES] Fashion kit not found at: {SourcePath}");
                return;
            }

            ExtractClothingItems(fashionKit);
            ExtractMannequinGuides();
            CreateClothingMaterial();
            CreateWardrobeDataAsset();

            AssetDatabase.SaveAssets();
            AssetDatabase.Refresh();

            Debug.Log("[GENIES] Fashion asset organization complete!");
        }

        private static void ExtractClothingItems(GameObject fashionKit)
        {
            Debug.Log("[GENIES] Scanning FBX hierarchy for garment nodes...");

            // Collect every node that actually renders geometry — FBX kits
            // usually nest garments under group/armature parents.
            var garmentNodes = new List<Transform>();
            CollectRenderNodes(fashionKit.transform, garmentNodes);

            Debug.Log($"[GENIES] Found {garmentNodes.Count} garment nodes");

            int created = 0;
            var usedNames = new HashSet<string>();
            foreach (var node in garmentNodes)
            {
                string safeName = SanitizeName(node.name);
                if (string.IsNullOrEmpty(safeName)) continue;

                // Deduplicate: several LODs/variants may share a node name.
                string prefabName = safeName;
                int suffix = 2;
                while (!usedNames.Add(prefabName))
                    prefabName = $"{safeName}_{suffix++}";

                string prefabPath = $"{ClothingPath}/{prefabName}.prefab";
                var prefab = PrefabUtility.SaveAsPrefabAsset(node.gameObject, prefabPath);
                if (prefab != null)
                {
                    created++;
                    Debug.Log($"[GENIES] Created prefab: {prefabName}");
                }
                else
                {
                    Debug.LogWarning($"[GENIES] Failed to create prefab: {node.name}");
                }
            }

            Debug.Log($"[GENIES] Extracted {created} clothing prefabs");
        }

        private static void CollectRenderNodes(Transform root, List<Transform> results)
        {
            if (root.TryGetComponent<SkinnedMeshRenderer>(out _) ||
                root.TryGetComponent<MeshRenderer>(out _))
            {
                results.Add(root);
                // Do not recurse past a render node — garments are leaf meshes;
                // children of a skinned mesh are usually bones, not garments.
                if (root.GetComponent<SkinnedMeshRenderer>() != null) return;
            }

            for (int i = 0; i < root.childCount; i++)
                CollectRenderNodes(root.GetChild(i), results);
        }

        private static void ExtractMannequinGuides()
        {
            var guides = AssetDatabase.LoadAssetAtPath<GameObject>(MannequinPath);
            if (guides == null)
            {
                Debug.LogWarning($"[GENIES] Mannequin guides not found at: {MannequinPath}");
                return;
            }

            var prefab = PrefabUtility.SaveAsPrefabAsset(guides, $"{GuidesPath}/MannequinGuides.prefab");
            Debug.Log(prefab != null
                ? "[GENIES] Created mannequin guides prefab"
                : "[GENIES] Failed to create mannequin guides prefab");
        }

        private static void CreateClothingMaterial()
        {
            var material = new Material(Shader.Find("Universal Render Pipeline/Lit"))
            {
                name = "ClothingMaterial"
            };
            material.SetFloat("_Smoothness", 0.3f);
            material.SetFloat("_Metallic", 0.0f);
            AssetDatabase.CreateAsset(material, $"{OutputRoot}/Materials/ClothingMaterial.mat");
            Debug.Log("[GENIES] Created clothing material");
        }

        private static void CreateWardrobeDataAsset()
        {
            var wardrobeData = ScriptableObject.CreateInstance<NAAD.Wardrobe.WardrobeData>();
            wardrobeData.name = "WardrobeData";

            string[] guids = AssetDatabase.FindAssets("t:Prefab", new[] { ClothingPath });
            foreach (string guid in guids)
            {
                string path = AssetDatabase.GUIDToAssetPath(guid);
                var prefab = AssetDatabase.LoadAssetAtPath<GameObject>(path);
                if (prefab == null) continue;

                wardrobeData.clothingItems.Add(new NAAD.Wardrobe.WardrobeItem
                {
                    name = prefab.name,
                    prefab = prefab,
                    category = GetClothingCategory(prefab.name),
                    price = GetClothingPrice(prefab.name)
                });
            }

            // Overwrite if it already exists so re-runs stay idempotent.
            string dataPath = $"{OutputRoot}/WardrobeData.asset";
            var existing = AssetDatabase.LoadAssetAtPath<NAAD.Wardrobe.WardrobeData>(dataPath);
            if (existing != null) AssetDatabase.DeleteAsset(dataPath);
            AssetDatabase.CreateAsset(wardrobeData, dataPath);

            Debug.Log($"[GENIES] WardrobeData created with {wardrobeData.clothingItems.Count} items");
        }

        private static string GetClothingCategory(string itemName)
        {
            var n = itemName.ToLowerInvariant();
            if (n.Contains("dress") || n.Contains("gown") || n.Contains("buba") || n.Contains("agbada")) return "Dress";
            if (n.Contains("shirt") || n.Contains("top") || n.Contains("blouse") || n.Contains("bvd") || n.Contains("senator")) return "Top";
            if (n.Contains("pant") || n.Contains("trouser") || n.Contains("jean") || n.Contains("skirt") || n.Contains("short")) return "Bottom";
            if (n.Contains("shoe") || n.Contains("boot") || n.Contains("sandal") || n.Contains("heel") || n.Contains("loafer")) return "Footwear";
            if (n.Contains("hat") || n.Contains("cap") || n.Contains("head") || n.Contains("gele") || n.Contains("durag")) return "Headwear";
            if (n.Contains("jacket") || n.Contains("coat") || n.Contains("blazer") || n.Contains("agbada") || n.Contains("kaftan") || n.Contains("wrapper")) return "Outerwear";
            if (n.Contains("bag") || n.Contains("purse") || n.Contains("jewel") || n.Contains("necklace") || n.Contains("watch") || n.Contains("glass")) return "Accessory";
            return "Garment";
        }

        private static int GetClothingPrice(string itemName)
        {
            switch (GetClothingCategory(itemName))
            {
                case "Dress": return 15000;
                case "Outerwear": return 25000;
                case "Top": return 8000;
                case "Bottom": return 8000;
                case "Footwear": return 12000;
                case "Headwear": return 5000;
                case "Accessory": return 6000;
                default: return 7000;
            }
        }

        private static string SanitizeName(string name)
        {
            foreach (char c in Path.GetInvalidFileNameChars())
                name = name.Replace(c, '_');
            return name.Trim();
        }

        private static void EnsureFolder(string parent, string name)
        {
            string path = $"{parent}/{name}";
            if (!AssetDatabase.IsValidFolder(path))
                AssetDatabase.CreateFolder(parent, name);
        }
    }
}
