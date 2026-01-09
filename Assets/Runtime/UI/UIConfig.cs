namespace Runtime.UI
{
    using Shared.Enums;
    using UnityEngine;

    [CreateAssetMenu(menuName = "Poli/Configs/UI", fileName = "UI Config")]
    public sealed class UIConfig : ScriptableObject
    {
        [SerializeField] private GameObject _uiRoot;
        
        
        [SerializeField] private GameObject _menuScreenPrefab;
        
        [SerializeField] private GameObject _lobbyScreenPrefab;
        [SerializeField] private GameObject _lobbyPlayerPrefab;
        [SerializeField] private Color[] _playerColors;
        
        [SerializeField] private GameObject _waitingScreenPrefab;
        [SerializeField] private GameObject _waitingPlayerPrefab;
        
        [SerializeField] private GameObject _gameScreenPrefab;
        
        public GameObject UiRoot => _uiRoot;

        public GameObject LobbyPlayerPrefab => _lobbyPlayerPrefab;
        public GameObject WaitingPlayerPrefab => _waitingPlayerPrefab;
        public Color[] PlayerColors => _playerColors;

        public GameObject GetPrefab(ScreenType screenType)
        {
            return screenType switch
            {
                ScreenType.Menu => _menuScreenPrefab,
                ScreenType.Lobby => _lobbyScreenPrefab,
                ScreenType.Waiting => _waitingScreenPrefab,
                ScreenType.Game => _gameScreenPrefab,
                _ => null
            };
        }
    }
}