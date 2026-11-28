using System;
using System.Collections.Generic;
using System.Text.Json;
using System.Text.Json.Serialization;

namespace NAAD.Contracts
{
    /// <summary>
    /// DTO-based contracts for type-safe client-server communication.
    /// These contracts ensure data integrity between Unity client and Supabase backend.
    /// </summary>

    #region Command DTOs

    public sealed class TravelCommandDto
    {
        [JsonPropertyName("toLocationId")]
        public string ToLocationId { get; set; } = "";

        [JsonPropertyName("requestId")]
        public string RequestId { get; set; } = "";
    }

    public sealed class SpendCommandDto
    {
        [JsonPropertyName("sku")]
        public string Sku { get; set; } = "";

        [JsonPropertyName("locationId")]
        public string? LocationId { get; set; }

        [JsonPropertyName("requestId")]
        public string RequestId { get; set; } = "";
    }

    public sealed class BuyCommandDto
    {
        [JsonPropertyName("sku")]
        public string Sku { get; set; } = "";

        [JsonPropertyName("quantity")]
        public int Quantity { get; set; } = 1;

        [JsonPropertyName("requestId")]
        public string RequestId { get; set; } = "";
    }

    public sealed class StartNightCommandDto
    {
        [JsonPropertyName("requestId")]
        public string RequestId { get; set; } = "";
    }

    public sealed class CompleteNightCommandDto
    {
        [JsonPropertyName("requestId")]
        public string RequestId { get; set; } = "";
    }

    public sealed class PhoneReplyCommandDto
    {
        [JsonPropertyName("messageId")]
        public string MessageId { get; set; } = "";

        [JsonPropertyName("action")]
        public string Action { get; set; } = "";

        [JsonPropertyName("requestId")]
        public string RequestId { get; set; } = "";
    }

    public sealed class JoinRoomCommandDto
    {
        [JsonPropertyName("roomId")]
        public string RoomId { get; set; } = "";

        [JsonPropertyName("requestId")]
        public string RequestId { get; set; } = "";
    }

    public sealed class LeaveRoomCommandDto
    {
        [JsonPropertyName("requestId")]
        public string RequestId { get; set; } = "";
    }

    public sealed class AttendEventCommandDto
    {
        [JsonPropertyName("eventId")]
        public string EventId { get; set; } = "";

        [JsonPropertyName("requestId")]
        public string RequestId { get; set; } = "";
    }

    public sealed class RelationshipDeltaCommandDto
    {
        [JsonPropertyName("targetId")]
        public string TargetId { get; set; } = "";

        [JsonPropertyName("trust")]
        public int? Trust { get; set; }

        [JsonPropertyName("respect")]
        public int? Respect { get; set; }

        [JsonPropertyName("affection")]
        public int? Affection { get; set; }

        [JsonPropertyName("conflict")]
        public int? Conflict { get; set; }

        [JsonPropertyName("reason")]
        public string? Reason { get; set; }

        [JsonPropertyName("requestId")]
        public string RequestId { get; set; } = "";
    }

    public sealed class SetCareerCommandDto
    {
        [JsonPropertyName("careerId")]
        public string CareerId { get; set; } = "";

        [JsonPropertyName("requestId")]
        public string RequestId { get; set; } = "";
    }

    public sealed class AcceptOpportunityCommandDto
    {
        [JsonPropertyName("opportunityId")]
        public string OpportunityId { get; set; } = "";

        [JsonPropertyName("requestId")]
        public string RequestId { get; set; } = "";
    }

    public sealed class CommitMemoryCommandDto
    {
        [JsonPropertyName("npcId")]
        public string NpcId { get; set; } = "";

        [JsonPropertyName("memoryType")]
        public string MemoryType { get; set; } = "";

        [JsonPropertyName("summary")]
        public string Summary { get; set; } = "";

        [JsonPropertyName("importance")]
        public float Importance { get; set; } = 0.5f;

        [JsonPropertyName("requestId")]
        public string RequestId { get; set; } = "";
    }

