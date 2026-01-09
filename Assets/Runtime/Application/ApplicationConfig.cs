namespace Runtime.Application
{
    using Network;
    using UnityEngine;

    [CreateAssetMenu(menuName = "Poli/Configs/Application", fileName = "Application Config")]
    public sealed class ApplicationConfig : ScriptableObject
    {
        [SerializeField] private NetworkSession _networkSessionPrefab;
        [SerializeField] private string _gameSceneName; 
        
        public NetworkSession NetworkSessionPrefab => _networkSessionPrefab;
        public string GameSceneName => _gameSceneName;
    }
}