namespace Runtime.Messaging
{
    using System;
    using System.Collections.Generic;

    internal class Subscriber<T> : ISubscriber<T>
    {
        private List<Observer<T>> _observers = new(8);
        
        public IDisposable Subscribe(Action<T> callback)
        {
            var observer = new Observer<T>(callback, this);
            _observers.Add(observer);
            return observer;
        }

        public void Unsubscribe(Observer<T> observer)
        {
            if (!_observers.Contains(observer))
            {
                return;
            }

            _observers.Remove(observer);
        }

        public virtual void RegisterMessage(T message)
        {
            foreach (var obs in _observers)
            {
                obs.Invoke(message);
            }
        }
    }
}