namespace Runtime.Application.Network
{
    using System;
    using Infrastructure;
    using Unity.Collections;
    using Unity.Netcode;
    using UnityEngine;

    public sealed class PlayerBehaviour : NetworkBehaviour
    {
        [SerializeField] private Transform _cameraRoot;
        [SerializeField] private Transform _itemHoldRoot;
        [SerializeField] private Rigidbody _rigidbody;

        private Vector3 _velocity;

        private NetworkVariable<FixedString128Bytes> _nickname = new(
            readPerm: NetworkVariableReadPermission.Everyone, 
            writePerm: NetworkVariableWritePermission.Owner);

        private NetworkVariable<PlayerStatus> _status = new(
            readPerm: NetworkVariableReadPermission.Everyone,
            writePerm: NetworkVariableWritePermission.Server);
        
        public event Action<PlayerData> OnPlayerUpdate;
        
        public void SetName(string value)
        {
            if (IsOwner)
            {
                _nickname.Value = new FixedString128Bytes(value);
            }
        }

        public void SetStatus(PlayerStatus value)
        {
            if (IsHost)
            {
                _status.Value = value;
            }
        }

        public string GetName()
        {
            return _nickname.Value.Value;
        }

        public PlayerStatus GetStatus()
        {
            return _status.Value;
        }

        public void AttachCamera(Camera value)
        {
            value.transform.SetParent(_cameraRoot, false);
            value.transform.localPosition = Vector3.zero;
            value.transform.localRotation = Quaternion.identity;
        }

        public void HoldItem(ItemBehaviour item)
        {
            if (IsOwner)
            {
                item.Hold(_itemHoldRoot);
                item.NetworkObject.ChangeOwnership(NetworkManager.LocalClientId);
            }
        }

        public void ReleaseItem(ItemBehaviour item)
        {
            if (IsOwner)
            {
                item.Release();
            }
        }

        public override void OnNetworkSpawn()
        {
            base.OnNetworkSpawn();
            _nickname.OnValueChanged += (oldName, newName)
                => OnPlayerUpdate?.Invoke(new PlayerData
                {
                    PlayerId = OwnerClientId,
                    Name = newName.Value,
                    Status = _status.Value
                });

            _status.OnValueChanged += (oldStatus, newStatus)
                => OnPlayerUpdate?.Invoke(new PlayerData
                {
                    PlayerId = OwnerClientId,
                    Name = _nickname.Value.Value,
                    Status = newStatus
                });
        }

        public void SetVelocity(Vector3 value)
        {
            _velocity = transform.transform.TransformDirection(value);
        }

        public void VerticalAxis(float value)
        {
            _cameraRoot.Rotate(Vector3.left, value * 0.3f);
        }

        public void HorizontalAxis(float value)
        {
            _rigidbody.rotation *= Quaternion.Euler(0f, value * 0.5f, 0f);
        }

        private void FixedUpdate()
        {
            if (IsOwner)
            {
                _rigidbody.AddForce(_velocity * 100f);
            }
        }
    }
}