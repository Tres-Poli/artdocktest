namespace Runtime.Application
{
    using ApplicationStates;
    using ApplicationStates.States.Initialize;
    using ApplicationStates.States.Menu;
    using Flow.States.Game;
    using Flow.States.Lobby;
    using Flow.States.WaitingForPlayers;
    using Infrastructure;
    using Poli.Boot;
    using Session;
    using UnityEngine;
    using VContainer;
    using VContainer.Unity;

    [CreateAssetMenu(menuName = "Poli/Loaders/Application", fileName = "Application Loader")]
    public sealed class ApplicationLoader : ScriptableLoader
    {
        [SerializeField] private ApplicationConfig _config;
        
        public override void Load(IContainerBuilder builder, LifetimeScope scope)
        {
            builder.RegisterInstance(Instantiate(_config));
            
            builder.Register<ISceneService, SceneService>(Lifetime.Singleton);
            builder.Register<ISessionService, SessionService>(Lifetime.Singleton);
            
            builder.Register<InitializeStateProvider>(Lifetime.Singleton);
            builder.Register<MenuStateProvider>(Lifetime.Singleton);
            builder.Register<LobbyStateProvider>(Lifetime.Singleton);
            builder.Register<WaitingStateProvider>(Lifetime.Singleton);
            builder.Register<GameStateProvider>(Lifetime.Singleton);

            builder.RegisterEntryPoint<ApplicationFSM>();
        }
    }
}