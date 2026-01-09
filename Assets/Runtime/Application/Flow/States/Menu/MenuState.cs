namespace Runtime.Application.ApplicationStates.States.Menu
{
    using Flow;
    using Infrastructure;
    using Messaging;
    using Messaging.Messages;
    using Shared.Enums;
    using Shared.Patterns.FSM;
    using Unity.Netcode;

    public sealed class MenuState : StateBase
    {
        private readonly NetworkManager _networkManager;
        private readonly IProducer<ChangeScreenMessage> _changeScreenProd;
        private readonly ISubscriber<StartNetworkMessage> _startNetworkMessage;
        public override int StateId => (int)ApplicationStateType.Initialize;

        public MenuState(NetworkManager networkManager, 
            IProducer<ChangeScreenMessage> changeScreenProd,
            ISubscriber<StartNetworkMessage> startNetworkMessage)
        {
            _networkManager = networkManager;
            _changeScreenProd = changeScreenProd;
            _startNetworkMessage = startNetworkMessage;
        }
        
        public override void Initialize()
        {
            _networkManager.OnClientStarted += ClientStarted_Callback;
            _startNetworkMessage.Subscribe(StartNetwork_Callback);
            _changeScreenProd.Produce(new ChangeScreenMessage
            {
                ScreenType = ScreenType.Menu
            });
        }

        public override void Dispose()
        {
            base.Dispose();
            _networkManager.OnClientStarted -= ClientStarted_Callback;
        }

        private void ClientStarted_Callback()
        {
            Next((int)ApplicationStateType.Lobby);
        }

        private void StartNetwork_Callback(StartNetworkMessage message)
        {
            if (message.IsHost)
            {
                _networkManager.StartHost();
            }
            else
            {
                _networkManager.StartClient();
            }
        }
    }
}