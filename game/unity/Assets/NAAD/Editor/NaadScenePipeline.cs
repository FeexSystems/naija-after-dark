using System;
using System.Collections.Generic;
using System.Linq;
using NAAD.Core.Bootstrap;
using NAAD.World;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.SceneManagement;

namespace NAAD.Editor
{
    /// <summary>
    /// Gate B / Prompt 1 — build NAAD Apartment + CityStreet scenes and validate registry.
    /// Updated to use extracted assets from external packs.
    /// </summary>
    public static class NaadScenePipeline
    {
        // Original third-party prefabs (kept for reference)
        private const string StructurePrefab =
            "Assets/Brick Project Studio/Apartment Kit/_Prefabs/Structures/Structure 01.prefab";
        private const string DemoCityPrefab =
            "Assets/Versatile Studio Assets/Demo City By Versatile Studio/Prefabs/demo_city_by_versatile_studio.prefab";
        private const string MidHousePrefab =
            "Assets/Versatile Studio Assets/Demo City By Versatile Studio/Prefabs/mid_house_1.prefab";
        private const string OfficePrefab =
            "Assets/Versatile Studio Assets/Demo City By Versatile Studio/Prefabs/office_building_1.prefab";
        private const string LampPrefab =
            "Assets/Versatile Studio Assets/Demo City By Versatile Studio/Prefabs/lamp_pole_single_orange.prefab";

        // Extracted NAAD assets - Environment
        private const string PalmTreePrefab = "Assets/NAAD/Content/Environment/PalmTrees/Prefabs/1/Palm_1_1.prefab";
        private const string PalmTreeOldPrefab = "Assets/NAAD/Content/Environment/PalmTrees/Prefabs/Old/Palm_1_1.prefab";
        private const string BuildingPrefab = "Assets/NAAD/Content/Environment/Buildings/Prefabs/mid_house_1.prefab";
        private const string OfficeBuildingPrefab = "Assets/NAAD/Content/Environment/Buildings/Prefabs/office_building_1.prefab";
        private const string LampPostPrefab = "Assets/NAAD/Content/Environment/Buildings/Prefabs/lamp_pole_single_orange.prefab";

        // Extracted NAAD assets - Vehicles
        private const string CarPrefab = "Assets/NAAD/Content/Vehicles/Prefabs/Classic Car_9.prefab";
        private const string HatchbackPrefab = "Assets/NAAD/Content/Vehicles/Prefabs/Hatchback Car_15.prefab";
        private const string VanPrefab = "Assets/NAAD/Content/Vehicles/Prefabs/N Van_10.prefab";

        // Extracted NAAD assets - Furniture & Props
        private const string BarCabinetPrefab = "Assets/NAAD/Content/Furniture/Bar/WineCabinet/BarCabinet_Apt_01.prefab";
        private const string BarCabinetFilledPrefab = "Assets/NAAD/Content/Furniture/Bar/WineCabinet/BarCabinet_Apt_01_Filled Variant.prefab";
        private const string DrinkingGlassPrefab = "Assets/NAAD/Content/Props/Kitchen/DrinkingGlass_01.prefab";
        private const string WineBottlePrefab = "Assets/NAAD/Content/Props/Bar/wine bottle 04_Low Poly.prefab";
        private const string TablePrefab = "Assets/NAAD/Content/Furniture/LivingRoom/Table_Dining_Apt_01.prefab";
        private const string ChairPrefab = "Assets/NAAD/Content/Furniture/LivingRoom/Chair_Apt_01.prefab";

        // Gate B Phase 1 — NAAD-authored Environment placeholders.
        private const string RdSurfaceAsphaltPrefab = "Assets/NAAD/Prefabs/Environment/RdSurfaceAsphalt.prefab";
        private const string StrSidewalkStraightPrefab = "Assets/NAAD/Prefabs/Environment/StrSidewalkStraight.prefab";
        private const string SyuStandStructurePrefab = "Assets/NAAD/Prefabs/Environment/SyuStandStructure.prefab";
        private const string SyuGrillOpenPrefab = "Assets/NAAD/Prefabs/Environment/SyuGrillOpen.prefab";
        private const string NclEntranceDoorLargePrefab = "Assets/NAAD/Prefabs/Environment/NclEntranceDoorLarge.prefab";
        private const string NclStagePlatformPrefab = "Assets/NAAD/Prefabs/Environment/NclStagePlatform.prefab";

        [MenuItem("NAAD/Scenes/Build Apartment And CityStreet")]
        public static void BuildApartmentAndCityStreet()
        {
            EnsureFolders();
            BuildApartmentScene();
            BuildCityStreetScene();
            BuildSuyaSpotScene();
            BuildNightclubScene();
            BuildBeachScene();
            EnsureBuildSettings();
            ValidateScenes();
            Debug.Log("[NAAD][Scenes] Apartment + CityStreet + SuyaSpot + Nightclub + Beach built and validated.");
        }

        [MenuItem("NAAD/Scenes/Validate Registered Scenes")]
        public static void ValidateScenesMenu() => ValidateScenes();

