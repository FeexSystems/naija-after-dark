# Facial Animation Implementation Plan for NAAD

**Project:** NAIJA AFTER DARK  
**Date:** 2026-11-28  
**Target NPC:** Tunde (Primary NPC)  
**Approach:** Mixamo facial animations + lip sync

---

## Current State

### Animation Assets
- ✅ 8 body animations exist (Idle, Walk, Run, Retrieve, Hold, Browse, PutAway, Greeting)
- ❌ No facial animations/blend shapes currently
- ❌ No lip sync system implemented

### PlayerRig Analysis
- Rig: Humanoid (PlayerRig.fbx)
- Avatar: PlayerAvatar.asset
- Current animations: Body-only (no facial controls)

---

## Options for Facial Animation

### Option 1: Mixamo Facial Animations (Recommended)

**Pros:**
- Free from Adobe Mixamo
- Compatible with Humanoid rigs
- Easy to integrate
- Pre-made visemes for lip sync

**Cons:**
- Limited facial control
- Requires manual download and import
- May need blend shape adjustment

**Implementation Steps:**
1. Download Mixamo facial animations for Tunde-compatible rig
2. Import into Unity at `Assets/NAAD/Animation/Facial/`
3. Add facial blend shapes to PlayerRig if needed
4. Create facial animation states in Animator Controller
5. Integrate with dialogue system (trigger on dialogue emotion)

### Option 2: Oculus Lip Sync (Free)

**Pros:**
- Free Unity package
- Automatic viseme generation from audio
- Works with any humanoid rig

**Cons:**
- Requires audio recording for each dialogue
- Additional dependency
- May not work well with generated AI dialogue

**Implementation Steps:**
1. Install Oculus Lip Sync package from Unity Package Manager
2. Configure for Tunde character
3. Generate visemes for dialogue audio
4. Integrate with dialogue system

### Option 3: Salsa Lip Sync Suite (Paid)

**Pros:**
- Professional lip sync solution
- Auto-lip sync from audio
- Advanced features (phoneme correction)

**Cons:**
- Paid asset (~$50-100)
- Additional complexity
- May be overkill for current needs

**Implementation Steps:**
1. Purchase from Unity Asset Store
2. Install package
3. Configure for Tunde
4. Integrate with dialogue system

### Option 4: Manual Blend Shapes + Animation (Low Priority)

**Pros:**
- Full control
- No external dependencies

**Cons:**
- Time-consuming
- Requires 3D modeling knowledge
- High maintenance

---

## Recommended Approach: Mixamo + Manual Integration

### Phase 1: Facial Blend Shapes Setup

**Requirements:**
- Tunde character must have facial blend shapes (blendshapes for mouth, eyes, eyebrows)
- If PlayerRig lacks blend shapes, need to:
  1. Check if character has facial mesh
  2. Add blend shapes via 3D modeling tool (Blender, Maya)
  3. Re-import to Unity

**Decision Point:** Need to inspect PlayerRig.fbx for existing blend shapes

### Phase 2: Mixamo Facial Animations

**Download List:**
- Happy/smiling
- Talking (mouth open/close)
- Excited
- Neutral
- Sad (if needed)

**Import Path:** `Assets/NAAD/Animation/Facial/`

### Phase 3: Animator Controller Integration

**Add Facial Layer:**
- New layer "Facial" in PlayerController
- Mask: Facial only (exclude body)
- States: Idle, Happy, Excited, Sad, Talking
- Blend with body animations

### Phase 4: Dialogue Integration

**Trigger Logic:**
- When dialogue starts, trigger "Talking" state
- Based on dialogue emotion, trigger emotion state
- Blend between states based on dialogue duration

**Files to Create:**
- `Assets/NAAD/Animation/Facial/FacialAnimationController.cs`
- `Assets/NAAD/Dialogue/DialogueFacialDriver.cs`

---

## Technical Implementation

### Animator Controller Changes

```csharp
// Add to PlayerController.controller
// Layer: "Facial"
// Mask: FacialMask.mask (create new mask for facial bones only)
// Weight: 1.0
// Blending: Override

// States:
// - FacialIdle (default)
// - FacialHappy
// - FacialExcited
// - FacialSad
// - FacialTalking
```

### Dialogue Integration

```csharp
public class DialogueFacialDriver : MonoBehaviour
{
    private Animator _animator;
    private int _facialLayerIndex;
    
    private void Awake()
    {
        _animator = GetComponent<Animator>();
        _facialLayerIndex = _animator.GetLayerIndex("Facial");
    }
    
    public void PlayDialogueEmotion(string emotion)
    {
        string stateName = $"Facial{emotion}";
        _animator.Play(stateName, _facialLayerIndex, 0f);
    }
    
    public void StartTalking()
    {
        _animator.Play("FacialTalking", _facialLayerIndex, 0f);
    }
    
    public void StopTalking()
    {
        _animator.Play("FacialIdle", _facialLayerIndex, 0f);
    }
}
```

---

## Dependencies

### Required
- PlayerRig with facial blend shapes (needs verification)
- Mixamo account (free Adobe ID)
- Unity Editor access

### Optional
- Oculus Lip Sync package (for automatic visemes)
- 3D modeling software (if blend shapes need to be added)

---

## Timeline

| Task | Duration | Priority |
|------|----------|----------|
| Verify blend shapes exist | 30 min | High |
| Download Mixamo facial animations | 1 hour | High |
| Create facial mask | 30 min | High |
| Add facial layer to controller | 30 min | High |
| Implement DialogueFacialDriver | 2 hours | Medium |
| Integration testing | 2 hours | Medium |

**Total:** ~6 hours (1-2 days with testing)

---

## Decision Points

1. **Blend Shapes Availability:** Need to verify if PlayerRig has facial blend shapes
   - If yes → Proceed with Mixamo approach
   - If no → Need 3D modeling or alternative approach

2. **Lip Sync Method:** Choose between Mixamo visemes or Oculus Lip Sync
   - Mixamo: Simpler, manual control
   - Oculus: Automatic, but requires audio files

3. **Scope:** Start with Tunde only or all NPCs?
   - Recommendation: Tunde first (most dialogue interactions)

---

## Next Steps

1. **Verify PlayerRig blend shapes** (Unity Editor)
   - Select PlayerRig.prefab
   - Check Skinned Mesh Renderer for blend shapes
   - Document available blend shape names

2. **Download Mixamo facial animations** (web)
   - Visit https://www.mixamo.com
   - Search for "facial" or "talking" animations
   - Download compatible with Humanoid rig

3. **Implement facial layer** (Unity Editor)
   - Create FacialMask
   - Add facial layer to PlayerController
   - Import and configure facial animations

4. **Integrate with dialogue** (C# coding)
   - Create DialogueFacialDriver
   - Wire to dialogue system
   - Test with Tunde dialogues

---

## Notes

- Facial animation is **low priority** compared to core gameplay
- Can be deferred until after Gate D/E/F completion
- Mixamo approach is **cost-free** and **proven**
- Lip sync can be added later if needed (Oculus Lip Sync)

---

**Document Status:** Planning Complete  
**Next Action:** Verify blend shapes in Unity Editor  
**Owner:** TBD
