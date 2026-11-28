using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using NAAD.Core.Logging;
using NAAD.Dialogue;
using NAAD.Networking;

namespace NAAD.Services
{
    /// <summary>
    /// Local fallback dialogues for offline capability and network failures.
    /// Provides pre-scripted responses when cloud dialogue is unavailable.
    /// </summary>
    public sealed class FallbackDialogueService : IDialogueService
    {
        private readonly INAADLogger _log;
        private readonly Dictionary<string, List<FallbackEntry>> _fallbacks;
        private readonly Random _random = new Random();

        public FallbackDialogueService(INAADLogger log)
        {
            _log = log ?? throw new ArgumentNullException(nameof(log));
            _fallbacks = new Dictionary<string, List<FallbackEntry>>();
            LoadFallbacks();
        }

        private void LoadFallbacks()
        {
            try
            {
                var asset = UnityEngine.Resources.Load<UnityEngine.TextAsset>("NAAD/Data/FallbackDialogues");
                if (asset != null && !string.IsNullOrEmpty(asset.text))
                {
                    var wrapper = UnityEngine.JsonUtility.FromJson<FallbackDialogueWrapper>(asset.text);
                    if (wrapper != null && wrapper.Entries != null)
                    {
                        foreach (var entry in wrapper.Entries)
                        {
                            var key = $"{entry.NpcId}:{entry.Context}";
                            if (!_fallbacks.ContainsKey(key))
                            {
                                _fallbacks[key] = new List<FallbackEntry>();
                            }
                            _fallbacks[key].Add(entry);
                        }
                        _log.Info("FallbackDialogue", $"Loaded {_fallbacks.Count} fallback dialogue contexts");
                    }
                }
                else
                {
                    _log.Warn("FallbackDialogue", "No fallback dialogues file found");
                }
            }
            catch (Exception ex)
            {
                _log.Error("FallbackDialogue", $"Failed to load fallback dialogues: {ex.Message}");
            }
        }

        public async Task<DialogueResult?> GreetAsync(string npcId)
        {
            var entry = GetRandomFallback(npcId, "greet");
            if (entry != null)
            {
                return new DialogueResult
                {
                    Success = true,
                    NpcId = npcId,
                    NpcName = entry.NpcName,
                    Dialogue = GetRandomDialogue(entry),
                    Emotion = entry.Emotion,
                    DialogueMode = "FALLBACK"
                };
            }
            return null;
        }

        public async Task<DialogueResult?> TalkToTundeAsync(string playerMessage, string requestId)
        {
            // For AI fallback, use error context or generic responses
            var entry = GetRandomFallback(Supabase.SupabaseDialogueService.TundeId, "error");
            if (entry != null)
            {
                return new DialogueResult
                {
                    Success = true,
                    NpcId = Supabase.SupabaseDialogueService.TundeId,
                    NpcName = "Tunde",
                    Dialogue = GetRandomDialogue(entry),
                    Emotion = entry.Emotion,
                    DialogueMode = "FALLBACK"
                };
            }
            return null;
        }

        public async Task<bool> CommitMemoryAsync(string requestId, string npcId, string type, string summary, float importance)
        {
            // Memory commits cannot be done offline
            _log.Warn("FallbackDialogue", "Cannot commit memory in fallback mode");
            return false;
        }

        public async Task<DialogueNode?> GetDialogueAsync(string npcId)
        {
            var result = await GreetAsync(npcId);
            if (result == null || !result.Success) return null;

            return new DialogueNode
            {
                id = npcId,
                speakerId = result.NpcId,
                text = result.Dialogue,
                responses = new System.Collections.Generic.List<DialogueResponse>()
            };
        }

        public async Task<bool> SendDialogueCommandAsync(string npcId, string playerMessage, int reputationChange, string relationshipFaction, int relationshipChange)
        {
            // Dialogue commands cannot be done offline
            _log.Warn("FallbackDialogue", "Cannot send dialogue command in fallback mode");
            return false;
        }

        private FallbackEntry? GetRandomFallback(string npcId, string context)
        {
            var key = $"{npcId}:{context}";
            if (_fallbacks.TryGetValue(key, out var entries) && entries.Count > 0)
            {
                return entries[_random.Next(entries.Count)];
            }
            return null;
        }

        private string GetRandomDialogue(FallbackEntry entry)
        {
            if (entry.Dialogues != null && entry.Dialogues.Length > 0)
            {
                return entry.Dialogues[_random.Next(entry.Dialogues.Length)];
            }
            return "";
        }
    }

    [System.Serializable]
    public sealed class FallbackEntry
    {
        public string NpcId = "";
        public string NpcName = "";
        public string Context = "";
        public string[] Dialogues = new string[0];
        public string Emotion = "neutral";
    }

    [System.Serializable]
    public sealed class FallbackDialogueWrapper
    {
        public FallbackEntry[] Entries = new FallbackEntry[0];
    }
}