        public static void ValidateScenes()
        {
            var errors = new List<string>();
            ValidateSceneFile(NaadSceneNames.BootstrapPath, errors);
            ValidateSceneFile(NaadSceneNames.ApartmentPath, errors);
            ValidateSceneFile(NaadSceneNames.CityStreetPath, errors);
            ValidateSceneFile(NaadSceneNames.SuyaSpotPath, errors);
            ValidateSceneFile(NaadSceneNames.NightclubPath, errors);
            ValidateSceneFile(NaadSceneNames.BeachPath, errors);

            ValidateBuildEntry(0, NaadSceneNames.BootstrapPath, errors);
            ValidateBuildContains(NaadSceneNames.ApartmentPath, errors);
            ValidateBuildContains(NaadSceneNames.CityStreetPath, errors);
            ValidateBuildContains(NaadSceneNames.SuyaSpotPath, errors);
            ValidateBuildContains(NaadSceneNames.NightclubPath, errors);
            ValidateBuildContains(NaadSceneNames.BeachPath, errors);

            ValidateAnchors(NaadSceneNames.ApartmentPath, requireSpawn: true, requireExit: true, errors);
            ValidateAnchors(NaadSceneNames.CityStreetPath, requireSpawn: true, requireExit: true, errors);
            ValidateAnchors(NaadSceneNames.SuyaSpotPath, requireSpawn: true, requireExit: true, errors);
            ValidateAnchors(NaadSceneNames.NightclubPath, requireSpawn: true, requireExit: true, errors);
            ValidateAnchors(NaadSceneNames.BeachPath, requireSpawn: true, requireExit: true, errors);

            if (errors.Count > 0)
                throw new Exception("NAAD scene validation failed:\n - " + string.Join("\n - ", errors));

            Debug.Log("[NAAD][Scenes] Validation passed for Bootstrap, Apartment, CityStreet, SuyaSpot, Nightclub, Beach.");
        }

        [MenuItem("NAAD/Scenes/Validate Vendor Intake")]
        public static void ValidateVendorIntakeMenu() => ValidateVendorIntake();

        /// <summary>
        /// Non-fatal vendor intake check (see Content/ASSET_INTAKE_MAPPING.md).
        /// Now validates extracted NAAD assets instead of original vendor packs.
        /// </summary>
        public static void ValidateVendorIntake()
        {
            var extractedAssets = new[]
            {
                "Assets/NAAD/Content/Environment/PalmTrees",
                "Assets/NAAD/Content/Environment/Buildings",
                "Assets/NAAD/Content/Vehicles",
                "Assets/NAAD/Content/Furniture",
                "Assets/NAAD/Content/Props"
            };

            var missingAssets = extractedAssets.Where(p => !AssetDatabase.IsValidFolder(p)).ToList();
            var scenePrefabs = new[] { PalmTreePrefab, BuildingPrefab, CarPrefab, BarCabinetPrefab, TablePrefab };
            var missingPrefabs = scenePrefabs.Where(p => AssetDatabase.LoadAssetAtPath<GameObject>(p) == null).ToList();

            if (missingAssets.Count == 0 && missingPrefabs.Count == 0)
            {
                Debug.Log("[NAAD][Intake] Extracted assets OK: all folders and scene prefabs present.");
                return;
            }

            foreach (var asset in missingAssets)
                Debug.LogWarning($"[NAAD][Intake] Missing extracted asset folder: {asset}");
            foreach (var prefab in missingPrefabs)
                Debug.LogWarning($"[NAAD][Intake] Missing scene prefab: {prefab}");

            Debug.LogWarning(
                $"[NAAD][Intake] Extracted assets incomplete ({extractedAssets.Length - missingAssets.Count}/{extractedAssets.Length} folders, " +
                $"{scenePrefabs.Length - missingPrefabs.Count}/{scenePrefabs.Length} scene prefabs). " +
                "Run asset extraction pipeline if needed.");
        }

        [MenuItem("NAAD/Scenes/Validate Vendor Intake (Strict)")]
        public static void ValidateVendorIntakeStrictMenu() => ValidateVendorIntakeStrict();

