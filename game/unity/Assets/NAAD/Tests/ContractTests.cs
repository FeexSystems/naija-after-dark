using System;
using System.Collections.Generic;
using System.Text.Json;
using NAAD.Contracts;
using UnityEngine;

namespace NAAD.Tests
{
    /// <summary>
    /// Contract tests for validating DTO serialization and command payload validation.
    /// </summary>
    public static class ContractTests
    {
        private static int _passed = 0;
        private static int _failed = 0;
        private static List<string> _failures = new List<string>();

        /// <summary>
        /// Run all contract tests.
        /// </summary>
        public static void RunAll()
        {
            _passed = 0;
            _failed = 0;
            _failures.Clear();

            TestTravelCommandDto();
            TestSpendCommandDto();
            TestBuyCommandDto();
            TestStartNightCommandDto();
            TestCompleteNightCommandDto();
            TestPhoneReplyCommandDto();
            TestJoinRoomCommandDto();
            TestLeaveRoomCommandDto();
            TestAttendEventCommandDto();
            TestRelationshipDeltaCommandDto();
            TestSetCareerCommandDto();
            TestAcceptOpportunityCommandDto();
            TestCommitMemoryCommandDto();
            TestSetWorldPeriodCommandDto();
            TestPlayerDto();
            TestWalletDto();
            TestWorldClockDto();
            TestNightSummaryDto();
            TestDialogueResponseDto();
            TestCommandPayloadValidation();
            TestResponseValidation();

            Debug.Log($"[ContractTests] {_passed} passed, {_failed} failed");
            if (_failed > 0)
            {
                foreach (var failure in _failures)
                {
                    Debug.LogError($"[ContractTests] FAIL: {failure}");
                }
            }
        }

        private static void Assert(bool condition, string testName, string message = "")
        {
            if (condition)
            {
                _passed++;
                Debug.Log($"[ContractTests] PASS: {testName}");
            }
            else
            {
                _failed++;
                var failure = string.IsNullOrEmpty(message) ? testName : $"{testName}: {message}";
                _failures.Add(failure);
                Debug.LogError($"[ContractTests] FAIL: {failure}");
            }
        }

        private static void TestTravelCommandDto()
        {
            var dto = new TravelCommandDto
            {
                ToLocationId = "suya_spot",
                RequestId = "test-123"
            };

            var json = ContractValidator.Serialize(dto);
            var valid = ContractValidator.Validate<TravelCommandDto>(json, out var result);

            Assert(valid, "TravelCommandDto_Serialization");
            Assert(result?.ToLocationId == "suya_spot", "TravelCommandDto_ToLocationId");
            Assert(result?.RequestId == "test-123", "TravelCommandDto_RequestId");
        }

        private static void TestSpendCommandDto()
        {
            var dto = new SpendCommandDto
            {
                Sku = "SUYA_PLATE",
                LocationId = "suya_spot",
                RequestId = "test-456"
            };

            var json = ContractValidator.Serialize(dto);
            var valid = ContractValidator.Validate<SpendCommandDto>(json, out var result);

            Assert(valid, "SpendCommandDto_Serialization");
            Assert(result?.Sku == "SUYA_PLATE", "SpendCommandDto_Sku");
            Assert(result?.LocationId == "suya_spot", "SpendCommandDto_LocationId");
        }

        private static void TestBuyCommandDto()
        {
            var dto = new BuyCommandDto
            {
                Sku = "CLUB_TICKET",
                Quantity = 2,
                RequestId = "test-789"
            };

            var json = ContractValidator.Serialize(dto);
            var valid = ContractValidator.Validate<BuyCommandDto>(json, out var result);

            Assert(valid, "BuyCommandDto_Serialization");
            Assert(result?.Sku == "CLUB_TICKET", "BuyCommandDto_Sku");
            Assert(result?.Quantity == 2, "BuyCommandDto_Quantity");
        }

