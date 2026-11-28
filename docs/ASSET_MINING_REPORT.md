# NAAD Asset Mining Report

## Overview
Analysis of external asset packs for useful textures, materials, and prefabs for NAAD's Nigerian nightlife theme.

## Scene Requirements

### 1. Nightclub Scene (NCL)
**Theme**: Nigerian nightclub with bar, dance floor, DJ booth, neon lights

**Useful Assets Found:**
- **Bar Cabinets** (Brick Project Studio): 8 variants
- **Drinking Glasses** (Brick Project Studio): 2 variants
- **Wine Bottles & Glassware** (Brick Project Studio): 5+ variants
- **Tables** (Brick Project Studio): Dining, coffee, side tables
- **Speaker Sub** (Brick Project Studio): For nightclub audio
- **Wall Wine Rack** (Brick Project Studio): Bar decor
- **Building Lamps** (Versatile Studio): Blue, orange, pink, white (neon effect)
- **Office Buildings** (Versatile Studio): For nightclub exterior

### 2. City Street Scene (STR)
**Theme**: Nigerian city street with vendors, traffic, buildings

**Useful Assets Found:**
- **Low Poly Cars** (Awbmecreations): 10 variants
  - Classic Car, Hatchback, Muscle Car, Van, Police Car, Sport Car
- **Buildings** (Versatile Studio): 20+ variants
  - Mid houses, office buildings, small houses
- **Lamp Poles** (Versatile Studio): Street lighting
- **Factory Buildings** (Versatile Studio): Urban environment

### 3. Beach Scene (BCH)
**Theme**: Nigerian beach with palm trees, vendors, relaxation

**Useful Assets Found:**
- **Palm Trees** (PalmTreePack): 8+ variants
  - Palm_1, Palm_2, Old style palms
- **Ground Textures** (PalmTreePack): Sand, ground materials

### 4. Suya Spot Scene (SYU)
**Theme**: Nigerian street food vendor with grills, seating

**Useful Assets Found:**
- **Grills** (Brick Project Studio): Kitchen props
- **Tables & Stools** (Brick Project Studio): Seating
- **Food Props** (Brick Project Studio): Kitchen items

### 5. Apartment Scene (APT)
**Theme**: Nigerian apartment interior

**Useful Assets Found:**
- **Furniture** (Brick Project Studio): Beds, chairs, tables, cabinets
- **Kitchen Items** (Brick Project Studio): Appliances, utensils
- **Bathroom Items** (Brick Project Studio): Fixtures, accessories
- **Electronics** (Brick Project Studio): TVs, speakers, devices

## Asset Categories

### High Priority (Direct Scene Use)
1. **Palm Trees** → Beach scene
2. **Cars** → City street scene
3. **Bar Furniture** → Nightclub scene
4. **Street Lamps** → City street scene
5. **Buildings** → City street scene

### Medium Priority (Props & Decor)
1. **Drinking Glasses** → Nightclub, Suya spot
2. **Tables & Chairs** → All scenes
3. **Kitchen Items** → Suya spot, Apartment
4. **Wall Decor** → Apartment, Nightclub

### Low Priority (Animations & Tools)
1. **Human Animations** → NPC behavior (Kevin Iglesias)
2. **Camera Controllers** → Development tools (Marcos Schultz, FreeFlyCamera)

## Extraction Plan

### Phase 1: Critical Assets (Scenes)
Copy to `Assets/NAAD/Content/`:
- PalmTreePack → `Assets/NAAD/Content/Environment/PalmTrees/`
- Awbmecreations cars → `Assets/NAAD/Content/Vehicles/`
- Versatile Studio buildings → `Assets/NAAD/Content/Environment/Buildings/`
- Brick Project Studio bar items → `Assets/NAAD/Content/Furniture/Bar/`

### Phase 2: Props & Decor
Copy to `Assets/NAAD/Content/Props/`:
- Drinking glasses, bottles, tables
- Kitchen items, food props
- Wall decor, lighting

### Phase 3: Animations
Copy to `Assets/NAAD/Animation/`:
- Kevin Iglesias human animations for NPCs

## Space Savings Estimate

| Action | Space Saved |
|--------|-------------|
| Extract useful assets | ~50 MB moved to NAAD |
| Delete unused packs | ~316 MB freed |
| **Net savings** | **~266 MB** |

## Recommended Deletions (After Extraction)

### Safe to Delete (~316 MB)
- `Assets/PalmTreePack/` (264 MB) - After extracting palm trees
- `Assets/Kevin Iglesias/` (40 MB) - After extracting animations
- `Assets/Marcos Schultz/` (11 MB) - Camera tools not needed
- `Assets/Awbmecreations/` (1.7 MB) - After extracting cars
- `Assets/FreeFlyCamera/` (609 KB) - Development tool

### Keep (Used by Scene Pipeline)
- `Assets/Brick Project Studio/` (351 MB) - Bar furniture, props
- `Assets/Versatile Studio Assets/` (411 MB) - Buildings, lamps

## Next Steps

1. Extract high-priority assets to NAAD folder
2. Update NAAD scenes to use extracted assets
3. Delete unused asset packs
4. Verify all scenes still work
5. Document asset origins and licenses

---

*Generated: 2025-11-28*
*Project: NAIJA AFTER DARK*