        /// <summary>
        /// Strict full-art gate. Unlike ValidateVendorIntake, this fails when extracted assets
        /// or scene-critical prefabs are missing.
        /// </summary>
        public static void ValidateVendorIntakeStrict()
        {
            var extractedAssets = new[]
            {
                "Assets/NAAD/Content/Environment/PalmTrees",
                "Assets/NAAD/Content/Environment/Buildings",
                "Assets/NAAD/Content/Vehicles",
                "Assets/NAAD/Content/Furniture",
                "Assets/NAAD/Content/Props"
            };

            var scenePrefabs = new[] { PalmTreePrefab, BuildingPrefab, CarPrefab, BarCabinetPrefab, TablePrefab };
            var missingAssets = extractedAssets.Where(p => !AssetDatabase.IsValidFolder(p)).ToList();
            var missingPrefabs = scenePrefabs.Where(p => AssetDatabase.LoadAssetAtPath<GameObject>(p) == null).ToList();

            if (missingAssets.Count == 0 && missingPrefabs.Count == 0)
            {
                Debug.Log("[NAAD][Intake] STRICT PASS: all extracted assets and scene-critical prefabs are present.");
                return;
            }

            foreach (var asset in missingAssets)
                Debug.LogError($"[NAAD][Intake] STRICT FAIL: missing extracted asset folder: {asset}");
            foreach (var prefab in missingPrefabs)
                Debug.LogError($"[NAAD][Intake] STRICT FAIL: missing scene-critical prefab: {prefab}");

            throw new Exception(
                $"NAAD strict asset intake failed ({missingAssets.Count} missing folders, " +
                $"{missingPrefabs.Count} missing prefabs). Re-run asset extraction pipeline.");
        }

        private static void EnsureFolders()
        {
            if (!AssetDatabase.IsValidFolder("Assets/NAAD/Scenes"))
                AssetDatabase.CreateFolder("Assets/NAAD", "Scenes");
            if (!AssetDatabase.IsValidFolder("Assets/NAAD/Prefabs"))
                AssetDatabase.CreateFolder("Assets/NAAD", "Prefabs");
            if (!AssetDatabase.IsValidFolder("Assets/NAAD/Prefabs/Environment"))
                AssetDatabase.CreateFolder("Assets/NAAD/Prefabs", "Environment");
        }

        private static void BuildApartmentScene()
        {
            var scene = EditorSceneManager.NewScene(NewSceneSetup.EmptyScene, NewSceneMode.Single);
            var root = new GameObject("NAAD_Apartment");

            CreateDirectionalLight(new Vector3(50f, -30f, 0f), new Color(1f, 0.85f, 0.7f), 1.1f);
            CreateGround("ApartmentFloor", new Vector3(0f, 0f, 0f), new Vector3(40f, 1f, 40f), new Color(0.22f, 0.2f, 0.18f));

            // Try to use extracted building prefab first, fallback to original
            var structure = TryInstantiate(BuildingPrefab, root.transform, Vector3.zero, "ApartmentStructure");
            if (structure == null)
            {
                structure = TryInstantiate(StructurePrefab, root.transform, Vector3.zero, "ApartmentStructure");
            }
            if (structure == null)
            {
                // Fallback blockout if no building prefab is available.
                CreateBox("AptShell", root.transform, new Vector3(0f, 1.5f, 0f), new Vector3(10f, 3f, 8f), new Color(0.45f, 0.4f, 0.35f));
            }

            // Add furniture from extracted assets
            TryInstantiate(TablePrefab, root.transform, new Vector3(-2f, 0f, -2f), "DiningTable");
            TryInstantiate(ChairPrefab, root.transform, new Vector3(-2f, 0f, -3f), "DiningChair");
            TryInstantiate(BarCabinetPrefab, root.transform, new Vector3(3f, 0f, -2f), "BarCabinet");

            CreateMainCamera(new Vector3(0f, 1.6f, -4f), Quaternion.Euler(8f, 0f, 0f));

            CreateAnchor("PlayerSpawn", SceneAnchor.AnchorKind.PlayerSpawn,
                NightDistrictIdsSafe("apartment-spawn"), "Apartment Spawn",
                new Vector3(0f, 0.1f, -2f), "");

            CreateAnchor("ExitToStreet", SceneAnchor.AnchorKind.ExitTravel,
                NightDistrictIdsSafe("apartment-exit-street"), "Exit to City Street",
                new Vector3(0f, 0.1f, 4.5f), NaadSceneNames.CityStreet);

            CreateAnchor("PhoneInteract", SceneAnchor.AnchorKind.Interaction,
                NightDistrictIdsSafe("apartment-phone"), "Phone",
                new Vector3(1.5f, 0.1f, -1f), "");

            CreateAnchor("WardrobeInteract", SceneAnchor.AnchorKind.Interaction,
                NightDistrictIdsSafe("apartment-wardrobe"), "Wardrobe",
                new Vector3(-1.8f, 0.1f, 0.5f), "");

            EditorSceneManager.SaveScene(scene, NaadSceneNames.ApartmentPath);
        }

