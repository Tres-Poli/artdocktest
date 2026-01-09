namespace Runtime.UI.Lobby
{
    using System;
    using System.Collections.Generic;
    using Messaging;
    using Messaging.Messages;
    using Unity.Netcode;
    using UnityEngine;
    using UnityEngine.UI;

    public sealed class LobbyScreen : ScreenBase
    {
        [SerializeField] private Transform _lobbyPlayerRoot;
        [SerializeField] private Button _startGameButton;

        private Dictionary<ulong, LobbyPlayer> _lobbyPlayers = new();

        private UIConfig _config;
        private NetworkManager _networkManager;
        private IProducer<StartGameMessage> _startGameProd;
        private ISubscriber<SessionMemberUpdateMessage> _sessionMemberUpdateSub;

        private void StartButtonClicked()
        {
            _startGameProd.Produce(new StartGameMessage());
        }

        private void PlayersDataUpdate_Callback(SessionMemberUpdateMessage message)
        {
            if (!_lobbyPlayers.TryGetValue(message.Id, out var lobbyPlayer))
            {
                lobbyPlayer = Instantiate(_config.LobbyPlayerPrefab, _lobbyPlayerRoot, false).GetComponent<LobbyPlayer>();
                _lobbyPlayers.Add(message.Id, lobbyPlayer);
            }
            
            lobbyPlayer.SetName(message.Nickname);
            lobbyPlayer.SetColor(Color.green);
        }
        
        public void Initialize(UIConfig config,
            NetworkManager networkManager, 
            IProducer<StartGameMessage> startGameProd,
            ISubscriber<SessionMemberUpdateMessage> sessionMemberUpdateSub)
        {
            _config = config;
            _networkManager = networkManager;
            _startGameProd = startGameProd;
            _sessionMemberUpdateSub = sessionMemberUpdateSub;
            
            _disposables.Add(_sessionMemberUpdateSub.Subscribe(PlayersDataUpdate_Callback));
            if (_networkManager.IsHost)
            {
                _startGameButton.gameObject.SetActive(true);
                _startGameButton.enabled = true;
                _startGameButton.onClick.AddListener(StartButtonClicked);
            }
            else
            {
                _startGameButton.enabled = false;
            }
        }

        public override void Dispose()
        {
            _startGameButton.onClick.RemoveAllListeners();
            base.Dispose();
        }
    }
}