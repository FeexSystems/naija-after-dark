using UnityEngine;
using UnityEditor;
using System.IO;
using System.Collections.Generic;
using NAAD.Wardrobe;

namespace NAAD.Editor
{
    /// <summary>
    /// Extracts and organizes GENIES fashion assets for NAAD character system.
    /// </summary>
    public static class GENIESFashionExtractor
    {
        private const string FashionKitPath = "Assets/NAAD/Content/Fashion/genies_fashionKit.fbx";
        private const string MannequinGuidesPath = "Assets/NAAD/Content/Fashion/genies_mannequin_guides.fbx";
        private const string OutputFolder = "Assets/NAAD/Content/Fashion/Extracted";

        [MenuItem("NAAD/Fashion/Extract GENIES Assets")]
        public static void ExtractGENIESAssets()
        {
            Debug.Log("[GENIES] Starting fashion asset extraction...");

            // Ensure output folder exists
            if (!AssetDatabase.IsValidFolder(OutputFolder))
            {
                AssetDatabase.CreateFolder("Assets/NAAD/Content/Fashion", "Extracted");
            }

            // Load the fashion kit FBX
            var fashionKit = AssetDatabase.LoadAssetAtPath<GameObject>(FashionKitPath);
            if (fashionKit == null)
            {
                Debug.LogError($"[GENIES] Fashion kit not found at: {FashionKitPath}");
                return;
            }

            // Extract clothing items
            ExtractClothingItems(fashionKit);

            // Extract mannequin guides
            ExtractMannequinGuides();

            // Create materials for clothing
            CreateClothingMaterials();

            AssetDatabase.SaveAssets();
            AssetDatabase.Refresh();

            Debug.Log("[GENIES] Fashion asset extraction complete!");
        }

        private static void ExtractClothingItems(GameObject fashionKit)
        {
            Debug.Log("[GENIES] Extracting clothing items...");

            // Get all child objects (clothing items)
            var clothingItems = new List<GameObject>();
            foreach (Transform child in fashionKit.transform)
            {
                if (child.gameObject.activeInHierarchy)
                {
                    clothingItems.Add(child.gameObject);
                }
            }

            Debug.Log($"[GENIES] Found {clothingItems.Count} clothing items");

            // Create prefabs for each clothing item
            foreach (var item in clothingItems)
            {
                string itemName = item.name;
                string prefabPath = $"{OutputFolder}/Clothing/{itemName}.prefab";

                // Ensure clothing folder exists
                string clothingFolder = $"{OutputFolder}/Clothing";
                if (!AssetDatabase.IsValidFolder(clothingFolder))
                {
                    AssetDatabase.CreateFolder(OutputFolder, "Clothing");
                }

                // Create prefab
                var prefab = PrefabUtility.SaveAsPrefabAsset(item, prefabPath);
                if (prefab != null)
                {
                    Debug.Log($"[GENIES] Created prefab: {itemName}");
                }
                else
                {
                    Debug.LogWarning($"[GENIES] Failed to create prefab: {itemName}");
                }
            }
        }

        private static void ExtractMannequinGuides()
        {
            Debug.Log("[GENIES] Extracting mannequin guides...");

            var mannequinGuides = AssetDatabase.LoadAssetAtPath<GameObject>(MannequinGuidesPath);
            if (mannequinGuides == null)
            {
                Debug.LogWarning($"[GENIES] Mannequin guides not found at: {MannequinGuidesPath}");
                return;
            }

            string guidesFolder = $"{OutputFolder}/MannequinGuides";
            if (!AssetDatabase.IsValidFolder(guidesFolder))
            {
                AssetDatabase.CreateFolder(OutputFolder, "MannequinGuides");
            }

            // Create prefab for mannequin guides
            string prefabPath = $"{guidesFolder}/MannequinGuides.prefab";
            var prefab = PrefabUtility.SaveAsPrefabAsset(mannequinGuides, prefabPath);
            if (prefab != null)
            {
                Debug.Log($"[GENIES] Created mannequin guides prefab");
            }
        }