        private static void BuildCityStreetScene()
        {
            var scene = EditorSceneManager.NewScene(NewSceneSetup.EmptyScene, NewSceneMode.Single);
            var root = new GameObject("NAAD_CityStreet");

            CreateDirectionalLight(new Vector3(35f, -40f, 10f), new Color(0.55f, 0.65f, 1f), 0.85f);
            // Warm night fill
            var fill = new GameObject("Fill Light");
            var fillLight = fill.AddComponent<Light>();
            fillLight.type = LightType.Directional;
            fillLight.color = new Color(1f, 0.55f, 0.25f);
            fillLight.intensity = 0.35f;
            fill.transform.rotation = Quaternion.Euler(15f, 140f, 0f);

            CreateGround("StreetAsphalt", Vector3.zero, new Vector3(80f, 1f, 24f), new Color(0.12f, 0.12f, 0.13f));
            CreateGround("SidewalkNorth", new Vector3(0f, 0.05f, 10f), new Vector3(80f, 1f, 6f), new Color(0.25f, 0.24f, 0.22f));
            CreateGround("SidewalkSouth", new Vector3(0f, 0.05f, -10f), new Vector3(80f, 1f, 6f), new Color(0.25f, 0.24f, 0.22f));

            // Gate B Phase 1 — NAAD-authored Environment placeholders, with
            // blockout fallback so fresh clones still build the scene.
            // Road tiles (8m modules) along the street axis; sidewalks north.
            var roadStartX = -9f;
            for (var i = 0; i < 3; i++)
            {
                var p = new Vector3(roadStartX + i * 8f, 0f, 0f);
                if (TryInstantiate(RdSurfaceAsphaltPrefab, root.transform, p, $"RoadTile_{i}") == null)
                    CreateBox($"RoadTile_{i}_Fallback", root.transform, p + Vector3.up * 0.25f,
                        new Vector3(8f, 0.5f, 6f), new Color(0.12f, 0.12f, 0.13f));
                var sp = new Vector3(roadStartX + i * 8f, 0f, 10f);
                if (TryInstantiate(StrSidewalkStraightPrefab, root.transform, sp, $"SidewalkTile_{i}") == null)
                    CreateBox($"SidewalkTile_{i}_Fallback", root.transform, sp + Vector3.up * 0.1f,
                        new Vector3(8f, 0.2f, 3f), new Color(0.25f, 0.24f, 0.22f));
            }

            // Suya cluster near the suya landmark (8, 0, -4).
            var suyaPos = new Vector3(8f, 0f, -4f);
            if (TryInstantiate(SyuStandStructurePrefab, root.transform, suyaPos, "SuyaStand") == null)
                CreateBox("SuyaStand_Fallback", root.transform, suyaPos + Vector3.up * 1.4f,
                    new Vector3(4f, 2.8f, 4f), new Color(0.55f, 0.35f, 0.12f));
            if (TryInstantiate(SyuGrillOpenPrefab, root.transform, suyaPos + new Vector3(1.2f, 0f, 0.5f), "SuyaGrill") == null)
                CreateBox("SuyaGrill_Fallback", root.transform, suyaPos + new Vector3(1.2f, 0.65f, 0.5f),
                    new Vector3(1f, 0.5f, 0.5f), new Color(0.18f, 0.18f, 0.19f));

            // Nightclub cluster near the club landmark (14, 0, -4).
            var clubPos = new Vector3(14f, 0f, -4f);
            if (TryInstantiate(NclEntranceDoorLargePrefab, root.transform, clubPos + new Vector3(0f, 0f, 3f), "ClubDoors") == null)
                CreateBox("ClubDoors_Fallback", root.transform, clubPos + new Vector3(0f, 1.25f, 3f),
                    new Vector3(3f, 2.5f, 0.3f), new Color(0.35f, 0.55f, 0.75f));
            if (TryInstantiate(NclStagePlatformPrefab, root.transform, clubPos + new Vector3(0f, 0f, -6f), "ClubStage") == null)
                CreateBox("ClubStage_Fallback", root.transform, clubPos + new Vector3(0f, 0.3f, -6f),
                    new Vector3(8f, 0.6f, 4f), new Color(0.30f, 0.22f, 0.16f));

            // Compact street block — use extracted building prefabs
            TryInstantiate(BuildingPrefab, root.transform, new Vector3(-18f, 0f, 14f), "House_A");
            TryInstantiate(BuildingPrefab, root.transform, new Vector3(0f, 0f, 14f), "House_B");
            TryInstantiate(OfficeBuildingPrefab, root.transform, new Vector3(20f, 0f, 16f), "Office_A");
            TryInstantiate(LampPostPrefab, root.transform, new Vector3(-10f, 0f, -8f), "Lamp_A");
            TryInstantiate(LampPostPrefab, root.transform, new Vector3(10f, 0f, -8f), "Lamp_B");

            // Add vehicles from extracted assets
            TryInstantiate(CarPrefab, root.transform, new Vector3(-5f, 0f, -2f), "Car_Parked_A");
            TryInstantiate(HatchbackPrefab, root.transform, new Vector3(5f, 0f, -2f), "Car_Parked_B");
            TryInstantiate(VanPrefab, root.transform, new Vector3(0f, 0f, 8f), "Van_Parked");

            // Optional distant city silhouette if available (kept inactive for mobile budget).
            var city = TryInstantiate(DemoCityPrefab, root.transform, new Vector3(0f, 0f, 60f), "CityBackdrop");
            if (city != null)
            {
                city.SetActive(false);
                city.transform.localScale = Vector3.one * 0.35f;
            }

            CreateMainCamera(new Vector3(0f, 2.2f, -12f), Quaternion.Euler(12f, 0f, 0f));

            CreateAnchor("PlayerSpawn", SceneAnchor.AnchorKind.PlayerSpawn,
                NightDistrictIdsSafe("street-spawn"), "Street Spawn",
                new Vector3(0f, 0.1f, -6f), "");

            CreateAnchor("TravelApartment", SceneAnchor.AnchorKind.ExitTravel,
                NightDistrictIdsSafe("street-to-apartment"), "Enter Apartment",
                new Vector3(-6f, 0.1f, -4f), NaadSceneNames.Apartment);

            CreateAnchor("TravelSuyaMarker", SceneAnchor.AnchorKind.Landmark,
                NightDistrictIdsSafe("street-to-suya"), "Suya Spot (planned)",
                new Vector3(8f, 0.1f, -4f), "");

            CreateAnchor("TravelClubMarker", SceneAnchor.AnchorKind.Landmark,
                NightDistrictIdsSafe("street-to-club"), "Nightclub (planned)",
                new Vector3(14f, 0.1f, -4f), "");

            EditorSceneManager.SaveScene(scene, NaadSceneNames.CityStreetPath);
        }

