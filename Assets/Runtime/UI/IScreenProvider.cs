namespace Runtime.UI
{
    using UnityEngine;

    public interface IScreenProvider<out TScreen> where TScreen : IScreen
    {
        public TScreen GetScreen(Transform rootTransform);
    }
}