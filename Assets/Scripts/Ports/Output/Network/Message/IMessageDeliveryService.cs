using Core.Domain.Network.Message;
using Core.Domain.Network;

namespace Ports.Output.Network.Message
{
    public interface IMessageDeliveryService
    {
        void SendSubscriptionToServer(MessageID messageID);
        void SendMessageToClient<TMessage>(ClientID clientID, TMessage message)
            where TMessage : struct, IMessage;
    }
}