    public sealed class SetWorldPeriodCommandDto
    {
        [JsonPropertyName("period")]
        public string Period { get; set; } = "";

        [JsonPropertyName("requestId")]
        public string RequestId { get; set; } = "";
    }

    #endregion

    #region Response DTOs

    public sealed class CommandResponseDto
    {
        [JsonPropertyName("requestId")]
        public string RequestId { get; set; } = "";

        [JsonPropertyName("success")]
        public bool Success { get; set; }

        [JsonPropertyName("errorCode")]
        public string? ErrorCode { get; set; }

        [JsonPropertyName("errorMessage")]
        public string? ErrorMessage { get; set; }

        [JsonPropertyName("payload")]
        public Dictionary<string, string>? Payload { get; set; }
    }

    public sealed class PlayerDto
    {
        [JsonPropertyName("id")]
        public string Id { get; set; } = "";

        [JsonPropertyName("displayName")]
        public string DisplayName { get; set; } = "";

        [JsonPropertyName("wallet")]
        public WalletDto Wallet { get; set; } = new();

        [JsonPropertyName("currentLocation")]
        public string CurrentLocation { get; set; } = "";

        [JsonPropertyName("career")]
        public string? Career { get; set; }

        [JsonPropertyName("relationships")]
        public Dictionary<string, RelationshipDto> Relationships { get; set; } = new();
    }

    public sealed class WalletDto
    {
        [JsonPropertyName("balance")]
        public long Balance { get; set; }

        [JsonPropertyName("currency")]
        public string Currency { get; set; } = "NGN";

        [JsonPropertyName("recentTransactions")]
        public List<TransactionDto> RecentTransactions { get; set; } = new();
    }

    public sealed class TransactionDto
    {
        [JsonPropertyName("id")]
        public string Id { get; set; } = "";

        [JsonPropertyName("description")]
        public string Description { get; set; } = "";

        [JsonPropertyName("amount")]
        public long Amount { get; set; }

        [JsonPropertyName("timestamp")]
        public DateTime Timestamp { get; set; }

        [JsonPropertyName("type")]
        public string Type { get; set; } = "";
    }

    public sealed class RelationshipDto
    {
        [JsonPropertyName("trust")]
        public int Trust { get; set; }

        [JsonPropertyName("respect")]
        public int Respect { get; set; }

        [JsonPropertyName("affection")]
        public int Affection { get; set; }

        [JsonPropertyName("loyalty")]
        public int Loyalty { get; set; }

        [JsonPropertyName("conflict")]
        public int Conflict { get; set; }
    }

    public sealed class WorldClockDto
    {
        [JsonPropertyName("gameDate")]
        public string GameDate { get; set; } = "";

        [JsonPropertyName("gameTime")]
        public string GameTime { get; set; } = "";

        [JsonPropertyName("period")]
        public string Period { get; set; } = "DAY";

        [JsonPropertyName("nightlifeLevel")]
        public int NightlifeLevel { get; set; } = 50;

        [JsonPropertyName("minutesSinceMidnight")]
        public int MinutesSinceMidnight { get; set; }

        [JsonPropertyName("weather")]
        public string Weather { get; set; } = "clear";

        [JsonPropertyName("success")]
        public bool Success { get; set; }
    }

    public sealed class NightSummaryDto
    {
        [JsonPropertyName("nightId")]
        public string NightId { get; set; } = "";

        [JsonPropertyName("spent")]
        public long Spent { get; set; }

        [JsonPropertyName("transactions")]
        public int Transactions { get; set; }

        [JsonPropertyName("peopleMet")]
        public int PeopleMet { get; set; }

        [JsonPropertyName("newConnection")]
        public string? NewConnection { get; set; }

        [JsonPropertyName("trust")]
        public int Trust { get; set; }

        [JsonPropertyName("moment")]
        public string? Moment { get; set; }

        [JsonPropertyName("success")]
        public bool Success { get; set; }
    }

    public sealed class DialogueResponseDto
    {
        [JsonPropertyName("requestId")]
        public string RequestId { get; set; } = "";

