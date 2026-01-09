namespace Runtime.Application.ApplicationStates.States.Menu
{
    using Flow;
    using Messaging;
    using Messaging.Messages;
    using Shared.Patterns.FSM;
    using Unity.Netcode;
    using VContainer;

    public sealed class MenuStateProvider : StateProviderBase<MenuState>
    {
        public override int StateId => (int)ApplicationStateType.Menu;

        private readonly NetworkManager _networkManager;
        private readonly IProducer<ChangeScreenMessage> _changeScreenProd;
        private readonly ISubscriber<StartNetworkMessage> _startNetworkMessage;

        [Inject]
        public MenuStateProvider(NetworkManager networkManager, 
            IProducer<ChangeScreenMessage> changeScreenProd,
            ISubscriber<StartNetworkMessage> startNetworkMessage)
        {
            _networkManager = networkManager;
            _changeScreenProd = changeScreenProd;
            _startNetworkMessage = startNetworkMessage;
        }

        public override MenuState GetState()
        {
            return new MenuState(_networkManager, _changeScreenProd, _startNetworkMessage);
        }
    }
}