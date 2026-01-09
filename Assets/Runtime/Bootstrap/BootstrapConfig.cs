namespace Runtime.Bootstrap
{
    using Poli.Boot;
    using UnityEngine;

    [CreateAssetMenu(menuName = "Poli/Configs/ArtDockBoot", fileName = "ArtDockBoot")]
    public sealed class BootstrapConfig : BootConfig
    {
        [SerializeField] private CompositeLoader _loaders;
        
        public override ILoader[] GetLoaders()
        {
            return new ILoader[] { _loaders };
        }
    }
}