        [JsonPropertyName("success")]
        public bool Success { get; set; }

        [JsonPropertyName("response")]
        public DialogueContentDto? Response { get; set; }

        [JsonPropertyName("errorCode")]
        public string? ErrorCode { get; set; }

        [JsonPropertyName("errorMessage")]
        public string? ErrorMessage { get; set; }
    }

    public sealed class DialogueContentDto
    {
        [JsonPropertyName("dialogue")]
        public string Dialogue { get; set; } = "";

        [JsonPropertyName("emotion")]
        public string Emotion { get; set; } = "neutral";

        [JsonPropertyName("intent")]
        public DialogueIntentDto? Intent { get; set; }

        [JsonPropertyName("suggestedRelationshipDelta")]
        public RelationshipDeltaDto? SuggestedRelationshipDelta { get; set; }

        [JsonPropertyName("memoryCandidate")]
        public MemoryCandidateDto? MemoryCandidate { get; set; }
    }

    public sealed class DialogueIntentDto
    {
        [JsonPropertyName("type")]
        public string Type { get; set; } = "NONE";

        [JsonPropertyName("targetId")]
        public string? TargetId { get; set; }
    }

    public sealed class RelationshipDeltaDto
    {
        [JsonPropertyName("trust")]
        public int? Trust { get; set; }

        [JsonPropertyName("respect")]
        public int? Respect { get; set; }

        [JsonPropertyName("affection")]
        public int? Affection { get; set; }

        [JsonPropertyName("conflict")]
        public int? Conflict { get; set; }
    }

    public sealed class MemoryCandidateDto
    {
        [JsonPropertyName("summary")]
        public string Summary { get; set; } = "";

        [JsonPropertyName("importance")]
        public float Importance { get; set; } = 0.5f;

        [JsonPropertyName("type")]
        public string Type { get; set; } = "OTHER";
    }

    #endregion

    #region Contract Validator

    public static class ContractValidator
    {
        private static readonly JsonSerializerOptions _options = new()
        {
            PropertyNameCaseInsensitive = true,
            WriteIndented = false
        };

        public static bool Validate<T>(string json, out T? result)
        {
            try
            {
                result = JsonSerializer.Deserialize<T>(json, _options);
                return result != null;
            }
            catch
            {
                result = default;
                return false;
            }
        }

        public static string Serialize<T>(T obj)
        {
            return JsonSerializer.Serialize(obj, _options);
        }

        public static bool ValidateCommandPayload(string commandType, Dictionary<string, object> payload)
        {
            try
            {
                var json = JsonSerializer.Serialize(payload);
                
                return commandType switch
                {
                    "TRAVEL" => Validate<TravelCommandDto>(json, out _),
                    "SPEND" => Validate<SpendCommandDto>(json, out _),
                    "BUY" => Validate<BuyCommandDto>(json, out _),
                    "START_NIGHT" => Validate<StartNightCommandDto>(json, out _),
                    "COMPLETE_NIGHT" => Validate<CompleteNightCommandDto>(json, out _),
                    "PHONE_REPLY" => Validate<PhoneReplyCommandDto>(json, out _),
                    "JOIN_ROOM" => Validate<JoinRoomCommandDto>(json, out _),
                    "LEAVE_ROOM" => Validate<LeaveRoomCommandDto>(json, out _),
                    "ATTEND_EVENT" => Validate<AttendEventCommandDto>(json, out _),
                    "RELATIONSHIP_DELTA" => Validate<RelationshipDeltaCommandDto>(json, out _),
                    "SET_CAREER" => Validate<SetCareerCommandDto>(json, out _),
                    "ACCEPT_OPPORTUNITY" => Validate<AcceptOpportunityCommandDto>(json, out _),
                    "COMMIT_MEMORY" => Validate<CommitMemoryCommandDto>(json, out _),
                    "SET_WORLD_PERIOD" => Validate<SetWorldPeriodCommandDto>(json, out _),
                    _ => false
                };
            }
            catch
            {
                return false;
            }
        }
    }

    #endregion
}
