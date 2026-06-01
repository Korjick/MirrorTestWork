using Core.Domain.Network;
using Core.Domain.Network.Message;
using Mirror;
using Ports.Output.Network.Message;
using UnityEngine;

namespace Infrastructure.Mirror.Network.Message
{
    public sealed class MirrorMessageDeliveryService : IMessageDeliveryService
    {
        public void SendSubscriptionToServer(MessageID messageID)
        {
            if (!NetworkClient.isConnected)
            {
                Debug.LogWarning("Can not send message subscription request because client is not connected.");
                return;
            }

            NetworkClient.Send(new MirrorSubscriptionRequestMessage
            {
                MessageID = (int)messageID
            });
        }

        public void SendMessageToClient<TMessage>(ClientID clientID, TMessage message)
            where TMessage : struct, IMessage
        {
            if (message is HelloMessage helloMessage)
            {
                SendNetworkMessageToClient(clientID, new MirrorHelloMessage
                {
                    Text = helloMessage.Text
                });
                return;
            }

            Debug.LogWarning($"No Mirror adapter registered for message type {typeof(TMessage).Name}.");
        }

        private void SendNetworkMessageToClient<TNetworkMessage>(ClientID clientID, TNetworkMessage message)
            where TNetworkMessage : struct, NetworkMessage
        {
            if (!NetworkServer.active)
            {
                Debug.LogWarning("Can not deliver message because server is not active.");
                return;
            }

            if (NetworkServer.connections.TryGetValue(clientID.Value, out var connection))
                connection.Send(message);
        }
    }
}