        private static void EnsureBuildSettings()
        {
            var desired = new[]
            {
                NaadSceneNames.BootstrapPath,
                NaadSceneNames.ApartmentPath,
                NaadSceneNames.CityStreetPath,
                NaadSceneNames.SuyaSpotPath,
                NaadSceneNames.NightclubPath,
                NaadSceneNames.BeachPath
            };

            var scenes = desired
                .Where(p => AssetDatabase.LoadAssetAtPath<SceneAsset>(p) != null)
                .Select(p => new EditorBuildSettingsScene(p, true))
                .ToArray();

            EditorBuildSettings.scenes = scenes;
            AssetDatabase.SaveAssets();
        }

        private static void BuildSuyaSpotScene()
        {
            var scene = EditorSceneManager.NewScene(NewSceneSetup.EmptyScene, NewSceneMode.Single);
            var root = new GameObject("SuyaSpot");
            var content = new GameObject("Content");
            content.transform.SetParent(root.transform, false);
            CreateGround("Ground", new Vector3(0f, 0.52f, 0f), new Vector3(14f, 0.1f, 12f), new Color(0.23f, 0.18f, 0.13f));

            var stand = TryInstantiate(SyuStandStructurePrefab, content.transform, new Vector3(0f, 0f, 0f), "SYU_Stand_Structure");
            if (stand == null)
                CreateBox("SYU_Stand_Structure", content.transform, new Vector3(0f, 1.1f, 0f), new Vector3(4f, 2.2f, 3f), new Color(0.55f, 0.32f, 0.15f));

            var grill = TryInstantiate(SyuGrillOpenPrefab, content.transform, new Vector3(2.6f, 0f, 0.6f), "SYU_Grill_Open");
            if (grill == null)
                CreateBox("SYU_Grill_Open", content.transform, new Vector3(2.6f, 0.55f, 0.6f), new Vector3(1.2f, 0.9f, 0.8f), Color.black);

            // Add props from extracted assets
            TryInstantiate(DrinkingGlassPrefab, content.transform, new Vector3(-1f, 0.8f, 0.4f), "DrinkGlass");
            TryInstantiate(WineBottlePrefab, content.transform, new Vector3(-1.5f, 0.8f, 0.4f), "DrinkBottle");
            TryInstantiate(TablePrefab, content.transform, new Vector3(0f, 0f, 3f), "VendorTable");
            TryInstantiate(ChairPrefab, content.transform, new Vector3(0.5f, 0f, 3f), "VendorChair");

            CreateBox("SYU_Counter", content.transform, new Vector3(-2.6f, 0.55f, 0.4f), new Vector3(1.6f, 1.1f, 0.9f), new Color(0.4f, 0.25f, 0.12f));
            CreateBox("SYU_Seating_Bench_A", content.transform, new Vector3(0f, 0.3f, 3.4f), new Vector3(2.4f, 0.5f, 0.6f), new Color(0.45f, 0.3f, 0.16f));
            CreateBox("SYU_Seating_Bench_B", content.transform, new Vector3(0f, 0.3f, 4.4f), new Vector3(2.4f, 0.5f, 0.6f), new Color(0.45f, 0.3f, 0.16f));
            CreateBox("SYU_Lighting_Warm", content.transform, new Vector3(0f, 2.6f, 1.2f), new Vector3(0.5f, 0.3f, 0.5f), new Color(1f, 0.75f, 0.4f));

            CreateAnchor("Spawn_SuyaSpot", SceneAnchor.AnchorKind.PlayerSpawn, NightDistrictIdsSafe("suya-spot"),
                "Suya Spot Spawn", new Vector3(0f, 0f, -4f), NaadSceneNames.CityStreet);
            CreateAnchor("Exit_SuyaSpot_To_CityStreet", SceneAnchor.AnchorKind.ExitTravel, NightDistrictIdsSafe("suya-spot-exit"),
                "Exit to City Street", new Vector3(0f, 0f, -5f), NaadSceneNames.CityStreet);
            CreateAnchor("Vendor_MamaSeyi", SceneAnchor.AnchorKind.Interaction, "npc.crew.mama-seyi",
                "Mama Seyi", new Vector3(1.2f, 0f, 1.6f), null);
            CreateAnchor("Interact_Grill", SceneAnchor.AnchorKind.Interaction, "syu.grill.open",
                "Charcoal Grill", new Vector3(2.6f, 0f, 0.6f), null);
            CreateAnchor("Interact_Counter", SceneAnchor.AnchorKind.Interaction, "syu.counter.order",
                "Order Counter", new Vector3(-2.6f, 0f, 0.4f), null);

            CreateMainCamera(new Vector3(0f, 2.2f, -7.5f), Quaternion.Euler(12f, 0f, 0f));
            CreateDirectionalLight(new Vector3(50f, -30f, 0f), new Color(1f, 0.85f, 0.6f), 0.9f);
            EditorSceneManager.SaveScene(scene, NaadSceneNames.SuyaSpotPath);
        }

