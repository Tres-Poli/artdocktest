namespace Runtime.UI
{
    using Game;
    using Lobby;
    using Menu;
    using Poli.Boot;
    using UnityEngine;
    using VContainer;
    using VContainer.Unity;
    using Waiting;

    [CreateAssetMenu(menuName = "Poli/Loaders/UI", fileName = "UI Loader")]
    public sealed class UILoader : ScriptableLoader
    {
        [SerializeField] private UIConfig _uiConfig;
        
        public override void Load(IContainerBuilder builder, LifetimeScope scope)
        {
            builder.RegisterInstance(Instantiate(_uiConfig));
            
            builder.Register<MenuScreenProvider>(Lifetime.Singleton);
            builder.Register<LobbyScreenProvider>(Lifetime.Singleton);
            builder.Register<WaitingScreenProvider>(Lifetime.Singleton);
            builder.Register<GameScreenProvider>(Lifetime.Singleton);
            
            builder.RegisterEntryPoint<ScreenManager>();
        }
    }
}