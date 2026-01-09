namespace Runtime.UI
{
    using Shared;
    using UnityEngine;

    public abstract class ScreenBase : MonoBehaviour, IScreen
    {
        protected CompositeDisposable _disposables = new();
        
        public virtual void Dispose()
        {
            Destroy(gameObject);
            _disposables.Dispose();
            _disposables = null;
        }
    }
}