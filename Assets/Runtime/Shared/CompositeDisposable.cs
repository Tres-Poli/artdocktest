namespace Runtime.Shared
{
    using System;
    using System.Collections.Generic;

    public sealed class CompositeDisposable : IDisposable
    {
        private List<IDisposable> _disposables = new List<IDisposable>(2);

        public void Add(IDisposable disposable)
        {
            _disposables.Add(disposable);
        }
        
        public void Dispose()
        {
            foreach (var d in _disposables)
            {
                d.Dispose();
            }
        }
    }
}