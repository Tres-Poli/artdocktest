namespace Runtime.Application.Flow.States.Game
{
    using InputInfrastructure;
    using Messaging;
    using Messaging.Messages;
    using Network;
    using Shared.Enums;
    using Shared.Patterns.FSM;
    using Unity.Netcode;
    using UnityEngine;

    public sealed class GameState : StateBase
    {
        private readonly NetworkManager _networkManager;
        private readonly Camera _camera;
        private readonly IProducer<ChangeScreenMessage> _changeScreenProd;
        private readonly PlayerController _localPlayerController;
        
        public override int StateId => (int)ApplicationStateType.Game;

        public GameState(NetworkManager networkManager,
            Camera camera,
            IInputService inputService,
            IProducer<ChangeScreenMessage> changeScreenProd)
        {
            _networkManager = networkManager;
            _camera = camera;
            _changeScreenProd = changeScreenProd;

            _localPlayerController = new PlayerController(inputService, _camera);
        }
        
        public override void Initialize()
        {
            if (_networkManager.IsHost)
            {
                var spawnPoints = GameObject.FindGameObjectsWithTag("SpawnPoint");
                for (int i = 0; i < _networkManager.ConnectedClientsList.Count; i++)
                {
                    var client = _networkManager.ConnectedClientsList[i];
                    var spawnPosition = spawnPoints[i % spawnPoints.Length].transform.position;
                    client.PlayerObject.transform.position = spawnPosition;
                }
            }

            var localPlayerBehaviour = _networkManager.LocalClient.PlayerObject.GetComponent<PlayerBehaviour>();
            localPlayerBehaviour.AttachCamera(_camera);
            _localPlayerController.SetPlayerBehaviour(localPlayerBehaviour);
            
            _changeScreenProd.Produce(new ChangeScreenMessage
            {
                ScreenType = ScreenType.Game
            });
        }
    }
}