        private static void BuildNightclubScene()
        {
            var scene = EditorSceneManager.NewScene(NewSceneSetup.EmptyScene, NewSceneMode.Single);
            var root = new GameObject("Nightclub");
            var content = new GameObject("Content");
            content.transform.SetParent(root.transform, false);
            CreateGround("Ground", new Vector3(0f, 0.46f, 0f), new Vector3(20f, 0.1f, 16f), new Color(0.1f, 0.08f, 0.14f));

            var entrance = TryInstantiate(NclEntranceDoorLargePrefab, content.transform, new Vector3(0f, 0f, 6f), "NCL_Entrance_Door_Large");
            if (entrance == null)
                CreateBox("NCL_Entrance_Door_Large", content.transform, new Vector3(0f, 1.25f, 6f), new Vector3(3f, 2.5f, 0.4f), new Color(0.6f, 0.1f, 0.4f));

            var stage = TryInstantiate(NclStagePlatformPrefab, content.transform, new Vector3(0f, 0f, -5f), "NCL_Stage_Platform");
            if (stage == null)
                CreateBox("NCL_Stage_Platform", content.transform, new Vector3(0f, 0.3f, -5f), new Vector3(8f, 0.6f, 4f), new Color(0.15f, 0.1f, 0.25f));

            // Add bar furniture from extracted assets
            TryInstantiate(BarCabinetPrefab, content.transform, new Vector3(-6.5f, 0f, -1f), "BarCabinet_Main");
            TryInstantiate(BarCabinetFilledPrefab, content.transform, new Vector3(-6.5f, 0f, 1f), "BarCabinet_Filled");
            TryInstantiate(TablePrefab, content.transform, new Vector3(-4f, 0f, 2f), "BarTable");
            TryInstantiate(ChairPrefab, content.transform, new Vector3(-4f, 0f, 3f), "BarChair");

            // Add props
            TryInstantiate(DrinkingGlassPrefab, content.transform, new Vector3(-6f, 1.1f, 0f), "BarGlass");
            TryInstantiate(WineBottlePrefab, content.transform, new Vector3(-7f, 1.1f, 0f), "BarBottle");

            CreateBox("NCL_Bar_Counter", content.transform, new Vector3(-6.5f, 0.55f, 0f), new Vector3(3.5f, 1.1f, 1.2f), new Color(0.25f, 0.08f, 0.2f));
            CreateBox("NCL_Booth_VIP_A", content.transform, new Vector3(6.5f, 0.5f, -1f), new Vector3(2.5f, 1f, 2.5f), new Color(0.4f, 0.1f, 0.35f));
            CreateBox("NCL_Booth_VIP_B", content.transform, new Vector3(6.5f, 0.5f, 2.5f), new Vector3(2.5f, 1f, 2.5f), new Color(0.4f, 0.1f, 0.35f));
            CreateBox("NCL_Lighting_Neon", content.transform, new Vector3(0f, 3.4f, 0f), new Vector3(6f, 0.3f, 0.6f), new Color(1f, 0f, 0.55f));
            CreateBox("NCL_DanceFloor", content.transform, new Vector3(0f, 0.06f, 0.5f), new Vector3(6f, 0.12f, 5f), new Color(0.12f, 0.05f, 0.2f));

            CreateAnchor("Spawn_Nightclub", SceneAnchor.AnchorKind.PlayerSpawn, NightDistrictIdsSafe("nightclub"),
                "Nightclub Spawn", new Vector3(0f, 0f, 5f), NaadSceneNames.CityStreet);
            CreateAnchor("Exit_Nightclub_To_CityStreet", SceneAnchor.AnchorKind.ExitTravel, NightDistrictIdsSafe("nightclub-exit"),
                "Exit to City Street", new Vector3(0f, 0f, 7f), NaadSceneNames.CityStreet);
            CreateAnchor("Vendor_Emeka", SceneAnchor.AnchorKind.Interaction, "npc.crew.emeka",
                "Emeka", new Vector3(-6.5f, 0f, 1.2f), null);
            CreateAnchor("Interact_Bar", SceneAnchor.AnchorKind.Interaction, "ncl.bar.order",
                "Bar Counter", new Vector3(-6.5f, 0f, 0f), null);
            CreateAnchor("Interact_Stage", SceneAnchor.AnchorKind.Interaction, "ncl.stage.perform",
                "Stage", new Vector3(0f, 0f, -5f), null);

            CreateMainCamera(new Vector3(0f, 2.6f, 10f), Quaternion.Euler(10f, 180f, 0f));
            CreateDirectionalLight(new Vector3(50f, -30f, 0f), new Color(0.7f, 0.4f, 1f), 0.7f);
            EditorSceneManager.SaveScene(scene, NaadSceneNames.NightclubPath);
        }

