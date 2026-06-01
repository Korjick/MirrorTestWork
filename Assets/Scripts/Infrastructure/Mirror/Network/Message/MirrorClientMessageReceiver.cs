using System;
using Mirror;
using TMPro;
using UnityEngine;

namespace Infrastructure.Mirror.Network.Message
{
    public sealed class MirrorClientMessageReceiver : IDisposable
    {
        private TMP_Text _console;
        
        public void Init(TMP_Text console)
        {
            _console = console;
            NetworkClient.ReplaceHandler<MirrorHelloMessage>(OnHelloMessage, false);
        }
        
        public void Dispose()
        {
            NetworkClient.UnregisterHandler<MirrorHelloMessage>();
        }

        private void OnHelloMessage(MirrorHelloMessage message)
        {
            var text = $"{nameof(MirrorHelloMessage)} received: {message.Text}";
            _console.text = text;
            Debug.Log(text);
        }
    }
}
