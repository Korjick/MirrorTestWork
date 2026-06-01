using System;
using Core.Domain.Network.Message;
using Cysharp.Threading.Tasks;
using Infrastructure.Mirror.Network.Message;
using Mirror;
using Ports.Output.Network.Message;
using TMPro;
using VContainer;
using VContainer.Unity;
using UnityEngine;
using UnityEngine.UI;

namespace Presentation
{
    public class GameBootstrapper : MonoBehaviour
    {
        [Header("UI")] 
        [SerializeField] private Transform uiRoot;
        [SerializeField] private TMP_Text consoleText;

        [Header("Network")] [SerializeField] private NetworkManager networkManager;

        [Header("Client")] [SerializeField] private Button startClient;
        [SerializeField] private ClientScope clientScope;

        [Header("Server")] [SerializeField] private Button startServer;
        [SerializeField] private ServerScope serverScope;

        private void OnEnable()
        {
            startClient.onClick.AddListener(Button_OnStartClientClicked);
            startServer.onClick.AddListener(Button_OnStartServerClicked);
        }

        private void OnDisable()
        {
            startClient.onClick.RemoveListener(Button_OnStartClientClicked);
            startServer.onClick.RemoveListener(Button_OnStartServerClicked);
        }

        private void OnDestroy()
        {
            if (clientScope.Container != null)
                clientScope.DisposeCore();
            if (serverScope.Container != null)
                serverScope.DisposeCore();
        }

        private void Start()
        {
            uiRoot.gameObject.SetActive(true);
        }

        private async UniTask StartClientAsync()
        {
            uiRoot.gameObject.SetActive(false);
            clientScope.Build();

            var clientMessageReceiver = clientScope.Container.Resolve<MirrorClientMessageReceiver>();
            clientMessageReceiver.Init(consoleText);

            networkManager.StartClient();

            await UniTask.WaitUntil(() => NetworkClient.isConnected);
            var messageDeliveryService = clientScope.Container.Resolve<IMessageDeliveryService>();
            messageDeliveryService.SendSubscriptionToServer(MessageID.Hello);
        }

        private void StartServer()
        {
            uiRoot.gameObject.SetActive(false);
            serverScope.Build();
            networkManager.StartServer();
            var serverMessageSubscriptionReceiver =
                    serverScope.Container.Resolve<MirrorServerMessageSubscriptionReceiver>();
            serverMessageSubscriptionReceiver.Init(consoleText);
        }

        private void Button_OnStartClientClicked() =>
            StartClientAsync().Forget();

        private void Button_OnStartServerClicked() => 
            StartServer();
    }
}
