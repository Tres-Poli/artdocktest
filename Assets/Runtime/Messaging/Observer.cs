namespace Runtime.Messaging
{
    using System;

    internal sealed class Observer<T> : IDisposable
    {
        private readonly Action<T> _callback;
        private Subscriber<T> _subscriber;

        public Observer(Action<T> callback, Subscriber<T> subscriber)
        {
            _callback = callback;
            _subscriber = subscriber;
        }
        
        public void Invoke(T message)
        {
            _callback?.Invoke(message);
        }

        public void Dispose()
        {
            _subscriber.Unsubscribe(this);
            _subscriber = null;
        }
    }
}