        private static void BuildBeachScene()
        {
            var scene = EditorSceneManager.NewScene(NewSceneSetup.EmptyScene, NewSceneMode.Single);
            var root = new GameObject("Beach");
            var content = new GameObject("Content");
            content.transform.SetParent(root.transform, false);

            // Sand ground
            CreateGround("SandGround", new Vector3(0f, 0f, 0f), new Vector3(30f, 0.5f, 20f), new Color(0.76f, 0.7f, 0.5f));

            // Water/ocean
            CreateBox("OceanWater", content.transform, new Vector3(0f, -0.5f, 12f), new Vector3(30f, 1f, 10f), new Color(0.1f, 0.4f, 0.7f));

            // Beach elements - use extracted palm trees
            TryInstantiate(PalmTreePrefab, content.transform, new Vector3(8f, 0f, -5f), "PalmTree_A");
            TryInstantiate(PalmTreeOldPrefab, content.transform, new Vector3(-8f, 0f, -4f), "PalmTree_B");
            TryInstantiate(PalmTreePrefab, content.transform, new Vector3(5f, 0f, -3f), "PalmTree_C");

            // Beach furniture
            TryInstantiate(TablePrefab, content.transform, new Vector3(-5f, 0f, -2f), "BeachBarTable");
            TryInstantiate(ChairPrefab, content.transform, new Vector3(-5f, 0f, -1f), "BeachBarChair");
            TryInstantiate(DrinkingGlassPrefab, content.transform, new Vector3(-5f, 1f, -2f), "BeachDrink");

            // Beach chairs (keep as boxes for now)
            CreateBox("BeachChair_A", content.transform, new Vector3(2f, 0.3f, 3f), new Vector3(1.5f, 0.6f, 2f), new Color(0.8f, 0.2f, 0.2f));
            CreateBox("BeachChair_B", content.transform, new Vector3(4f, 0.3f, 3f), new Vector3(1.5f, 0.6f, 2f), new Color(0.2f, 0.6f, 0.2f));
            CreateBox("BonfirePit", content.transform, new Vector3(0f, 0.4f, 6f), new Vector3(2f, 0.8f, 2f), new Color(0.3f, 0.25f, 0.2f));

            // Lighting - warm beach night
            CreateDirectionalLight(new Vector3(60f, -20f, 0f), new Color(1f, 0.9f, 0.7f), 0.8f);

            // Bonfire light
            var bonfireLight = new GameObject("BonfireLight");
            var fireLight = bonfireLight.AddComponent<Light>();
            fireLight.type = LightType.Point;
            fireLight.color = new Color(1f, 0.5f, 0.1f);
            fireLight.intensity = 1.5f;
            fireLight.range = 8f;
            bonfireLight.transform.position = new Vector3(0f, 1f, 6f);

            CreateAnchor("Spawn_Beach", SceneAnchor.AnchorKind.PlayerSpawn, NightDistrictIdsSafe("beach"),
                "Beach Spawn", new Vector3(0f, 0f, -6f), NaadSceneNames.CityStreet);
            CreateAnchor("Exit_Beach_To_CityStreet", SceneAnchor.AnchorKind.ExitTravel, NightDistrictIdsSafe("beach-exit"),
                "Exit to City Street", new Vector3(0f, 0f, -8f), NaadSceneNames.CityStreet);
            CreateAnchor("Interact_BeachBar", SceneAnchor.AnchorKind.Interaction, "beach.bar.drinks",
                "Beach Bar", new Vector3(-5f, 0f, -2f), null);
            CreateAnchor("Interact_Bonfire", SceneAnchor.AnchorKind.Interaction, "beach.bonfire.gather",
                "Bonfire", new Vector3(0f, 0f, 6f), null);

            CreateMainCamera(new Vector3(0f, 3f, -10f), Quaternion.Euler(15f, 0f, 0f));
            EditorSceneManager.SaveScene(scene, NaadSceneNames.BeachPath);
        }

        private static void ValidateSceneFile(string path, List<string> errors)
        {
            if (AssetDatabase.LoadAssetAtPath<SceneAsset>(path) == null)
                errors.Add($"Missing scene asset: {path}");
        }

