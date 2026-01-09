namespace Runtime.Bootstrap
{
    using Poli.Boot;
    using Unity.Netcode;
    using UnityEngine;
    using VContainer;
    using VContainer.Unity;

    public sealed class ArtDockTestBootstrap : Bootstrap
    {
        [SerializeField] private NetworkManager _networkManager;
        [SerializeField] private Camera _camera;
        
        protected override void Configure(IContainerBuilder builder)
        {
            builder.RegisterComponent(_networkManager);
            builder.RegisterInstance(_camera);
            
            base.Configure(builder);
        }
    }
}