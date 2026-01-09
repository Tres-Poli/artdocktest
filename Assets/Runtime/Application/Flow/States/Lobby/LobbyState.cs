namespace Runtime.Application.Flow.States.Lobby
{
    using Cysharp.Threading.Tasks;
    using Infrastructure;
    using Messaging;
    using Messaging.Messages;
    using Shared.Enums;
    using Shared.Patterns.FSM;
    using Unity.Netcode;
    using UnityEngine;
    using UnityEngine.SceneManagement;

    public sealed class LobbyState : StateBase
    {
        public override int StateId => (int)ApplicationStateType.Lobby;

        private readonly NetworkManager _networkManager;
        private readonly IProducer<ChangeScreenMessage> _changeScreenProducer;
        private readonly ISubscriber<StartGameMessage> _startGameSub;
        private readonly IProducer<SessionMemberUpdateMessage> _sessionMemberUpdateProd;
        private readonly IProducer<SessionMemberDisconnectMessage> _sessionMemberDisconnectProd;
        private readonly ISessionService _sessionService;
        private readonly ApplicationConfig _appConfig;
        private readonly ISignalSubscriber<LocalPlayerNicknameMessage> _localPlayerNicknameSub;

        public LobbyState(NetworkManager networkManager, 
            ISessionService sessionService, 
            ApplicationConfig appConfig,
            ISignalSubscriber<LocalPlayerNicknameMessage>  localPlayerNicknameSub,
            IProducer<ChangeScreenMessage> changeScreenProducer,
            ISubscriber<StartGameMessage> startGameSub,
            IProducer<SessionMemberUpdateMessage> sessionMemberUpdateProd,
            IProducer<SessionMemberDisconnectMessage> sessionMemberDisconnectProd)
        {
            _networkManager = networkManager;
            _changeScreenProducer = changeScreenProducer;
            _startGameSub = startGameSub;
            _sessionMemberUpdateProd = sessionMemberUpdateProd;
            _sessionMemberDisconnectProd = sessionMemberDisconnectProd;
            _sessionService = sessionService;
            _appConfig = appConfig;
            _localPlayerNicknameSub = localPlayerNicknameSub;
        }

        public override void Initialize()
        {
            base.Initialize();
            
            _changeScreenProducer.Produce(new ChangeScreenMessage
            {
                ScreenType = ScreenType.Lobby
            });

            if (_networkManager.IsHost)
            {
                _startGameSub.Subscribe(StartGame_Callback);
                
                var sessionObject = Object.Instantiate(_appConfig.NetworkSessionPrefab);
                var no = sessionObject.GetComponent<NetworkObject>();
                no.Spawn();
            }

            if (_localPlayerNicknameSub.HasValue)
            {
                _sessionService.SetLocalPlayerName(_localPlayerNicknameSub.Value.Nickname);
            }

            _sessionService.OnGameStart += GameStarted_Callback;
            _sessionService.OnSessionMemberUpdate += SessionMemberUpdate_Callback;
            _sessionService.OnSessionMemberDisconnect += SessionMemberDisconnect_Callback;
        }

        public override void Dispose()
        {
            base.Dispose();
            _sessionService.OnGameStart -= GameStarted_Callback;
            _sessionService.OnSessionMemberUpdate -= SessionMemberUpdate_Callback;
            _sessionService.OnSessionMemberDisconnect -= SessionMemberDisconnect_Callback;
        }

        private void GameStarted_Callback()
        {
            Debug.Log("Game Started");
            Next((int)ApplicationStateType.Waiting);
        }

        private void StartGame_Callback(StartGameMessage message)
        {
            _sessionService.StartGame();
        }

        private void SessionMemberUpdate_Callback(PlayerData data)
        {
            _sessionMemberUpdateProd.Produce(new SessionMemberUpdateMessage
            {
                Id = data.PlayerId,
                Nickname = data.Name
            });
        }

        private void SessionMemberDisconnect_Callback(ulong id)
        {
            _sessionMemberDisconnectProd.Produce(new SessionMemberDisconnectMessage
            {
                Id = id 
            });
        }
    }
}