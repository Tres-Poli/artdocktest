namespace Runtime.Application
{
    using Infrastructure;
    using Unity.Netcode;
    using UnityEngine;

    public sealed class SceneService : ISceneService
    {
        private readonly NetworkManager _networkManager;

        public SceneService(NetworkManager networkManager)
        {
            _networkManager = networkManager;

            _networkManager.OnClientStarted += ClientStarted_Callback;
        }

        private void ClientStarted_Callback()
        {
            Debug.Log("Client started!!!");
            // Load scene
        }
    }
}