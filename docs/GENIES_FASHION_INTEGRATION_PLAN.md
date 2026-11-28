# GENIES Fashion Assets Integration Plan for NAAD

**Project:** NAIJA AFTER DARK  
**Date:** 2026-11-28  
**Assets:** GENIES Fashion Kit  
**Target:** Player customization, NPC variety, store purchases

---

## Asset Inventory

### 3D Models
- **genies_fashionKit.fbx** (46MB) - Main fashion clothing models
- **genies_mannequin_guides.fbx** (818KB) - Mannequin fitting guides

### Textures/Materials
- **GENIES_UNITY.spexp** (2.7KB) - Substance Painter export settings
- **GENIES_SPProjectTemplate_01.spt** (6.6MB) - Substance Painter project
- **genies_tools.zip** (12KB) - GENIES tools/utilities

### Environment
- **hdr_nuke_05_neutral.hdr** (4.6MB) - HDR environment map for lighting

---

## Integration Strategy

### Phase 1: Asset Import & Analysis
**Priority:** High  
**Estimated Time:** 2-3 hours

#### Task 1.1: Import 3D Models
1. Copy FBX files to Unity project:
   - `Assets/NAAD/Content/Models/Fashion/` (create folder)
   - `Assets/NAAD/Content/Models/Guides/` (create folder)

2. Configure FBX import settings:
   - Scale Factor: 1.0 (adjust if needed)
   - Animation Type: Humanoid (if rigged) or Generic
   - Materials: Extract textures
   - Normals: Import
   - Tangents: Import

3. Verify compatibility with PlayerRig:
   - Check bone structure compatibility
   - Verify scale matches PlayerRig (1.8m height)
   - Test skinning if characters are rigged

#### Task 1.2: Extract Textures from Substance Files
1. **Option A: Substance Painter** (if installed)
   - Open `GENIES_SPProjectTemplate_01.spt`
   - Export textures for Unity (PNG/TGA format)
   - Import to `Assets/NAAD/Content/Textures/Fashion/`

2. **Option B: Substance Automation Toolkit**
   - Use Substance Automation Toolkit for batch export
   - Configure export settings from `GENIES_UNITY.spexp`
   - Export to Unity-compatible formats

3. **Option C: Manual Extraction**
   - If Substance tools unavailable, use FBX embedded textures
   - Extract from FBX using Blender or FBX2glTF
   - Reimport as Unity textures

#### Task 1.3: HDR Environment Map
1. Import to `Assets/NAAD/Content/Environments/HDR/`
2. Configure as skybox or reflection probe
3. Set as default environment lighting
4. Test with LightingProfileManager integration

---

### Phase 2: Compatibility Analysis
**Priority:** High  
**Estimated Time:** 1-2 hours

#### Task 2.1: Rig Compatibility Check
1. Open `genies_fashionKit.fbx` in Unity
2. Check if models are rigged to standard humanoid bones
3. Verify compatibility with PlayerRig skeleton
4. Document any bone mapping requirements

#### Task 2.2: Scale Verification
1. Compare mannequin guides scale to PlayerRig
2. Ensure clothing fits player character proportions
3. Adjust scale factor if needed

#### Task 2.3: Material Compatibility
1. Check if materials use standard shaders
2. Verify PBR workflow compatibility with URP
3. Test texture import settings

---

### Phase 3: Integration Planning
**Priority:** Medium  
**Estimated Time:** 2-3 hours

#### Task 3.1: Player Customization System
**Use Case:** Allow players to change outfits

**Implementation:**
1. Create `PlayerWardrobe` component:
   - Manages equipped clothing items
   - Handles outfit switching
   - Integrates with save system

2. Create `WardrobeUI`:
   - Display available clothing items
   - Preview on player character
   - Purchase/equip functionality

3. Data structure:
   ```csharp
   public class ClothingItem
   {
       public string Id;
       public string Name;
       public string Category; // top, bottom, shoes, accessory
       public GameObject Prefab;
       public long Price;
       public bool Owned;
       public bool Equipped;
   }
   ```

4. Integration points:
   - Wallet system (purchase clothing)
   - Save system (persist equipped items)
   - SceneAnchor (clothing store interaction)

#### Task 3.2: NPC Clothing Variety
**Use Case:** Different NPCs wear different outfits

**Implementation:**
1. Create `NPCWardrobe` component:
   - Assign clothing prefabs to NPCs
   - Random outfit selection
   - Scene-based clothing rules

2. Clothing categories:
   - Vendor outfits (suya seller, club promoter)
   - Crowd outfits (casual, formal, party)
   - Location-specific (beach wear, club attire)

3. Integration:
   - CrowdPresenceManager (assign outfits to crowd NPCs)
   - NPCDialogueStateMachine (clothing affects dialogue)

#### Task 3.3: Store Purchase System
**Use Case:** Buy clothing at stores

**Implementation:**
1. Create `ClothingStore` SceneAnchor:
   - Location: Nightclub or dedicated store
   - Interaction: Opens wardrobe UI
   - Command: SPEND for clothing purchases

2. Store inventory:
   - JSON configuration of available items
   - Price and category data
   - Seasonal/limited items

