using System;
using Core.Domain.Network;
using Core.Domain.Network.Message;
using Mirror;
using Ports.Input.Network.Message;
using TMPro;
using UnityEngine;

namespace Infrastructure.Mirror.Network.Message
{
    public sealed class MirrorServerMessageSubscriptionReceiver : IDisposable
    {
        private readonly IMessageSubscriptionService _subscriptionService;
        private readonly IMessageSendService _messageSendService;

        private TMP_Text _consoleText;
        
        public MirrorServerMessageSubscriptionReceiver(IMessageSubscriptionService subscriptionService,
            IMessageSendService messageSendService)
        {
            _subscriptionService = subscriptionService;
            _messageSendService = messageSendService;
        }

        public void Init(TMP_Text consoleText)
        {
            _consoleText = consoleText;
            NetworkServer.ReplaceHandler<MirrorSubscriptionRequestMessage>(OnSubscriptionRequest,
                false);
            NetworkServer.OnDisconnectedEvent += OnClientDisconnected;
        }

        public void Dispose()
        {
            NetworkServer.UnregisterHandler<MirrorSubscriptionRequestMessage>();
            NetworkServer.OnDisconnectedEvent -= OnClientDisconnected;
        }

        private void OnSubscriptionRequest(NetworkConnectionToClient connection,
            MirrorSubscriptionRequestMessage message)
        {
            var messageID = (MessageID) message.MessageID;
            _subscriptionService.Register(
                new MessageSubscription(
                    new ClientID(connection.connectionId),
                    messageID
                )
            );
            var text = $"Client {connection.connectionId} subscribed to {messageID}";
            Debug.Log(text);
            _consoleText.text = text;
            switch (messageID)
            {
                case MessageID.Hello:
                    _messageSendService.SendMessageToClient(new ClientID(connection.connectionId), 
                        new HelloMessage("Hello Client!"));
                    break;
            }
        }

        private void OnClientDisconnected(NetworkConnectionToClient connection) =>
            UnregisterClient(connection.connectionId);

        private void UnregisterClient(int clientID)
        {
            foreach (var messageID in Enum.GetValues(typeof(MessageID)))
                _subscriptionService.Unregister(new MessageSubscription(
                    new ClientID(clientID),
                    (MessageID) messageID));
        }
    }
}
