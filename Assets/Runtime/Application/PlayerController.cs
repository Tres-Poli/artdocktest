namespace Runtime.Application
{
    using InputInfrastructure;
    using Network;
    using UnityEngine;

    public sealed class PlayerController : IInputReceiver
    {
        private readonly IInputService _inputService;
        private readonly Camera _camera;

        private PlayerBehaviour _playerBehaviour;
        private ItemBehaviour _currentItem;

        public PlayerController(IInputService inputService, Camera camera)
        {
            _inputService = inputService;
            _camera = camera;
        }

        public void SetPlayerBehaviour(PlayerBehaviour playerBehaviour)
        {
            _playerBehaviour = playerBehaviour;
            _inputService.SubscribeReceiver(this);
        }
        
        public void OnMove(Vector2 value)
        {
            _playerBehaviour.SetVelocity(new Vector3(value.x, 0f, value.y));
        }

        public void OnVerticalAxis(float value)
        {
            _playerBehaviour.VerticalAxis(value);
        }

        public void OnHorizontalAxis(float value)
        {
            _playerBehaviour.HorizontalAxis(value);
        }

        public void OnInteract()
        {
            if (_currentItem)
            {
                _playerBehaviour.ReleaseItem(_currentItem);
                _currentItem = null;
                return;
            }

            var startCastPosition = _camera.transform.position;
            var castDirection = _camera.transform.forward;

            if (Physics.Raycast(startCastPosition, castDirection, out RaycastHit hit, 2, LayerMask.GetMask("Item")))
            {
                _currentItem = hit.collider.transform.parent.GetComponent<ItemBehaviour>();
                _playerBehaviour.HoldItem(_currentItem);
            }
        }
    }
}