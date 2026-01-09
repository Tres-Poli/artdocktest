namespace Runtime.Application.Flow.States.WaitingForPlayers
{
    using Infrastructure;
    using Messaging;
    using Messaging.Messages;
    using Shared.Patterns.FSM;
    using Unity.Netcode;

    public sealed class WaitingStateProvider : StateProviderBase<WaitingState>
    {
        private readonly NetworkManager _networkManager;
        private readonly ApplicationConfig _appConfig;
        private readonly ISessionService _sessionService;
        private readonly IProducer<ChangeScreenMessage> _changeScreenProd;
        private readonly IProducer<SessionMemberUpdateMessage> _sessionMemberUpdateProd;
        public override int StateId => (int)ApplicationStateType.Waiting;

        public WaitingStateProvider(NetworkManager networkManager,
            ApplicationConfig appConfig,
            ISessionService sessionService,
            IProducer<ChangeScreenMessage> changeScreenProd,
            IProducer<SessionMemberUpdateMessage> sessionMemberUpdateProd)
        {
            _networkManager = networkManager;
            _appConfig = appConfig;
            _sessionService = sessionService;
            _changeScreenProd = changeScreenProd;
            _sessionMemberUpdateProd = sessionMemberUpdateProd;
        }

        public override WaitingState GetState()
        {
            return new WaitingState(_networkManager, 
                _appConfig, 
                _sessionService, 
                _changeScreenProd, 
                _sessionMemberUpdateProd);
        }
    }
}