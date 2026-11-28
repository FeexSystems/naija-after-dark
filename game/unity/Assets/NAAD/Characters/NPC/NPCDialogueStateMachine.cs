using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using NAAD.Core.Bootstrap;
using NAAD.Core.Logging;
using NAAD.Dialogue;
using NAAD.Networking;
using UnityEngine;

namespace NAAD.Characters.NPC
{
    /// <summary>
    /// NPC dialogue state machine for managing conversation states and topics.
    /// Handles NPC states: Idle, Conversing, Busy.
    /// </summary>
    public sealed class NPCDialogueStateMachine : MonoBehaviour
    {
        public enum NPCState
        {
            Idle,
            Conversing,
            Busy
        }

        public enum ConversationTopic
        {
            Greeting,
            LocationInfo,
            ActivitySuggestions,
            Rumors,
            Transaction,
            Farewell
        }

        [Header("Configuration")]
        [SerializeField] private string _npcId;
        [SerializeField] private string _npcName;
        [SerializeField] private float _conversationCooldown = 5f;

        [Header("State")]
        [SerializeField] private NPCState _currentState = NPCState.Idle;
        [SerializeField] private ConversationTopic _currentTopic = ConversationTopic.Greeting;
        [SerializeField] private float _stateTimer;
        [SerializeField] private float _cooldownTimer;

        public NPCState CurrentState => _currentState;
        public ConversationTopic CurrentTopic => _currentTopic;
        public string NpcId => _npcId;
        public string NpcName => _npcName;
        public bool CanInteract => _currentState == NPCState.Idle && _cooldownTimer <= 0f;

        public event Action<NPCState> StateChanged;
        public event Action<ConversationTopic> TopicChanged;

        private NAADApplicationRoot Root => NAADApplicationRoot.Instance;
        private INAADLogger Log => Root?.Logger;

        private void Update()
        {
            _stateTimer += Time.deltaTime;
            _cooldownTimer = Mathf.Max(0f, _cooldownTimer - Time.deltaTime);
        }

        /// <summary>
        /// Start a conversation with this NPC.
        /// </summary>
        public async Task<bool> StartConversationAsync()
        {
            if (!CanInteract)
            {
                Log?.Warn("NPCDialogue", $"Cannot interact with {_npcName}: state={_currentState}, cooldown={_cooldownTimer}");
                return false;
            }

            SetState(NPCState.Conversing);
            SetTopic(ConversationTopic.Greeting);

            // Get greeting from dialogue service
            if (Root?.Dialogue != null)
            {
                var greeting = await Root.Dialogue.GreetAsync(_npcId);
                if (greeting != null && greeting.Success)
                {
                    Debug.Log($"[NPCDialogue] {_npcName}: {greeting.Dialogue}");
                }
            }

            return true;
        }

        /// <summary>
        /// Send a message to the NPC during conversation.
        /// </summary>
        public async Task<DialogueResult> SendMessageAsync(string playerMessage)
        {
            if (_currentState != NPCState.Conversing)
            {
                Log?.Warn("NPCDialogue", $"Cannot send message: NPC not in conversation state");
                return null;
            }

            if (Root?.Dialogue == null)
            {
                Log?.Error("NPCDialogue", "Dialogue service not available");
                return null;
            }

            // Determine topic based on message content
            UpdateTopicFromMessage(playerMessage);

            // Send to dialogue service
            var result = await Root.Dialogue.TalkToTundeAsync(playerMessage, Guid.NewGuid().ToString("N"));
            
            if (result != null && result.Success)
            {
                Debug.Log($"[NPCDialogue] {_npcName}: {result.Dialogue}");
                
                // Update topic based on response
                if (result.MemoryType != null)
                {
                    UpdateTopicFromMemory(result.MemoryType);
                }
            }

            return result;
        }

        /// <summary>
        /// End the current conversation.
        /// </summary>
        public void EndConversation()
        {
            if (_currentState != NPCState.Conversing)
                return;

            SetTopic(ConversationTopic.Farewell);
            SetState(NPCState.Idle);
            _cooldownTimer = _conversationCooldown;

            Log?.Info("NPCDialogue", $"Conversation ended with {_npcName}");
        }

        /// <summary>
        /// Set NPC to busy state (e.g., when performing an action).
        /// </summary>
        public void SetBusy()
        {
            SetState(NPCState.Busy);
        }

        /// <summary>
        /// Set NPC back to idle from busy state.
        /// </summary>
        public void SetIdle()
        {
            SetState(NPCState.Idle);
            _cooldownTimer = _conversationCooldown;
        }

        private void SetState(NPCState newState)
        {
            if (_currentState == newState) return;

            var oldState = _currentState;
            _currentState = newState;
            _stateTimer = 0f;

            StateChanged?.Invoke(newState);
            Log?.Info("NPCDialogue", $"{_npcName} state: {oldState} → {newState}");
        }

        private void SetTopic(ConversationTopic newTopic)
        {
            if (_currentTopic == newTopic) return;

            var oldTopic = _currentTopic;
            _currentTopic = newTopic;

            TopicChanged?.Invoke(newTopic);
            Log?.Info("NPCDialogue", $"{_npcName} topic: {oldTopic} → {newTopic}");
        }

        private void UpdateTopicFromMessage(string message)
        {
            var lowerMessage = message.ToLowerInvariant();

            if (lowerMessage.Contains("where") || lowerMessage.Contains("location") || lowerMessage.Contains("find"))
            {
                SetTopic(ConversationTopic.LocationInfo);
            }
            else if (lowerMessage.Contains("do") || lowerMessage.Contains("activity") || lowerMessage.Contains("fun"))
            {
                SetTopic(ConversationTopic.ActivitySuggestions);
            }
            else if (lowerMessage.Contains("rumor") || lowerMessage.Contains("heard") || lowerMessage.Contains("news"))
            {
                SetTopic(ConversationTopic.Rumors);
            }
            else if (lowerMessage.Contains("buy") || lowerMessage.Contains("sell") || lowerMessage.Contains("money"))
            {
                SetTopic(ConversationTopic.Transaction);
            }
            else if (lowerMessage.Contains("bye") || lowerMessage.Contains("later") || lowerMessage.Contains("goodbye"))
            {
                SetTopic(ConversationTopic.Farewell);
            }
        }

        private void UpdateTopicFromMemory(string memoryType)
        {
            switch (memoryType?.ToUpperInvariant())
            {
                case "TRANSACTION":
                    SetTopic(ConversationTopic.Transaction);
                    break;
                case "SHARED_EVENT":
                    SetTopic(ConversationTopic.ActivitySuggestions);
                    break;
                case "INTRO":
                    SetTopic(ConversationTopic.Greeting);
                    break;
            }
        }

        /// <summary>
        /// Get a summary of the NPC's current state.
        /// </summary>
        public string GetStateSummary()
        {
            return $"{_npcName}: {_currentState} / {_currentTopic} (cooldown: {_cooldownTimer:F1}s)";
        }
    }
}
