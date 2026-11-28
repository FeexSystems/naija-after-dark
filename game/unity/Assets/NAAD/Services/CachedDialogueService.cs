using System;
using System.Threading.Tasks;
using NAAD.Core.Logging;
using NAAD.Dialogue;
using NAAD.Networking;

namespace NAAD.Services
{
    /// <summary>
    /// Cached dialogue service that wraps IDialogueService with in-memory caching.
    /// Reduces latency and API costs by caching common NPC responses.
    /// Falls back to local dialogues when cloud service is unavailable.
    /// </summary>
    public sealed class CachedDialogueService : IDialogueService
    {
        private readonly IDialogueService _innerService;
        private readonly FallbackDialogueService _fallback;
        private readonly DialogueCache _cache;
        private readonly INAADLogger _log;

        public CachedDialogueService(IDialogueService innerService, INAADLogger log)
        {
            _innerService = innerService ?? throw new ArgumentNullException(nameof(innerService));
            _log = log ?? throw new ArgumentNullException(nameof(log));
            _fallback = new FallbackDialogueService(log);
            _cache = new DialogueCache();
        }

        public async Task<DialogueResult?> GreetAsync(string npcId)
        {
            // Greetings are usually static per NPC, so cache them with a longer TTL
            var context = "greet";
            if (_cache.TryGet(npcId, context, out var cached))
            {
                _log.Info("DialogueCache", $"Cache hit for greet {npcId}");
                return new DialogueResult
                {
                    Success = true,
                    NpcId = cached.NpcId,
                    Dialogue = cached.Dialogue,
                    Emotion = cached.Emotion,
                    DialogueMode = "DETERMINISTIC"
                };
            }

            var result = await _innerService.GreetAsync(npcId);
            if (result != null && result.Success)
            {
                _cache.Set(npcId, context, result.Dialogue, result.Emotion, TimeSpan.FromHours(6));
                _log.Info("DialogueCache", $"Cached greet for {npcId}");
            }
            return result;
        }

        public async Task<DialogueResult?> TalkToTundeAsync(string playerMessage, string requestId)
        {
            // For AI dialogue, cache based on player message hash
            var context = $"talk:{requestId}:{playerMessage.GetHashCode()}";
            
            if (_cache.TryGet(Supabase.SupabaseDialogueService.TundeId, context, out var cached))
            {
                _log.Info("DialogueCache", $"Cache hit for Tunde dialogue");
                return new DialogueResult
                {
                    Success = true,
                    NpcId = cached.NpcId,
                    NpcName = "Tunde",
                    Dialogue = cached.Dialogue,
                    Emotion = cached.Emotion,
                    DialogueMode = "AI"
                };
            }

            var result = await _innerService.TalkToTundeAsync(playerMessage, requestId);
            if (result != null && result.Success)
            {
                _cache.Set(Supabase.SupabaseDialogueService.TundeId, context, result.Dialogue, result.Emotion, TimeSpan.FromHours(1));
                _log.Info("DialogueCache", $"Cached Tunde dialogue");
            }
            else
            {
                // Fallback to local dialogues if cloud service fails
                _log.Warn("DialogueCache", "Cloud dialogue failed, using fallback");
                result = await _fallback.TalkToTundeAsync(playerMessage, requestId);
            }
            return result;
        }

        public async Task<bool> CommitMemoryAsync(string requestId, string npcId, string type, string summary, float importance)
        {
            // Memory commits are not cached (write operations)
            var result = await _innerService.CommitMemoryAsync(requestId, npcId, type, summary, importance);
            
            // Invalidate cache for this NPC when memory is committed (world state changed)
            if (result)
            {
                _cache.InvalidateNpc(npcId);
                _log.Info("DialogueCache", $"Invalidated cache for {npcId} after memory commit");
            }
            
            return result;
        }

        public async Task<DialogueNode?> GetDialogueAsync(string npcId)
        {
            // Reuse GreetAsync logic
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
            // Dialogue commands are not cached (write operations)
            var result = await _innerService.SendDialogueCommandAsync(npcId, playerMessage, reputationChange, relationshipFaction, relationshipChange);
            
            // Invalidate cache for this NPC when relationship changes
            if (result)
            {
                _cache.InvalidateNpc(npcId);
                _log.Info("DialogueCache", $"Invalidated cache for {npcId} after dialogue command");
            }
            
            return result;
        }

        /// <summary>
        /// Get cache statistics for monitoring.
        /// </summary>
        public CacheStats GetCacheStats()
        {
            return _cache.GetStats();
        }

        /// <summary>
        /// Clear all cached entries (useful for testing or cache reset).
        /// </summary>
        public void ClearCache()
        {
            _cache.Clear();
            _log.Info("DialogueCache", "Cache cleared");
        }
    }
}
