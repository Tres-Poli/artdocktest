namespace Runtime.UI.Waiting
{
    using System.Collections.Generic;
    using Application.Infrastructure;
    using Messaging;
    using Messaging.Messages;
    using UnityEngine;

    public sealed class WaitingScreen : ScreenBase
    {
        [SerializeField] private Transform _playersListRoot;

        private UIConfig _uiConfig;
        private ISessionService _sessionService;

        private Dictionary<ulong, WaitingPlayer> _playersMap = new();
        
        public void Initialize(UIConfig uiConfig,
            ISessionService sessionService,
            ISubscriber<SessionMemberUpdateMessage> sessionMemberUpdateSub)
        {
            _uiConfig = uiConfig;
            _sessionService = sessionService;
            _disposables.Add(sessionMemberUpdateSub.Subscribe(SessionMemberUpdate_Callback));

            foreach (var player in _sessionService.GetAllPlayerData())
            {
                UpdateWaitingPlayer(player);
            }
        }

        private void SessionMemberUpdate_Callback(SessionMemberUpdateMessage message)
        {
            UpdateWaitingPlayer(new PlayerData
            {
                PlayerId = message.Id,
                Name = message.Nickname,
                Status = (PlayerStatus)message.Status
            });
        }

        private void UpdateWaitingPlayer(PlayerData playerData)
        {
            if (!_playersMap.TryGetValue(playerData.PlayerId, out var waitingPlayer))
            {
                waitingPlayer = Instantiate(_uiConfig.WaitingPlayerPrefab, _playersListRoot, false).GetComponent<WaitingPlayer>();
                _playersMap.Add(playerData.PlayerId, waitingPlayer);
            }
            
            waitingPlayer.SetName(playerData.Name);
            waitingPlayer.SetStatus(playerData.Status.ToString());
        }
    }
}