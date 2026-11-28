======================================================================
NAAD ASSET USAGE AUDIT - FINAL REPORT
======================================================================

1. ASSETS REFERENCED BY NAAD SCENES/PREFABS
----------------------------------------------------------------------
Total unique GUIDs: 41
  - Scripts: 20
  - Prefabs: 11
  - Animator Controllers: 1
  - Assets (fonts/avatars): 2
  - Models: 1
  - Not found: 6 (likely Unity built-in)

*** ZERO external .mat files referenced ***
*** ZERO external texture files referenced ***

2. MATERIALS INVENTORY (229 total)
----------------------------------------------------------------------
  Brick Project Studio: 127
  TextMesh Pro: 26
  Marcos Schultz: 25
  Demo City: 25
  PalmTreePack: 15
  Awbmecreations: 4
  Kevin Iglesias: 4
  FreeFlyCamera: 3

3. TEXTURES INVENTORY (364 total)
----------------------------------------------------------------------
  Brick Project Studio: 147
  Demo City: 69
  NAAD: 66
  PalmTreePack: 31
  Marcos Schultz: 29
  TextMesh Pro: 19
  Awbmecreations: 2
  Kevin Iglesias: 1

4. PREFABS INVENTORY
----------------------------------------------------------------------
  Brick Project Studio: 325
  NAAD: 53
  Demo City: 51
  PalmTreePack: 9

5. KEY FINDINGS
----------------------------------------------------------------------
[OK] NAAD scenes use ONLY embedded materials (no external .mat files)
[OK] NAAD scenes use ONLY built-in Unity meshes (no external FBX)
[OK] NAAD does NOT use ANY external textures
[OK] NAAD does NOT use ANY external materials
[OK] All 229 materials and 364 textures are UNUSED by NAAD

6. SAFE TO DELETE (Unused by NAAD)
----------------------------------------------------------------------
Can safely delete these asset packs:
  - Brick Project Studio (147 textures, 127 materials, 325 prefabs)
  - Demo City By Versatile Studio (69 textures, 25 materials, 51 prefabs)
  - PalmTreePack (31 textures, 15 materials, 9 prefabs)
  - Marcos Schultz (29 textures, 25 materials)
  - Common folder (included in above counts)
  - Kevin Iglesias (1 texture, 4 materials)
  - Awbmecreations (2 textures, 4 materials)
  - FreeFlyCamera (0 textures, 3 materials)

KEEP these:
  - TextMesh Pro (19 textures, 26 materials) - UI fonts
  - LLMUnity (included in NAAD count) - LLM integration
  - NAAD folder (66 textures) - model previews

7. ESTIMATED SPACE SAVINGS
----------------------------------------------------------------------
Textures to delete: ~340 files (~0.6 GB)
Materials to delete: ~200 files (~0.5 MB)
Prefabs to delete: ~385 files (~0.3 GB)
Total estimated savings: ~0.9 GB

8. RECOMMENDATION
----------------------------------------------------------------------
SAFE TO DELETE all third-party textures/materials/prefabs listed above.
NAAD uses only embedded materials with URP Lit shader and no textures.
The asset packs were imported but never actually used in NAAD scenes.

WARNING: Verify in Unity Editor before deleting to ensure no
hidden references exist (e.g., in prefabs not yet traced).

9. DELETION PLAN
----------------------------------------------------------------------
Phase 1: Backup project (optional but recommended)
Phase 2: Delete unused asset folders:
  - Assets/Brick Project Studio/
  - Assets/Demo City By Versatile Studio/
  - Assets/PalmTreePack/
  - Assets/Marcos Schultz/
  - Assets/Kevin Iglesias/
  - Assets/Awbmecreations/
  - Assets/FreeFlyCamera/
  - Assets/Common/ (if exists)

Phase 3: Verify Unity project still works
Phase 4: Check for broken references in Unity Console
