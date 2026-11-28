# GENIES Fashion Assets Integration for NAAD

## Overview

NAAD's character wardrobe system uses GENIES fashion assets for clothing customization. This document covers the extraction, organization, and integration of these assets.

## Asset Sources

### GENIES Fashion Kit
- **Source**: `C:\Users\user\Downloads\genies_fashionKit.fbx` (46 MB)
- **Destination**: `Assets/NAAD/Content/Fashion/genies_fashionKit.fbx`
- **Contents**: 3D clothing models (shirts, pants, dresses, shoes, accessories)

### Supporting Files
- `genies_mannequin_guides.fbx` - Fitting guides and mannequin references
- `GENIES_UNITY.spexp` - Substance export settings
- `GENIES_SPProjectTemplate_01.spt` - Substance Painter project
- `genies_tools.zip` - GENIES utilities
- `hdr_nuke_05_neutral.hdr` - HDR environment lighting

## Extraction Process

### Automated Extraction
Run in Unity Editor: **NAAD → Fashion → Extract GENIES Assets**

This will:
1. Load the fashion kit FBX
2. Extract individual clothing items as prefabs
3. Create mannequin guide prefabs
4. Generate URP materials for clothing
5. Create wardrobe data asset

### Manual Steps (if needed)
1. Import FBX files to Unity
2. Configure import settings (Humanoid rig, materials)
3. Extract prefabs for each clothing item
4. Create materials for clothing textures

## Output Structure

```
Assets/NAAD/Content/Fashion/Extracted/
├── Clothing/           # Individual clothing prefabs
│   ├── Shirt_01.prefab
│   ├── Pants_01.prefab
│   ├── Dress_01.prefab
│   └── ...
├── MannequinGuides/    # Fitting reference prefabs
│   └── MannequinGuides.prefab
├── Materials/          # URP materials
│   └── ClothingMaterial.mat
└── WardrobeData.asset  # ScriptableObject with clothing catalog
```

## Wardrobe System Integration

### Components
- **WardrobeData**: ScriptableObject containing clothing catalog
- **WardrobeItem**: Individual clothing item data (name, prefab, category, price)
- **PlayerWardrobe**: Runtime component for equipping/unequipping clothing
- **WardrobeUIController**: UI for browsing and purchasing clothing

### Usage
```csharp
// Load wardrobe data
var wardrobeData = Resources.Load<WardrobeData>("WardrobeData");

// Get clothing by category
var tops = wardrobeData.clothingItems.Where(i => i.category == "Top");

// Equip clothing on player
playerWardrobe.EquipItem(clothingItem.prefab);
```

## Clothing Categories

| Category | Examples | Price Range |
|----------|----------|-------------|
| Top | Shirts, blouses | 2,000 NGN |
| Bottom | Pants, skirts | 2,000 NGN |
| Dress | Gowns, dresses | 5,000 NGN |
| Footwear | Shoes, boots | 1,500 NGN |
| Headwear | Hats, caps | 1,000 NGN |
| Outerwear | Jackets, coats | 3,000 NGN |
| Accessory | Jewelry, bags | 1,000 NGN |

## Material Configuration

### URP Lit Material
- **Shader**: Universal Render Pipeline/Lit
- **Smoothness**: 0.3 (fabric-like)
- **Metallic**: 0.0 (non-metallic)
- **Textures**: Albedo, normal, roughness maps from GENIES

### Mobile Optimization
- ASTC texture compression
- LOD for detailed clothing items
- GPU instancing for repeated items

## Integration with NAAD Systems

### Player Customization
- Wardrobe UI for outfit selection
- Purchase system via wallet commands
- Save/load equipped items
- Preview on player character

### NPC Variety
- Clothing categories for different NPC types
- Random outfit assignment
- Scene-based clothing rules

### Store System
- Clothing store SceneAnchor
- Inventory management
- BUY command integration
- Price and category data

## Performance Considerations

### Mobile Optimization
- Use LOD for detailed clothing items
- ASTC texture compression
- GPU instancing for repeated items
- Limit simultaneous clothing items per character

### Memory Management
- Unload unused clothing prefabs
- Stream clothing assets by scene
- Cache frequently used items

## Troubleshooting

### FBX Import Issues
- Ensure Humanoid rig is set correctly
- Check material assignments
- Verify texture paths are correct

### Missing Textures
- Check Substance export settings
- Verify texture file locations
- Regenerate materials if needed

### Performance Issues
- Reduce texture resolution
- Use LOD for complex items
- Optimize material settings

## References

- GENIES Documentation: [GENIES_FASHION_INTEGRATION_PLAN.md](GENIES_FASHION_INTEGRATION_PLAN.md)
- Wardrobe System: `Assets/NAAD/Characters/Player/PlayerWardrobe.cs`
- Wardrobe UI: `Assets/NAAD/UI/Wardrobe/WardrobeUIController.cs`
- Clothing Store: `Assets/NAAD/Gameplay/Clothing/ClothingStoreAnchor.cs`

---

*Generated: 2025-11-28*
*Project: NAIJA AFTER DARK*
*Status: Ready for Unity Editor extraction*
