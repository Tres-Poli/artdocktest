namespace Runtime.Application.Session
{
    using System;
    using Cysharp.Threading.Tasks;
    using Infrastructure;
    using Network;
    using Unity.Netcode;

    public sealed class SessionService : ISessionService, IDisposable
    {
        private readonly NetworkManager _networkManager;
        private NetworkSession _networkSession;

        public event Action OnGameStart;
        public event Action OnGameReady;
        
        public event Action<PlayerData> OnSessionMemberUpdate;
        public event Action<ulong> OnSessionMemberDisconnect;

        public SessionService(NetworkManager networkManager)
        {
            _networkManager = networkManager;
            NetworkSession.OnNetworkSessionSpawned += NetworkSessionSpawned_Callback;
        }

        public void SetLocalPlayerName(string name)
        {
            SetLocalPlayerNameAsync(name).Forget();
        }

        public void StartGame()
        {
            _networkSession.StartGameRpc();
        }

        public void NotifyGameReady()
        {
            _networkSession.ReadyRpc(_networkManager.LocalClientId);
        }

        public PlayerData[] GetAllPlayerData()
        {
            return _networkSession.GetAllPlayerData();
        }

        public void Dispose()
        {
            _networkSession.OnStartGame -= GameStart_Callback;
            _networkSession.OnGameReady -= GameReady_Callback;
            _networkSession.OnSessionMemberUpdate -= SessionMemberUpdate_Callback;
            _networkSession.OnSessionMemberDisconnect -= SessionMemberDisconnect_Callback;
            _networkSession = null;
        }
        
        private async UniTaskVoid SetLocalPlayerNameAsync(string name)
        {
            await UniTask.WaitUntil(() => _networkSession != null);
            _networkSession.SetLocalPlayerName(name);
        }

        private void NetworkSessionSpawned_Callback(NetworkSession networkSession)
        {
            _networkSession = networkSession;
            
            _networkSession.OnStartGame += GameStart_Callback;
            _networkSession.OnGameReady += GameReady_Callback;
            _networkSession.OnSessionMemberUpdate += SessionMemberUpdate_Callback;
            _networkSession.OnSessionMemberDisconnect += SessionMemberDisconnect_Callback;
        }

        private void GameStart_Callback()
        {
            OnGameStart?.Invoke();
        }

        private void GameReady_Callback()
        {
            OnGameReady?.Invoke();
        }

        private void SessionMemberUpdate_Callback(PlayerData data)
        {
            OnSessionMemberUpdate?.Invoke(data);
        }

        private void SessionMemberDisconnect_Callback(ulong id)
        {
            OnSessionMemberDisconnect?.Invoke(id);
        }
    }
}