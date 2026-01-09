namespace Runtime.UI
{
    using System;
    using System.Collections.Generic;
    using Game;
    using Lobby;
    using Menu;
    using Messaging;
    using Messaging.Messages;
    using Shared.Enums;
    using UnityEngine;
    using VContainer;
    using VContainer.Unity;
    using Waiting;
    using Object = UnityEngine.Object;

    public sealed class ScreenManager : IStartable, IDisposable
    {
        private readonly ISubscriber<ChangeScreenMessage> _changeScreenSub;
        private readonly UIConfig _uiConfig;
        
        private Dictionary<ScreenType, IScreenProvider<IScreen>> _providersMap = new();
        private Transform _uiRoot;
        private IScreen _currentScreen;

        private IDisposable _changeScreenSubscription;

        [Inject]
        public ScreenManager(ISubscriber<ChangeScreenMessage> changeScreenSub, 
            LobbyScreenProvider lobbyProvider,
            MenuScreenProvider menuProvider,
            WaitingScreenProvider waitingProvider,
            GameScreenProvider gameScreenProvider,
            UIConfig uiConfig)
        {
            _changeScreenSub = changeScreenSub;
            _uiConfig = uiConfig;
            _providersMap.Add(lobbyProvider.ScreenType, lobbyProvider);
            _providersMap.Add(menuProvider.ScreenType, menuProvider);
            _providersMap.Add(waitingProvider.ScreenType, waitingProvider);
            _providersMap.Add(gameScreenProvider.ScreenType, gameScreenProvider);
        }

        public void Start()
        {
            _uiRoot = Object.Instantiate(_uiConfig.UiRoot).transform;
            Object.DontDestroyOnLoad(_uiRoot);
            
            _changeScreenSubscription = _changeScreenSub.Subscribe(ChangeScreen_Callback);
        }

        public void Dispose()
        {
            _changeScreenSubscription.Dispose();
        }

        private void ChangeScreen_Callback(ChangeScreenMessage message)
        {
            ChangeScreen(message.ScreenType);
        }

        private void ChangeScreen(ScreenType screenType)
        {
            if (!_providersMap.TryGetValue(screenType, out var provider))
            {
                return;
            }
            
            _currentScreen?.Dispose();
            _currentScreen = provider.GetScreen(_uiRoot);
        }
    }
}