        private static void CreateClothingMaterials()
        {
            Debug.Log("[GENIES] Creating clothing materials...");

            string materialsFolder = $"{OutputFolder}/Materials";
            if (!AssetDatabase.IsValidFolder(materialsFolder))
            {
                AssetDatabase.CreateFolder(OutputFolder, "Materials");
            }

            // Create URP Lit material for clothing
            var clothingMaterial = new Material(Shader.Find("Universal Render Pipeline/Lit"));
            clothingMaterial.name = "ClothingMaterial";
            clothingMaterial.SetFloat("_Smoothness", 0.3f);
            clothingMaterial.SetFloat("_Metallic", 0.0f);

            // Save material
            string materialPath = $"{materialsFolder}/ClothingMaterial.mat";
            AssetDatabase.CreateAsset(clothingMaterial, materialPath);

            Debug.Log($"[GENIES] Created clothing material: {materialPath}");
        }

        [MenuItem("NAAD/Fashion/Create Clothing Prefabs")]
        public static void CreateClothingPrefabs()
        {
            Debug.Log("[GENIES] Creating clothing prefabs...");

            string clothingFolder = $"{OutputFolder}/Clothing";
            if (!AssetDatabase.IsValidFolder(clothingFolder))
            {
                Debug.LogWarning("[GENIES] Clothing folder not found. Run 'Extract GENIES Assets' first.");
                return;
            }

            // Find all clothing prefabs
            string[] prefabGuids = AssetDatabase.FindAssets("t:Prefab", new[] { clothingFolder });
            Debug.Log($"[GENIES] Found {prefabGuids.Length} clothing prefabs");

            // Create wardrobe data asset
            CreateWardrobeDataAsset();
        }

        private static void CreateWardrobeDataAsset()
        {
            Debug.Log("[GENIES] Creating wardrobe data asset...");

            // Create a ScriptableObject for wardrobe data
            var wardrobeData = ScriptableObject.CreateInstance<NAAD.Wardrobe.WardrobeData>();
            wardrobeData.name = "WardrobeData";

            // Add clothing items
            string clothingFolder = $"{OutputFolder}/Clothing";
            string[] prefabGuids = AssetDatabase.FindAssets("t:Prefab", new[] { clothingFolder });

            foreach (string guid in prefabGuids)
            {
                string path = AssetDatabase.GUIDToAssetPath(guid);
                var prefab = AssetDatabase.LoadAssetAtPath<GameObject>(path);
                if (prefab != null)
                {
                    wardrobeData.clothingItems.Add(new NAAD.Wardrobe.WardrobeItem
                    {
                        name = prefab.name,
                        prefab = prefab,
                        category = GetClothingCategory(prefab.name),
                        price = GetClothingPrice(prefab.name)
                    });
                }
            }

            // Save wardrobe data
            string dataPath = $"{OutputFolder}/WardrobeData.asset";
            AssetDatabase.CreateAsset(wardrobeData, dataPath);

            Debug.Log($"[GENIES] Created wardrobe data asset with {wardrobeData.clothingItems.Count} items");
        }

        private static string GetClothingCategory(string itemName)
        {
            // Simple category detection based on name
            if (itemName.ToLower().Contains("shirt") || itemName.ToLower().Contains("top"))
                return "Top";
            if (itemName.ToLower().Contains("pants") || itemName.ToLower().Contains("trousers"))
                return "Bottom";
            if (itemName.ToLower().Contains("dress") || itemName.ToLower().Contains("gown"))
                return "Dress";
            if (itemName.ToLower().Contains("shoe") || itemName.ToLower().Contains("boot"))
                return "Footwear";
            if (itemName.ToLower().Contains("hat") || itemName.ToLower().Contains("cap"))
                return "Headwear";
            if (itemName.ToLower().Contains("jacket") || itemName.ToLower().Contains("coat"))
                return "Outerwear";
            return "Accessory";
        }

        private static int GetClothingPrice(string itemName)
        {
            // Simple price based on category
            var category = GetClothingCategory(itemName);
            switch (category)
            {
                case "Dress": return 5000;
                case "Outerwear": return 3000;
                case "Top": return 2000;
                case "Bottom": return 2000;
                case "Footwear": return 1500;
                case "Headwear": return 1000;
                default: return 1000;
            }
        }
    }
}