        private static void TestStartNightCommandDto()
        {
            var dto = new StartNightCommandDto
            {
                RequestId = "test-start"
            };

            var json = ContractValidator.Serialize(dto);
            var valid = ContractValidator.Validate<StartNightCommandDto>(json, out var result);

            Assert(valid, "StartNightCommandDto_Serialization");
            Assert(result?.RequestId == "test-start", "StartNightCommandDto_RequestId");
        }

        private static void TestCompleteNightCommandDto()
        {
            var dto = new CompleteNightCommandDto
            {
                RequestId = "test-complete"
            };

            var json = ContractValidator.Serialize(dto);
            var valid = ContractValidator.Validate<CompleteNightCommandDto>(json, out var result);

            Assert(valid, "CompleteNightCommandDto_Serialization");
            Assert(result?.RequestId == "test-complete", "CompleteNightCommandDto_RequestId");
        }

        private static void TestPhoneReplyCommandDto()
        {
            var dto = new PhoneReplyCommandDto
            {
                MessageId = "msg-123",
                Action = "GO",
                RequestId = "test-phone"
            };

            var json = ContractValidator.Serialize(dto);
            var valid = ContractValidator.Validate<PhoneReplyCommandDto>(json, out var result);

            Assert(valid, "PhoneReplyCommandDto_Serialization");
            Assert(result?.MessageId == "msg-123", "PhoneReplyCommandDto_MessageId");
            Assert(result?.Action == "GO", "PhoneReplyCommandDto_Action");
        }

        private static void TestJoinRoomCommandDto()
        {
            var dto = new JoinRoomCommandDto
            {
                RoomId = "room-456",
                RequestId = "test-join"
            };

            var json = ContractValidator.Serialize(dto);
            var valid = ContractValidator.Validate<JoinRoomCommandDto>(json, out var result);

            Assert(valid, "JoinRoomCommandDto_Serialization");
            Assert(result?.RoomId == "room-456", "JoinRoomCommandDto_RoomId");
        }

        private static void TestLeaveRoomCommandDto()
        {
            var dto = new LeaveRoomCommandDto
            {
                RequestId = "test-leave"
            };

            var json = ContractValidator.Serialize(dto);
            var valid = ContractValidator.Validate<LeaveRoomCommandDto>(json, out var result);

            Assert(valid, "LeaveRoomCommandDto_Serialization");
            Assert(result?.RequestId == "test-leave", "LeaveRoomCommandDto_RequestId");
        }

        private static void TestAttendEventCommandDto()
        {
            var dto = new AttendEventCommandDto
            {
                EventId = "event-789",
                RequestId = "test-attend"
            };

            var json = ContractValidator.Serialize(dto);
            var valid = ContractValidator.Validate<AttendEventCommandDto>(json, out var result);

            Assert(valid, "AttendEventCommandDto_Serialization");
            Assert(result?.EventId == "event-789", "AttendEventCommandDto_EventId");
        }

        private static void TestRelationshipDeltaCommandDto()
        {
            var dto = new RelationshipDeltaCommandDto
            {
                TargetId = "npc-123",
                Trust = 5,
                Respect = 3,
                Affection = 2,
                Conflict = -1,
                Reason = "Good conversation",
                RequestId = "test-rel"
            };

            var json = ContractValidator.Serialize(dto);
            var valid = ContractValidator.Validate<RelationshipDeltaCommandDto>(json, out var result);

            Assert(valid, "RelationshipDeltaCommandDto_Serialization");
            Assert(result?.TargetId == "npc-123", "RelationshipDeltaCommandDto_TargetId");
            Assert(result?.Trust == 5, "RelationshipDeltaCommandDto_Trust");
            Assert(result?.Respect == 3, "RelationshipDeltaCommandDto_Respect");
        }

        private static void TestSetCareerCommandDto()
        {
            var dto = new SetCareerCommandDto
            {
                CareerId = "career-456",
                RequestId = "test-career"
            };

            var json = ContractValidator.Serialize(dto);
            var valid = ContractValidator.Validate<SetCareerCommandDto>(json, out var result);

            Assert(valid, "SetCareerCommandDto_Serialization");
            Assert(result?.CareerId == "career-456", "SetCareerCommandDto_CareerId");
        }

