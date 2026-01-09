namespace Runtime.Messaging
{
    using System;

    public interface ISubscriber<out T>
    {
        public IDisposable Subscribe(Action<T> callback);
    }
}