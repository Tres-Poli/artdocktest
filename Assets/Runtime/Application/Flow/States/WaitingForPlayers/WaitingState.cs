namespace Runtime.Application.Flow.States.WaitingForPlayers
{
    using Cysharp.Threading.Tasks;
    using Infrastructure;
    using Messaging;
    using Messaging.Messages;
    using Shared.Enums;
    using Shared.Patterns.FSM;
    using Unity.Netcode;
    using UnityEngine.SceneManagement;

    public sealed class WaitingState : StateBase
    {
        private readonly NetworkManager _networkManager;
        private readonly ApplicationConfig _appConfig;
        private readonly ISessionService _sessionService;
        private readonly IProducer<ChangeScreenMessage> _changeScreenProd;
        private readonly IProducer<SessionMemberUpdateMessage> _sessionMemberUpdateProd;
        public override int StateId => (int)ApplicationStateType.Waiting;
        
        public WaitingState(NetworkManager networkManager,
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

        public override void Initialize()
        {
            base.Initialize();
            
            _changeScreenProd.Produce(new ChangeScreenMessage
            {
                ScreenType = ScreenType.Waiting
            });

            _networkManager.SceneManager.OnSceneEvent += OnSceneEvent_Callback;
            
            if (_networkManager.IsHost)
            {
                _sessionService.OnGameReady += AllClientReady_Callback;
                _networkManager.SceneManager.LoadScene(_appConfig.GameSceneName, LoadSceneMode.Additive);
            }

            _sessionService.OnSessionMemberUpdate += SessionMemberUpdate_Callback;
        }

        public override void Dispose()
        {
            base.Dispose();
            _sessionService.OnSessionMemberUpdate -= SessionMemberUpdate_Callback;
            if (_networkManager.IsHost)
            {
                _sessionService.OnGameReady -= AllClientReady_Callback;
            }
        }

        private void SessionMemberUpdate_Callback(PlayerData data)
        {
            _sessionMemberUpdateProd.Produce(new SessionMemberUpdateMessage
            {
                Id = data.PlayerId,
                Nickname = data.Name,
                Status = (int)data.Status,
            });
        }

        private void OnSceneEvent_Callback(SceneEvent sceneEvent)
        {
            if (sceneEvent.SceneEventType == SceneEventType.LoadComplete)
            {
                _sessionService.NotifyGameReady();
            }
        }

        private void AllClientReady_Callback()
        {
            DelayGameReadyAsync().Forget();
        }

        private async UniTaskVoid DelayGameReadyAsync()
        {
            await UniTask.Delay(3000);
            Next((int)ApplicationStateType.Game);
        }
    }
}