        private static void TestAcceptOpportunityCommandDto()
        {
            var dto = new AcceptOpportunityCommandDto
            {
                OpportunityId = "opp-789",
                RequestId = "test-opp"
            };

            var json = ContractValidator.Serialize(dto);
            var valid = ContractValidator.Validate<AcceptOpportunityCommandDto>(json, out var result);

            Assert(valid, "AcceptOpportunityCommandDto_Serialization");
            Assert(result?.OpportunityId == "opp-789", "AcceptOpportunityCommandDto_OpportunityId");
        }

        private static void TestCommitMemoryCommandDto()
        {
            var dto = new CommitMemoryCommandDto
            {
                NpcId = "npc-123",
                MemoryType = "FAVOR",
                Summary = "Player helped Tunde with directions",
                Importance = 0.8f,
                RequestId = "test-memory"
            };

            var json = ContractValidator.Serialize(dto);
            var valid = ContractValidator.Validate<CommitMemoryCommandDto>(json, out var result);

            Assert(valid, "CommitMemoryCommandDto_Serialization");
            Assert(result?.NpcId == "npc-123", "CommitMemoryCommandDto_NpcId");
            Assert(result?.MemoryType == "FAVOR", "CommitMemoryCommandDto_MemoryType");
            Assert(result?.Importance == 0.8f, "CommitMemoryCommandDto_Importance");
        }

        private static void TestSetWorldPeriodCommandDto()
        {
            var dto = new SetWorldPeriodCommandDto
            {
                Period = "NIGHT",
                RequestId = "test-period"
            };

            var json = ContractValidator.Serialize(dto);
            var valid = ContractValidator.Validate<SetWorldPeriodCommandDto>(json, out var result);

            Assert(valid, "SetWorldPeriodCommandDto_Serialization");
            Assert(result?.Period == "NIGHT", "SetWorldPeriodCommandDto_Period");
        }

        private static void TestPlayerDto()
        {
            var dto = new PlayerDto
            {
                Id = "player-123",
                DisplayName = "Test Player",
                Wallet = new WalletDto
                {
                    Balance = 75000,
                    Currency = "NGN"
                },
                CurrentLocation = "apartment",
                Career = "promoter"
            };

            var json = ContractValidator.Serialize(dto);
            var valid = ContractValidator.Validate<PlayerDto>(json, out var result);

            Assert(valid, "PlayerDto_Serialization");
            Assert(result?.Id == "player-123", "PlayerDto_Id");
            Assert(result?.DisplayName == "Test Player", "PlayerDto_DisplayName");
            Assert(result?.Wallet.Balance == 75000, "PlayerDto_WalletBalance");
        }

        private static void TestWalletDto()
        {
            var dto = new WalletDto
            {
                Balance = 50000,
                Currency = "NGN",
                RecentTransactions = new List<TransactionDto>
                {
                    new TransactionDto
                    {
                        Id = "txn-1",
                        Description = "Suya purchase",
                        Amount = -25000,
                        Timestamp = DateTime.UtcNow,
                        Type = "SPEND"
                    }
                }
            };

            var json = ContractValidator.Serialize(dto);
            var valid = ContractValidator.Validate<WalletDto>(json, out var result);

            Assert(valid, "WalletDto_Serialization");
            Assert(result?.Balance == 50000, "WalletDto_Balance");
            Assert(result?.RecentTransactions.Count == 1, "WalletDto_TransactionsCount");
        }

        private static void TestWorldClockDto()
        {
            var dto = new WorldClockDto
            {
                GameDate = "2026-11-28",
                GameTime = "22:30",
                Period = "NIGHT",
                NightlifeLevel = 85,
                MinutesSinceMidnight = 1350,
                Weather = "clear",
                Success = true
            };

            var json = ContractValidator.Serialize(dto);
            var valid = ContractValidator.Validate<WorldClockDto>(json, out var result);

            Assert(valid, "WorldClockDto_Serialization");
            Assert(result?.Period == "NIGHT", "WorldClockDto_Period");
            Assert(result?.NightlifeLevel == 85, "WorldClockDto_NightlifeLevel");
        }

