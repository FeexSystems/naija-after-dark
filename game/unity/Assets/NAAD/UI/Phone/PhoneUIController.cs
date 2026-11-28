using UnityEngine;
using UnityEngine.UI;
using NAAD.Core.Bootstrap;
using NAAD.Networking;

namespace NAAD.UI.Phone
{
    /// <summary>
    /// Phone UI controller for in-game phone interface.
    /// Provides access to wallet, messages, map, and profile.
    /// </summary>
    public sealed class PhoneUIController : MonoBehaviour
    {
        [Header("UI References")]
        [SerializeField] private GameObject _phoneCanvas;
        [SerializeField] private Button _openPhoneButton;
        [SerializeField] private Button _closePhoneButton;
        [SerializeField] private GameObject _walletPanel;
        [SerializeField] private GameObject _messagesPanel;
        [SerializeField] private GameObject _mapPanel;
        [SerializeField] private GameObject _profilePanel;

        [Header("Wallet UI")]
        [SerializeField] private Text _balanceText;
        [SerializeField] private Text _transactionsText;

        [Header("Messages UI")]
        [SerializeField] private Text _messagesText;
        [SerializeField] private ScrollRect _messagesScrollRect;

        private bool _isPhoneOpen;
        private NAADApplicationRoot Root => NAADApplicationRoot.Instance;

        private void Start()
        {
            if (_openPhoneButton != null)
                _openPhoneButton.onClick.AddListener(OpenPhone);
            
            if (_closePhoneButton != null)
                _closePhoneButton.onClick.AddListener(ClosePhone);

            ClosePhone();
        }

        private void Update()
        {
            // Toggle phone with Tab key
            if (UnityEngine.Input.GetKeyDown(KeyCode.Tab))
            {
                if (_isPhoneOpen) ClosePhone();
                else OpenPhone();
            }
        }

        public void OpenPhone()
        {
            _isPhoneOpen = true;
            if (_phoneCanvas != null)
                _phoneCanvas.SetActive(true);
            
            ShowPanel(_walletPanel);
            RefreshWallet();
            RefreshMessages();
        }

        public void ClosePhone()
        {
            _isPhoneOpen = false;
            if (_phoneCanvas != null)
                _phoneCanvas.SetActive(false);
        }

        public void ShowWallet()
        {
            ShowPanel(_walletPanel);
            RefreshWallet();
        }

        public void ShowMessages()
        {
            ShowPanel(_messagesPanel);
            RefreshMessages();
        }

        public void ShowMap()
        {
            ShowPanel(_mapPanel);
        }

        public void ShowProfile()
        {
            ShowPanel(_profilePanel);
        }

        private void ShowPanel(GameObject panel)
        {
            // Hide all panels
            if (_walletPanel != null) _walletPanel.SetActive(false);
            if (_messagesPanel != null) _messagesPanel.SetActive(false);
            if (_mapPanel != null) _mapPanel.SetActive(false);
            if (_profilePanel != null) _profilePanel.SetActive(false);

            // Show selected panel
            if (panel != null)
                panel.SetActive(true);
        }

        private async void RefreshWallet()
        {
            if (Root == null || Root.Players == null) return;

            var player = await Root.Players.FetchCurrentPlayerAsync();
            if (player != null && _balanceText != null)
            {
                _balanceText.text = $"₦{player.Wallet.Balance:N0}";
            }
        }

        private async void RefreshMessages()
        {
            if (Root == null || Root.Phone == null) return;

            var messages = await Root.Phone.ListMessagesAsync();
            if (messages != null && _messagesText != null)
            {
                string messageText = "";
                foreach (var msg in messages)
                {
                    messageText += $"[{msg.Sender}] {msg.Body}\n\n";
                }
                _messagesText.text = messageText;
                
                // Scroll to bottom
                if (_messagesScrollRect != null)
                {
                    Canvas.ForceUpdateCanvases();
                    _messagesScrollRect.verticalNormalizedPosition = 0f;
                }
            }
        }

        /// <summary>
        /// Send a reply to a message.
        /// </summary>
        public async void SendReply(string messageId, string action)
        {
            if (Root == null || Root.Commands == null) return;

            var cmd = new GameCommand
            {
                RequestId = System.Guid.NewGuid().ToString("N"),
                Type = GameCommandType.PhoneReply,
                Payload = 
                {
                    ["messageId"] = messageId,
                    ["action"] = action.ToUpperInvariant()
                }
            };

            var result = await Root.Commands.ExecuteAsync(cmd);
            if (result.Success)
            {
                RefreshMessages();
            }
        }
    }

