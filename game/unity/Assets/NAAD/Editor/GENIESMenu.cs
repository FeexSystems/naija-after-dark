using UnityEngine;
using UnityEditor;

namespace NAAD.Editor
{
    /// <summary>
    /// Simple GENIES menu items for Unity Editor.
    /// </summary>
    public static class GENIESMenu
    {
        [MenuItem("NAAD/GENIES/Configure Asset Imports")]
        public static void ConfigureAssetImports()
        {
            Debug.Log("[GENIES] Configure Asset Imports clicked");
            // Call the main importer
            GENIESAssetImporter.ConfigureAssetImports();
        }

        [MenuItem("NAAD/GENIES/Create Fashion Materials")]
        public static void CreateFashionMaterials()
        {
            Debug.Log("[GENIES] Create Fashion Materials clicked");
            FashionMaterialCreator.CreateFashionMaterials();
        }

        [MenuItem("NAAD/GENIES/Assign Materials to FBX")]
        public static void AssignMaterialsToFBX()
        {
            Debug.Log("[GENIES] Assign Materials to FBX clicked");
            FashionMaterialCreator.AssignMaterialsToFBX();
        }

        [MenuItem("NAAD/GENIES/Optimize Textures for Mobile")]
        public static void OptimizeTexturesForMobile()
        {
            Debug.Log("[GENIES] Optimize Textures for Mobile clicked");
            FashionMaterialCreator.OptimizeTexturesForMobile();
        }

        [MenuItem("NAAD/GENIES/Create Clothing Prefabs")]
        public static void CreateClothingPrefabs()
        {
            Debug.Log("[GENIES] Create Clothing Prefabs clicked");
            GENIESAssetImporter.CreateClothingPrefabs();
        }
    }
}
