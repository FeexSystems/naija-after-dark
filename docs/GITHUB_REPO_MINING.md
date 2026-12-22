# GitHub Repository Mining Report — NAAD

Date: 2026-12-21
Scope: 7 repositories evaluated for extractable value to NAIJA AFTER DARK
(Unity 6000.6.5f1, URP, Android-first, Supabase/PostgreSQL authoritative backend,
Gemini AI via edge functions, server-authoritative command model).

---

## Executive Summary

| # | Repository | Verdict | Value Extracted |
|---|------------|---------|-----------------|
| 1 | Unity-Technologies/com.unity.netcode.gameobjects | **DEFER** | Design reference only — NAAD is single-player server-auth |
| 2 | watson-developer-cloud/unity-sdk | **REJECT** | IBM Watson is superseded; Gemini already integrated server-side |
| 3 | heroiclabs/nakama-unity | **REFERENCE** | Chat/social/storage API patterns mapped to Supabase |
| 4 | elringus/unity-google-drive | **ADOPT** | Cloud save backup — package added to manifest + adapter written |
| 5 | alttester/AltTester-Unity-SDK | **TEST-ONLY** | UI automation strategy documented (GPL-3.0 — do NOT vendor) |
| 6 | zs9024/UnityRTC | **REJECT** | Redundant — `com.unity.services.vivox` already installed |
| 7 | Unity-Technologies/com.unity.services.samples.matchplay | **REJECT** | Deprecated sample; Unity Gaming Services not used by NAAD |

---

## 1. com.unity.netcode.gameobjects — Netcode for GameObjects (2.3k★)

**What it is:** Official Unity high-level netcode SDK (HLAPI) for
GameObject/MonoBehaviour multiplayer — NetworkObject, NetworkVariable,
RPCs, NetworkTransform, host-client topology.

**NAAD fit:** NAAD is a single-player life-sim. All authoritative state lives in
Supabase/PostgreSQL; the client is explicitly untrusted and only sends commands.
Realtime multiplayer (visiting friends' parties, shared nightclub instances)
would be a Gate-level architectural decision, not an asset import.

**Valuables extracted:**
- **Ownership/authority model** — maps cleanly onto NAAD's existing
  server-authoritative command pattern if multiplayer is ever added:
  `NetworkVariable` ≈ world-state polling, `ServerRpc` ≈ `naad_execute_command`.
- **NetworkTransform interpolation patterns** — useful reference if crowd NPCs
  ever need smooth replicated motion.

**Action:** None installed. Revisit only if a multiplayer gate is approved.
Documented here so the evaluation isn't repeated.

---

## 2. watson-developer-cloud/unity-sdk — IBM Watson Unity SDK (563★)

**What it is:** C# client SDKs for IBM Watson services (Conversation, Discovery,
Tone Analyzer, NLU, Visual Recognition) targeting Unity/VR.

**NAAD fit:** Poor. NAAD's AI boundary is Gemini → Supabase Edge Function →
Postgres. Watson would require a second AI provider, client-side credentials
(violates the trust model — API keys must stay server-side), and IBM has largely
moved Watson Conversation to watsonx.

**Valuables extracted:**
- **Service-client structure pattern** — coroutine/Task wrappers around REST
  calls with credential injection via a settings ScriptableObject. NAAD's
  `SupabaseHttp` + `SupabaseConfig` already implements this pattern correctly.
- Confirms NAAD's architecture choice: keep AI calls server-side only.

**Action:** Rejected. No code extracted.

---

## 3. heroiclabs/nakama-unity — Nakama Client SDK (504★)

**What it is:** Unity client for Nakama game server — auth, storage, chat,
social (friends/groups), leaderboards, matchmaking, realtime socket.

**NAAD fit:** Nakama is a *replacement* backend, not a complement. NAAD already
has Supabase covering auth, Postgres world state, edge functions, and
`com.unity.services.leaderboards` is already in `manifest.json`. Installing
Nakama would create a second source of truth — direct violation of the
server-authoritative single-backend model.

**Valuables extracted (API design reference for Supabase edge functions):**
- **Chat channel model** — Nakama's `channel_id` join/leave/presence pattern is
  a good template for a future `naad_chat` edge function (nightclub floor chat,
  DM with NPCs like Tunde).
- **Storage objects with version metadata** — mirrors what NAAD needs for
  player save blobs; Supabase `storage` bucket + `updated_at` gives the same.
- **Leaderboard write-through pattern** — client submits score → server
  validates → writes authoritative row. Same shape as `naad_execute_command`.

**Action:** Not installed. API surface documented as reference for future
Supabase edge functions (`chat`, `leaderboard`, `save-sync`).

---

## 4. elringus/unity-google-drive — Google Drive SDK (424★) ✅ ADOPTED

**What it is:** Full Google Drive v3 API client for Unity — auth (browser/URI
scheme/loopback), files CRUD, list/search, upload/download, appDataFolder.
MIT license, actively maintained, all platforms incl. Android/iOS/WebGL.

**NAAD fit:** **High.** NAAD is mobile-first; Google Drive gives players a
familiar cloud-save backup for wardrobe items, wallet snapshot metadata,
relationships, and settings — without building custom backup infra. Save data
stays player-owned (their Drive), which fits the untrusted-client model: cloud
save is a *backup/restore convenience*, never authoritative over Supabase state.

