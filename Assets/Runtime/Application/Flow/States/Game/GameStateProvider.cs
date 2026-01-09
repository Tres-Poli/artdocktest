namespace Runtime.Application.Flow.States.Game
{
    using InputInfrastructure;
    using Messaging;
    using Messaging.Messages;
    using Shared.Patterns.FSM;
    using Unity.Netcode;
    using UnityEngine;

    public sealed class GameStateProvider : StateProviderBase<GameState>
    {
        private readonly NetworkManager _networkManager;
        private readonly Camera _camera;
        private readonly IInputService _inputService;
        private readonly IProducer<ChangeScreenMessage> _changeScreenProd;
        public override int StateId => (int)ApplicationStateType.Game;

        public GameStateProvider(NetworkManager networkManager,
            Camera camera,
            IInputService inputService,
            IProducer<ChangeScreenMessage> changeScreenProd)
        {
            _networkManager = networkManager;
            _camera = camera;
            _inputService = inputService;
            _changeScreenProd = changeScreenProd;
        }
        
        public override GameState GetState()
        {
            return new GameState(_networkManager, _camera, _inputService, _changeScreenProd);
        }
    }
}