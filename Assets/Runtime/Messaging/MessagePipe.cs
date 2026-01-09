namespace Runtime.MessagePipe
{
    using Messaging;
    using VContainer;

    public static class MessagePipe
    {
        public static IContainerBuilder RegisterMessage<T>(this IContainerBuilder builder)
        {
            var subscriber = new Subscriber<T>();
            var producer = new Producer<T>(subscriber);

            builder.RegisterInstance<ISubscriber<T>>(subscriber);
            builder.RegisterInstance<IProducer<T>>(producer);
            
            return builder;
        }

        public static IContainerBuilder RegisterSignalMessage<T>(this IContainerBuilder builder)
        {
            var signalSubscriber = new SignalSubscriber<T>();
            var producer = new Producer<T>(signalSubscriber);

            builder.RegisterInstance<ISignalSubscriber<T>>(signalSubscriber).As<Subscriber<T>>();
            builder.RegisterInstance<IProducer<T>>(producer);
            
            return builder;
        }
    }
}