**Valuables extracted:**
- Package added to `Packages/manifest.json`:
  `com.elringus.unitygoogledrive` → `https://github.com/elringus/unity-google-drive.git#package` (v0.29.0)
- `Assets/NAAD/Services/CloudSave/ICloudSaveProvider.cs` — provider interface
- `Assets/NAAD/Services/CloudSave/GoogleDriveCloudSaveProvider.cs` — adapter
  implementing save upload/download using verified API surface
  (`GoogleDriveFiles.Create/Download/List`, `GoogleDriveAbout.Get`,
  `UnityGoogleDrive.Data.File`).

**Required manual setup (one-time, per README):**
1. Unity menu: `Edit → Settings → Google Drive`
2. `Create Google Drive API app` → OAuth consent screen → Credentials →
   OAuth client ID (Web application) → add `http://localhost` redirect
3. Download credentials JSON → `Parse generic credentials JSON file`
4. For Android: create iOS-type OAuth client with package name as Bundle ID,
   parse PLIST credentials; PlayServicesResolver auto-resolves .jar/.aar deps
5. **Project settings:** Managed Stripping Level ≤ Low (required or JSON
   parsing breaks in builds)

**Trust-model note:** cloud save is client-side backup only. On restore, treat
Drive data as *hints* — authoritative reconciliation still flows through
`naad_execute_command` / world-state fetch.

---

## 5. alttester/AltTester-Unity-SDK — UI Test Automation (128★)

**What it is:** UI-driven test automation — find objects, tap buttons, read
properties from C#/Python/Robot/Java tests against a running game.

**NAAD fit:** Genuinely useful for testing PhoneUI, WardrobeUI, dialogue
choices, and First Night flow on device — exactly the UI surface NAAD is
building. BUT the Unity-side SDK is **GPL-3.0** — vendoring it into a
commercial game would impose copyleft on the whole project.

**Valuables extracted (strategy, not code):**
- Test via the **external AltTester client** (Python `alttester` pip package)
  driving a development build — the GPL SDK lives only in test builds, never
  shipped. Commercial license available from AltTester if needed later.
- **UI testability pattern to adopt now:** give interactive UI elements stable
  `name`/`Tag` values (e.g., `Phone_WalletTab`, `Wardrobe_EquipButton`,
  `Dialogue_Choice_0`) so any automation tool can find them. Cheap to add during
  UI construction.
- AltTester requires a server component; alternative for CI: Unity Test
  Framework EditMode/PlayMode tests (already partially present in
  `Assets/NAAD/Tests/`).

**Action:** Documented in this report + naming convention recommended.
No code vendored.

---

## 6. zs9024/UnityRTC — WebRTC Voice Chat Demo (121★)

**What it is:** 3-commit demo of WebRTC P2P voice chat for Unity 5.3.3 —
custom native plugins (Android/iOS), Node.js signal server (fork of SkyRTC),
TURN via coturn. Chinese-language docs.

**NAAD fit:** The *feature* (voice chat on the nightclub floor) is
thematically perfect. The *code* is unusable: Unity 5.3 era, unmaintained,
native plugin maintenance burden, and — decisively — **NAAD's manifest already
contains `com.unity.services.vivox` (v16.12.1)**, Unity's production voice
solution with Unity Authentication already installed.

**Valuables extracted:**
- Rejected the repo; instead flagged that **Vivox is the correct path** for
  in-nightclub voice channels (proximity voice, mute per-scene).
- Signal-server pattern (Node + WebSocket heartbeat for dead-peer cleanup) is
  a reasonable reference if a custom signaling layer is ever needed.

**Action:** No install. Vivox integration is a future gate item.

---

## 7. com.unity.services.samples.matchplay — Matchmaking Sample (108★)

**What it is:** End-to-end Unity Matchmaker + Multiplay sample — ticket
configuration, allocation payloads, server build orchestration.

**NAAD fit:** Repo itself is marked **DEPRECATED** — Unity recommends the
Dedicated Game Server sample / Multiplayer Services package instead. NAAD has
no Unity Gaming Services matchmaking and no multiplayer.

**Valuables extracted:**
- **Ticket attribute payload pattern** — `key/value attributes + string
  filters` for matchmaking is a decent schema reference if NAAD ever adds
  "find a crew / join event" social matchmaking via Supabase.
- Nothing else transferable.

**Action:** Rejected. No install.

---

## Files Created / Modified

| Path | Change |
|------|--------|
| `Packages/manifest.json` | +`com.elringus.unitygoogledrive` git dependency |
| `Assets/NAAD/Services/CloudSave/ICloudSaveProvider.cs` | New — provider interface |
| `Assets/NAAD/Services/CloudSave/GoogleDriveCloudSaveProvider.cs` | New — Drive upload/download adapter |
| `docs/GITHUB_REPO_MINING.md` | This report |

## Follow-ups

1. Reopen Unity → let UPM resolve `com.elringus.unitygoogledrive` → fix any
   compile errors in `GoogleDriveCloudSaveProvider` (API verified against
   `Assets/Runtime/Test/` upstream, but package version drift possible).
2. Complete Google Cloud OAuth setup (steps in §4) before cloud save works.
3. Adopt UI `name`/`Tag` convention for AltTester-compatible testability.
4. Vivox voice-chat gate: proximity voice in Nightclub scene.
