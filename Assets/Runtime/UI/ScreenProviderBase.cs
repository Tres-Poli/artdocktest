namespace Runtime.UI
{
    using Shared.Enums;
    using UnityEngine;

    public abstract class ScreenProviderBase<TScreen> : IScreenProvider<TScreen> where TScreen : IScreen
    {
        public abstract ScreenType ScreenType { get; }
        
        protected readonly UIConfig UiConfig;

        protected ScreenProviderBase(UIConfig uiConfig)
        {
            UiConfig = uiConfig;
        }
        
        public virtual TScreen GetScreen(Transform rootTransform)
        {
            return Object.Instantiate(UiConfig.GetPrefab(ScreenType), rootTransform, false).GetComponent<TScreen>();
        }
    }
}