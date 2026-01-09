namespace Runtime.Application.Flow.States.Lobby
{
    using Infrastructure;
    using Messaging;
    using Messaging.Messages;
    using Shared.Patterns.FSM;
    using Unity.Netcode;
    using VContainer;

    public sealed class LobbyStateProvider : StateProviderBase<LobbyState>
    {
        private readonly NetworkManager _networkManager;
        private readonly ISessionService _sessionService;
        private readonly ApplicationConfig _appConfig;
        private readonly ISubscriber<StartGameMessage> _startGameSub;
        private readonly ISignalSubscriber<LocalPlayerNicknameMessage> _localPlayerNicknameSub;
        private readonly IProducer<ChangeScreenMessage> _changeScreenProducer;
        private readonly IProducer<SessionMemberUpdateMessage> _sessionMemberUpdateProd;
        private readonly IProducer<SessionMemberDisconnectMessage> _sessionMemberDisconnectProd;

        public override int StateId => (int)ApplicationStateType.Lobby;

        [Inject]
        public LobbyStateProvider(NetworkManager networkManager, 
            ISessionService sessionService, 
            ApplicationConfig appConfig,
            ISignalSubscriber<LocalPlayerNicknameMessage> localPlayerNicknameSub,
            IProducer<ChangeScreenMessage> changeScreenProducer,
            ISubscriber<StartGameMessage> startGameSub,
            IProducer<SessionMemberUpdateMessage> sessionMemberUpdateProd,
            IProducer<SessionMemberDisconnectMessage> sessionMemberDisconnectProd)
        {
            _networkManager = networkManager;
            _sessionService = sessionService;
            _appConfig = appConfig;
            _localPlayerNicknameSub = localPlayerNicknameSub;
            _changeScreenProducer = changeScreenProducer;
            _startGameSub = startGameSub;
            _sessionMemberUpdateProd = sessionMemberUpdateProd;
            _sessionMemberDisconnectProd = sessionMemberDisconnectProd;
        }
        
        public override LobbyState GetState()
        {
            return new LobbyState(_networkManager,
                _sessionService,
                _appConfig,
                _localPlayerNicknameSub,
                _changeScreenProducer,
                _startGameSub, 
                _sessionMemberUpdateProd, 
                _sessionMemberDisconnectProd);
        }
    }
}