3. Command integration:
   - `BUY` command for clothing purchases
   - Inventory management
   - Wallet deduction

---

### Phase 4: Texture/Material Extraction
**Priority:** Medium  
**Estimated Time:** 1-2 hours

#### Task 4.1: Substance Painter Export
If Substance Painter is available:
1. Open `GENIES_SPProjectTemplate_01.spt`
2. Review texture sets and materials
3. Export for Unity:
   - Format: PNG (with alpha) or TGA
   - Resolution: 2048x2048 (or 4096 for hero items)
   - Include: Base Color, Normal, Roughness, Metallic
4. Export to `Assets/NAAD/Content/Textures/Fashion/`

#### Task 4.2: FBX Texture Extraction
If Substance unavailable:
1. Use Blender to import FBX
2. Extract embedded textures
3. Export as PNG/TGA
4. Import to Unity

#### Task 4.3: Material Creation
1. Create Unity materials for each clothing item
2. Use URP/Lit shader for mobile optimization
3. Assign extracted textures
4. Configure for mobile (compressed textures)

---

## File Organization

```
Assets/NAAD/Content/
├── Models/
│   ├── Fashion/
│   │   ├── genies_fashionKit.fbx
│   │   └── [extracted clothing prefabs]
│   └── Guides/
│       └── genies_mannequin_guides.fbx
├── Textures/
│   └── Fashion/
│       ├── [base color textures]
│       ├── [normal maps]
│       ├── [roughness maps]
│       └── [metallic maps]
├── Materials/
│   └── Fashion/
│       └── [Unity materials]
└── Environments/
    └── HDR/
        └── hdr_nuke_05_neutral.hdr
```

---

## Technical Requirements

### Unity Import Settings
- **Scale:** Verify 1 unit = 1 meter
- **Rig:** Humanoid (if compatible) or Generic
- **Materials:** Extract and create Unity materials
- **Textures:** ASTC compression for mobile
- **Normals:** Import for proper lighting
- **Tangents:** Import for normal mapping

### URP Compatibility
- Use URP/Lit shader for all clothing materials
- Enable GPU instancing for repeated items
- Optimize texture sizes for mobile (1024-2048px)
- Use texture atlases where possible

### Performance Considerations
- Clothing items should be low-poly (mobile target)
- Use LOD for detailed clothing
- Batch similar materials
- Minimize draw calls

---

## Integration Points

### Existing Systems
1. **PlayerLocomotionController** - Clothing doesn't affect movement
2. **SceneAnchor** - Add clothing store anchors
3. **ICommandService** - Add BUY command for clothing
4. **Wallet System** - Clothing purchases deduct balance
5. **Save System** - Persist equipped clothing
6. **CrowdPresenceManager** - Assign outfits to crowd NPCs

### New Systems Required
1. **PlayerWardrobe** - Manages player clothing
2. **WardrobeUI** - Clothing selection interface
3. **NPCWardrobe** - Manages NPC clothing
4. **ClothingStore** - Store interaction system
5. **ClothingInventory** - Tracks owned items

---

## Testing Checklist

### Import Testing
- [ ] FBX files import without errors
- [ ] Textures extract correctly
- [ ] Materials render properly in URP
- [ ] Scale matches PlayerRig
- [ ] Rig compatibility verified

### Integration Testing
- [ ] Clothing equips on player character
- [ ] Wardrobe UI displays items
- [ ] Purchase system works
- [ ] NPCs display correct outfits
- [ ] Save/load preserves clothing

### Performance Testing
- [ ] Draw calls acceptable on mobile
- [ ] Texture memory within limits
- [ ] Frame rate maintained with clothing
- [ ] No visual artifacts or clipping

---

## Next Steps

### Immediate Actions
1. **Import FBX files** to Unity project
2. **Extract textures** from Substance files (or FBX)
3. **Create Unity materials** for clothing items
4. **Verify compatibility** with PlayerRig

### Short-term (1-2 days)
1. **Create PlayerWardrobe component**
2. **Implement WardrobeUI**
3. **Add clothing store SceneAnchor**
4. **Test clothing purchase flow**

### Medium-term (1 week)
1. **NPC clothing variety**
2. **Crowd outfit assignment**
3. **Save system integration**
4. **Performance optimization**

---

## Risk Assessment

### High Risk
- **Rig incompatibility** - GENIES models may not match PlayerRig bones
- **Texture extraction** - Substance files may require specific tools
- **Performance** - 46MB FBX may contain too many high-poly models

### Medium Risk
- **Scale issues** - Clothing may not fit player proportions
- **Material compatibility** - Custom shaders may not work in URP
- **Integration complexity** - Clothing system touches multiple systems

### Low Risk
- **HDR environment** - Straightforward skybox import
- **Mannequin guides** - Reference only, no gameplay impact

---

## Recommendations

1. **Start with import and analysis** - Verify compatibility before integration
2. **Use Substance Painter if available** - Best texture extraction method
3. **Create clothing prefabs** - Organize models for easy instantiation
4. **Test on mobile early** - Performance is critical for NAAD
5. **Implement incrementally** - Start with player customization, then NPCs

---

**Document Version:** 1.0  
**Last Updated:** 2026-11-28  
**Status:** Planning Complete - Ready for Implementation