        private static void ValidateBuildEntry(int index, string path, List<string> errors)
        {
            var scenes = EditorBuildSettings.scenes;
            if (scenes == null || scenes.Length <= index || !scenes[index].enabled || scenes[index].path != path)
                errors.Add($"Build index {index} must be enabled and point to {path}");
        }

        private static void ValidateBuildContains(string path, List<string> errors)
        {
            if (EditorBuildSettings.scenes == null || EditorBuildSettings.scenes.All(s => s.path != path || !s.enabled))
                errors.Add($"Build Settings missing enabled scene: {path}");
        }

        private static void ValidateAnchors(string path, bool requireSpawn, bool requireExit, List<string> errors)
        {
            var scene = EditorSceneManager.OpenScene(path, OpenSceneMode.Single);
            if (!scene.IsValid())
            {
                errors.Add($"Could not open {path}");
                return;
            }

            var anchors = UnityEngine.Object.FindObjectsByType<SceneAnchor>(FindObjectsInactive.Include, FindObjectsSortMode.None);
            if (requireSpawn && anchors.All(a => a.Kind != SceneAnchor.AnchorKind.PlayerSpawn))
                errors.Add($"{path}: missing PlayerSpawn SceneAnchor");
            if (requireExit && anchors.All(a => a.Kind != SceneAnchor.AnchorKind.ExitTravel))
                errors.Add($"{path}: missing ExitTravel SceneAnchor");

            // An anchor whose contentId is not in SceneAnchorCommandMap resolves to no
            // command and is invisible at runtime — the player walks up to a marker and
            // nothing happens. The helper has existed since Gate D but was never called,
            // so this class of dead marker could reach a build silently.
            foreach (var unmapped in NAAD.Gameplay.Interaction.SceneAnchorCommandMap
                         .UnmappedContentIds(anchors))
                errors.Add($"{path}: SceneAnchor contentId '{unmapped}' has no command mapping (SceneAnchorCommandMap)");

            var cam = UnityEngine.Object.FindFirstObjectByType<Camera>();
            if (cam == null || !cam.CompareTag("MainCamera"))
                errors.Add($"{path}: missing Camera tagged MainCamera");
        }

        private static GameObject TryInstantiate(string path, Transform parent, Vector3 pos, string name)
        {
            var prefab = AssetDatabase.LoadAssetAtPath<GameObject>(path);
            if (prefab == null)
            {
                Debug.LogWarning($"[NAAD][Scenes] Prefab not found: {path}");
                return null;
            }

            var go = (GameObject)PrefabUtility.InstantiatePrefab(prefab);
            go.name = name;
            go.transform.SetParent(parent, false);
            go.transform.position = pos;
            return go;
        }

        private static void CreateGround(string name, Vector3 pos, Vector3 scale, Color color)
        {
            var go = GameObject.CreatePrimitive(PrimitiveType.Cube);
            go.name = name;
            go.transform.position = pos;
            go.transform.localScale = scale;
            var renderer = go.GetComponent<Renderer>();
            if (renderer != null)
            {
                var mat = new Material(Shader.Find("Universal Render Pipeline/Lit"));
                mat.color = color;
                renderer.material = mat;
            }
        }

        private static void CreateBox(string name, Transform parent, Vector3 pos, Vector3 scale, Color color)
        {
            var go = GameObject.CreatePrimitive(PrimitiveType.Cube);
            go.name = name;
            go.transform.SetParent(parent, false);
            go.transform.position = pos;
            go.transform.localScale = scale;
            var renderer = go.GetComponent<Renderer>();
            if (renderer != null)
            {
                var mat = new Material(Shader.Find("Universal Render Pipeline/Lit"));
                mat.color = color;
                renderer.material = mat;
            }
        }

        private static void CreateDirectionalLight(Vector3 rotation, Color color, float intensity)
        {
            var lightGO = new GameObject("Directional Light");
            var light = lightGO.AddComponent<Light>();
            light.type = LightType.Directional;
            light.color = color;
            light.intensity = intensity;
            lightGO.transform.rotation = Quaternion.Euler(rotation);
        }

        private static void CreateMainCamera(Vector3 pos, Quaternion rotation)
        {
            var camGO = new GameObject("Main Camera");
            camGO.tag = "MainCamera";
            var cam = camGO.AddComponent<Camera>();
            cam.clearFlags = CameraClearFlags.Skybox;
            camGO.transform.position = pos;
            camGO.transform.rotation = rotation;
        }

        private static void CreateAnchor(string name, SceneAnchor.AnchorKind kind, string contentId, string displayName, Vector3 pos, string targetScene)
        {
            var go = new GameObject(name);
            var anchor = go.AddComponent<SceneAnchor>();
            anchor.Kind = kind;
            anchor.ContentId = contentId;
            anchor.DisplayName = displayName;
            anchor.TargetSceneName = targetScene;
            go.transform.position = pos;
        }

        private static string[] NightDistrictIdsSafe(params string[] ids)
        {
            // Placeholder for night district IDs - replace with actual IDs from world model
            return ids;
        }
    }
}