        private static void TestNightSummaryDto()
        {
            var dto = new NightSummaryDto
            {
                NightId = "night-123",
                Spent = 25000,
                Transactions = 2,
                PeopleMet = 1,
                NewConnection = "Tunde",
                Trust = 70,
                Moment = "Had a great time at the suya spot",
                Success = true
            };

            var json = ContractValidator.Serialize(dto);
            var valid = ContractValidator.Validate<NightSummaryDto>(json, out var result);

            Assert(valid, "NightSummaryDto_Serialization");
            Assert(result?.Spent == 25000, "NightSummaryDto_Spent");
            Assert(result?.Transactions == 2, "NightSummaryDto_Transactions");
            Assert(result?.PeopleMet == 1, "NightSummaryDto_PeopleMet");
        }

        private static void TestDialogueResponseDto()
        {
            var dto = new DialogueResponseDto
            {
                RequestId = "dialogue-123",
                Success = true,
                Response = new DialogueContentDto
                {
                    Dialogue = "Ah, my guy! Welcome to the neighborhood!",
                    Emotion = "happy",
                    Intent = new DialogueIntentDto
                    {
                        Type = "MAKE_PLAN",
                        TargetId = "beach"
                    },
                    SuggestedRelationshipDelta = new RelationshipDeltaDto
                    {
                        Trust = 2,
                        Respect = 1
                    },
                    MemoryCandidate = new MemoryCandidateDto
                    {
                        Summary = "Player greeted Tunde warmly",
                        Importance = 0.7f,
                        Type = "INTRO"
                    }
                }
            };

            var json = ContractValidator.Serialize(dto);
            var valid = ContractValidator.Validate<DialogueResponseDto>(json, out var result);

            Assert(valid, "DialogueResponseDto_Serialization");
            Assert(result?.Success == true, "DialogueResponseDto_Success");
            Assert(result?.Response?.Dialogue == "Ah, my guy! Welcome to the neighborhood!", "DialogueResponseDto_Dialogue");
            Assert(result?.Response?.Emotion == "happy", "DialogueResponseDto_Emotion");
        }

        private static void TestCommandPayloadValidation()
        {
            // Test valid travel command
            var travelPayload = new Dictionary<string, object>
            {
                ["toLocationId"] = "suya_spot",
                ["requestId"] = "test-123"
            };
            Assert(ContractValidator.ValidateCommandPayload("TRAVEL", travelPayload), "CommandPayload_Travel_Valid");

            // Test invalid travel command (missing required field)
            var invalidTravelPayload = new Dictionary<string, object>
            {
                ["requestId"] = "test-123"
            };
            Assert(!ContractValidator.ValidateCommandPayload("TRAVEL", invalidTravelPayload), "CommandPayload_Travel_Invalid");

            // Test valid spend command
            var spendPayload = new Dictionary<string, object>
            {
                ["sku"] = "SUYA_PLATE",
                ["locationId"] = "suya_spot",
                ["requestId"] = "test-456"
            };
            Assert(ContractValidator.ValidateCommandPayload("SPEND", spendPayload), "CommandPayload_Spend_Valid");

            // Test invalid command type
            Assert(!ContractValidator.ValidateCommandPayload("INVALID_TYPE", travelPayload), "CommandPayload_InvalidType");
        }

        private static void TestResponseValidation()
        {
            // Test valid command response
            var responseJson = JsonSerializer.Serialize(new CommandResponseDto
            {
                RequestId = "test-123",
                Success = true,
                Payload = new Dictionary<string, string>
                {
                    ["balance"] = "50000"
                }
            });

            var valid = ContractValidator.Validate<CommandResponseDto>(responseJson, out var result);
            Assert(valid, "Response_Validation_CommandResponse");
            Assert(result?.Success == true, "Response_CommandResponse_Success");

            // Test invalid JSON
            var invalidJson = "{ invalid json }";
            var invalidValid = ContractValidator.Validate<CommandResponseDto>(invalidJson, out _);
            Assert(!invalidValid, "Response_Validation_InvalidJson");
        }
    }
}
