namespace Runtime.Application.Network
{
    using System;
    using System.Collections.Generic;
    using System.Linq;
    using System.Runtime.CompilerServices;
    using Cysharp.Threading.Tasks;
    using Infrastructure;
    using Unity.Netcode;

    public sealed class NetworkSession : NetworkBehaviour
    {
        public static event Action<NetworkSession> OnNetworkSessionSpawned;
        
        public event Action OnStartGame;
        public event Action OnGameReady;
        
        public event Action<PlayerData> OnSessionMemberUpdate;
        public event Action<ulong> OnSessionMemberDisconnect;

        private int _readyCount;

        private Dictionary<ulong, PlayerData> _playersData = new();
        
        [Rpc(SendTo.Everyone)]
        public void StartGameRpc()
        {
            _readyCount = 0;
            OnStartGame?.Invoke();
        }

        [Rpc(SendTo.Server)]
        public void ReadyRpc(ulong playerId)
        {
            _readyCount++;
            SetPlayerStatus(playerId, PlayerStatus.Ready);
            if (_readyCount >= NetworkManager.ConnectedClientsList.Count)
            {
                NotifyGameReadyRpc();
            }
        }

        [Rpc(SendTo.Everyone)]
        public void NotifyGameReadyRpc()
        {
            OnGameReady?.Invoke();
        }

        public void SetLocalPlayerName(string value)
        {
            NetworkManager.LocalClient.PlayerObject
                .GetComponent<PlayerBehaviour>().SetName(value);
        }

        public void SetPlayerStatus(ulong id, PlayerStatus value)
        {
            NetworkManager.ConnectedClients[id].PlayerObject.GetComponent<PlayerBehaviour>().SetStatus(value);
        }

        public override void OnNetworkSpawn()
        {
            OnNetworkSessionSpawned?.Invoke(this);
            
            NetworkManager.OnConnectionEvent += ConnectionEvent_Callback;
            
            foreach (var client in NetworkManager.ConnectedClientsList)
            {
                UpdateMemberDelayedAsync(client.ClientId).Forget();
            }
        }

        public PlayerData[] GetAllPlayerData()
        {
            return _playersData.Select(x => x.Value).ToArray();
        }

        private void ConnectionEvent_Callback(NetworkManager nm, ConnectionEventData data)
        {
            switch (data.EventType)
            {
                case ConnectionEvent.ClientConnected:
                    UpdateMemberDelayedAsync(data.ClientId).Forget();
                    break;
                
                case ConnectionEvent.ClientDisconnected:
                    RemoveMember(data.ClientId);
                    break;
            }
        }

        private async UniTaskVoid UpdateMemberDelayedAsync(ulong id)
        {
            if (!NetworkManager.ConnectedClients[id].PlayerObject)
            {
                await UniTask.WaitUntil(() => NetworkManager.ConnectedClients[id].PlayerObject);
            }

            var playerObject = NetworkManager.ConnectedClients[id].PlayerObject.GetComponent<NetworkObject>();
            UpdateMember(id, playerObject);
        }

        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        private void UpdateMember(ulong id, NetworkObject obj)
        {
            var behaviour = obj.GetComponent<PlayerBehaviour>();
            var playerData = new PlayerData
            {
                PlayerId = id,
                Name = behaviour.GetName()
            };

            if (!_playersData.ContainsKey(id))
            {
                behaviour.OnPlayerUpdate += PlayerUpdateCallback;
            }
            
            _playersData[id] = playerData;
            OnSessionMemberUpdate?.Invoke(playerData);
        }

        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        private void RemoveMember(ulong id)
        {
            OnSessionMemberDisconnect?.Invoke(id);
            _playersData.Remove(id);
        }

        private void PlayerUpdateCallback(PlayerData data)
        {
            OnSessionMemberUpdate?.Invoke(data);
        }
    }
}