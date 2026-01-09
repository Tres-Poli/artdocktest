namespace Runtime.Input
{
    using InputInfrastructure;
    using Poli.Boot;
    using UnityEngine;
    using VContainer;
    using VContainer.Unity;

    [CreateAssetMenu(menuName = "Poli/Loaders/Input", fileName = "Input Loader")]
    public sealed class InputLoader : ScriptableLoader
    {
        public override void Load(IContainerBuilder builder, LifetimeScope scope)
        {
            builder.RegisterEntryPoint<InputService>().As<IInputService>();
        }
    }
}