    /// <summary>
    /// Wallet app panel for displaying balance and transactions.
    /// </summary>
    public sealed class WalletApp : MonoBehaviour
    {
        [SerializeField] private Text _balanceText;
        [SerializeField] private Text _transactionsText;
        [SerializeField] private Button _refreshButton;

        private NAADApplicationRoot Root => NAADApplicationRoot.Instance;

        private void Start()
        {
            if (_refreshButton != null)
                _refreshButton.onClick.AddListener(Refresh);
        }

        public async void Refresh()
        {
            if (Root == null || Root.Players == null) return;

            var player = await Root.Players.FetchCurrentPlayerAsync();
            if (player != null)
            {
                if (_balanceText != null)
                    _balanceText.text = $"Balance: ₦{player.Wallet.Balance:N0}";

                if (_transactionsText != null)
                {
                    string transactions = "Recent Transactions:\n";
                    foreach (var txn in player.Wallet.RecentTransactions)
                    {
                        transactions += $"• {txn.Description}: ₦{txn.Amount:N0}\n";
                    }
                    _transactionsText.text = transactions;
                }
            }
        }
    }

    /// <summary>
    /// Messages app panel for displaying NPC messages.
    /// </summary>
    public sealed class MessagesApp : MonoBehaviour
    {
        [SerializeField] private Text _messagesText;
        [SerializeField] private ScrollRect _scrollRect;
        [SerializeField] private Button _refreshButton;

        private NAADApplicationRoot Root => NAADApplicationRoot.Instance;

        private void Start()
        {
            if (_refreshButton != null)
                _refreshButton.onClick.AddListener(Refresh);
        }

        public async void Refresh()
        {
            if (Root == null || Root.Phone == null) return;

            var messages = await Root.Phone.ListMessagesAsync();
            if (messages != null && _messagesText != null)
            {
                string messageText = "";
                foreach (var msg in messages)
                {
                    messageText += $"From: {msg.Sender}\n";
                    messageText += $"Time: {msg.Timestamp}\n";
                    messageText += $"{msg.Body}\n";
                    messageText += "─────────────────\n\n";
                }
                _messagesText.text = messageText;

                if (_scrollRect != null)
                {
                    Canvas.ForceUpdateCanvases();
                    _scrollRect.verticalNormalizedPosition = 0f;
                }
            }
        }
    }

    /// <summary>
    /// Map app panel for displaying locations and travel options.
    /// </summary>
    public sealed class MapApp : MonoBehaviour
    {
        [SerializeField] private Button[] _locationButtons;
        [SerializeField] private Text _currentLocationText;

        private NAADApplicationRoot Root => NAADApplicationRoot.Instance;
        private string[] _locationIds = { "suya_spot", "nightclub", "beach" };
        private string[] _locationNames = { "Suya Spot", "Nightclub", "Beach" };

        private void Start()
        {
            if (_locationButtons != null)
            {
                for (int i = 0; i < _locationButtons.Length && i < _locationIds.Length; i++)
                {
                    int index = i;
                    _locationButtons[i].onClick.AddListener(() => TravelToLocation(index));
                }
            }

            RefreshCurrentLocation();
        }

        private async void TravelToLocation(int index)
        {
            if (Root == null || Root.Commands == null) return;
            if (index < 0 || index >= _locationIds.Length) return;

            var cmd = new GameCommand
            {
                RequestId = System.Guid.NewGuid().ToString("N"),
                Type = GameCommandType.Travel,
                Payload = { ["toLocationId"] = _locationIds[index] }
            };

            var result = await Root.Commands.ExecuteAsync(cmd);
            if (result.Success)
            {
                RefreshCurrentLocation();
            }
        }

        private async void RefreshCurrentLocation()
        {
            if (Root == null || Root.World == null) return;

            var worldState = await Root.World.FetchWorldStateAsync();
            if (worldState != null && _currentLocationText != null)
            {
                _currentLocationText.text = $"Current Location: {worldState.CurrentLocation}";
            }
        }
    }
}
