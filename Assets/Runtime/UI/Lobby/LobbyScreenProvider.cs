namespace Runtime.UI.Lobby
{
    using Messaging;
    using Messaging.Messages;
    using Shared.Enums;
    using Unity.Netcode;
    using UnityEngine;
    using VContainer;

    public sealed class LobbyScreenProvider : ScreenProviderBase<LobbyScreen>
    {
        private readonly NetworkManager _networkManager;
        private readonly IProducer<StartGameMessage> _startGameProd;
        private readonly ISubscriber<SessionMemberUpdateMessage> _sessionMemberUpdateSub;

        public override ScreenType ScreenType => ScreenType.Lobby;
        
        [Inject]
        public LobbyScreenProvider(UIConfig uiConfig, 
            NetworkManager networkManager, 
            IProducer<StartGameMessage> startGameProd,
            ISubscriber<SessionMemberUpdateMessage> sessionMemberUpdateSub) 
            : base(uiConfig)
        {
            _networkManager = networkManager;
            _startGameProd = startGameProd;
            _sessionMemberUpdateSub = sessionMemberUpdateSub;
        }
        
        public override LobbyScreen GetScreen(Transform root)
        {
            var screen = base.GetScreen(root);
            screen.Initialize(UiConfig, _networkManager, _startGameProd, _sessionMemberUpdateSub);

            return screen;
        }
    }
}