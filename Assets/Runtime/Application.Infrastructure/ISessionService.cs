namespace Runtime.Application.Infrastructure
{
    using System;

    public interface ISessionService
    {
        public event Action OnGameStart;
        public event Action OnGameReady;
        
        public event Action<PlayerData> OnSessionMemberUpdate;
        public event Action<ulong> OnSessionMemberDisconnect;
        
        public void SetLocalPlayerName(string name);
        public void StartGame();
        public void NotifyGameReady();
        public PlayerData[] GetAllPlayerData();
    }
}