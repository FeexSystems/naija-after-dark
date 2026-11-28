using System;
using System.Collections.Generic;

namespace NAAD.Services
{
    /// <summary>
    /// Cache entry for NPC dialogue responses.
    /// </summary>
    public sealed class DialogueCacheEntry
    {
        public string NpcId { get; set; } = "";
        public string ContextHash { get; set; } = "";
        public string Dialogue { get; set; } = "";
        public string Emotion { get; set; } = "";
        public DateTime CachedAt { get; set; }
        public TimeSpan TimeToLive { get; set; } = TimeSpan.FromHours(1);

        public bool IsExpired => DateTime.UtcNow > CachedAt + TimeToLive;
    }

    /// <summary>
    /// In-memory cache for NPC dialogue responses.
    /// Reduces latency and API costs by caching common interactions.
    /// </summary>
    public sealed class DialogueCache
    {
        private readonly Dictionary<string, DialogueCacheEntry> _cache = new Dictionary<string, DialogueCacheEntry>();
        private readonly object _lock = new object();

        private static string GenerateCacheKey(string npcId, string context)
        {
            // Simple hash-based key from NPC ID and context
            var combined = $"{npcId}:{context}";
            var hash = System.Security.Cryptography.SHA256.HashData(
                System.Text.Encoding.UTF8.GetBytes(combined));
            return Convert.ToHexString(hash).Substring(0, 16);
        }

        /// <summary>
        /// Get a cached dialogue entry if it exists and is not expired.
        /// </summary>
        public bool TryGet(string npcId, string context, out DialogueCacheEntry? entry)
        {
            lock (_lock)
            {
                var key = GenerateCacheKey(npcId, context);
                if (_cache.TryGetValue(key, out var cached))
                {
                    if (!cached.IsExpired)
                    {
                        entry = cached;
                        return true;
                    }
                    // Remove expired entry
                    _cache.Remove(key);
                }
            }
            entry = null;
            return false;
        }

        /// <summary>
        /// Store a dialogue response in the cache.
        /// </summary>
        public void Set(string npcId, string context, string dialogue, string emotion, TimeSpan? ttl = null)
        {
            lock (_lock)
            {
                var key = GenerateCacheKey(npcId, context);
                _cache[key] = new DialogueCacheEntry
                {
                    NpcId = npcId,
                    ContextHash = GenerateCacheKey(npcId, context),
                    Dialogue = dialogue,
                    Emotion = emotion,
                    CachedAt = DateTime.UtcNow,
                    TimeToLive = ttl ?? TimeSpan.FromHours(1)
                };
            }
        }

        /// <summary>
        /// Invalidate cache entries for a specific NPC (e.g., when world state changes).
        /// </summary>
        public void InvalidateNpc(string npcId)
        {
            lock (_lock)
            {
                var keysToRemove = new List<string>();
                foreach (var kvp in _cache)
                {
                    if (kvp.Value.NpcId == npcId)
                    {
                        keysToRemove.Add(kvp.Key);
                    }
                }
                foreach (var key in keysToRemove)
                {
                    _cache.Remove(key);
                }
            }
        }

        /// <summary>
        /// Clear all cached entries.
        /// </summary>
        public void Clear()
        {
            lock (_lock)
            {
                _cache.Clear();
            }
        }

        /// <summary>
        /// Get cache statistics.
        /// </summary>
        public CacheStats GetStats()
        {
            lock (_lock)
            {
                int expired = 0;
                foreach (var entry in _cache.Values)
                {
                    if (entry.IsExpired) expired++;
                }
                return new CacheStats
                {
                    TotalEntries = _cache.Count,
                    ValidEntries = _cache.Count - expired,
                    ExpiredEntries = expired
                };
            }
        }
    }

    public sealed class CacheStats
    {
        public int TotalEntries;
        public int ValidEntries;
        public int ExpiredEntries;
    }
}
