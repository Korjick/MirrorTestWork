using Core.Domain.Network;
using Core.Domain.Network.Message;

namespace Ports.Input.Network.Message
{
    public interface IMessageSendService
    {
        void SendMessageToClient<TMessage>(ClientID clientID, TMessage message)
            where TMessage : struct, IMessage;
    }
}
