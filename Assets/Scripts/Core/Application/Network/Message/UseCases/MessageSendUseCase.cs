using Core.Domain.Network;
using Core.Domain.Network.Message;
using Ports.Input.Network.Message;
using Ports.Output.Network.Message;

namespace Core.Application.Network.Message.UseCases
{
    public sealed class MessageSendUseCase : IMessageSendService
    {
        private readonly IMessageSubscriptionService _subscriptionService;
        private readonly IMessageDeliveryService _deliveryService;

        public MessageSendUseCase(
            IMessageSubscriptionService subscriptionService,
            IMessageDeliveryService deliveryService)
        {
            _subscriptionService = subscriptionService;
            _deliveryService = deliveryService;
        }

        public void SendMessageToClient<TMessage>(ClientID clientID, TMessage message)
            where TMessage : struct, IMessage
        {
            var subscription = new MessageSubscription(clientID, message.ID);

            if (!_subscriptionService.HasSubscription(subscription))
                return;

            _deliveryService.SendMessageToClient(clientID, message);
        }
    }
}
