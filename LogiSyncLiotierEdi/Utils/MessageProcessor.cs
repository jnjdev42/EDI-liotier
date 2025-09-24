using Azure.Messaging.ServiceBus;

namespace LogiSyncLiotierEdi.Utils
{
    public abstract class MessageProcessor : BackgroundService
    {
        protected ServiceBusClient _client;
        protected string _topic;
        protected string _subscription;

        protected abstract Task HandleError(ProcessErrorEventArgs args);
        protected abstract Task HandleMessage(ProcessMessageEventArgs args);
    }
}
