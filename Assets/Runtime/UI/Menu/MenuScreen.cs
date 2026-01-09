namespace Runtime.UI.Menu
{
    using Messaging;
    using Messaging.Messages;
    using TMPro;
    using UnityEngine;
    using UnityEngine.UI;

    public sealed class MenuScreen : ScreenBase
    {
        [SerializeField] private TMP_InputField _nameInputField;
        [SerializeField] private Button _connectButton;
        [SerializeField] private Button _createButton;

        private IProducer<StartNetworkMessage> _startNetworkProducer;
        private IProducer<LocalPlayerNicknameMessage> _nicknameProd;

        private void ConnectButtonClicked_Callback()
        {
            _nicknameProd.Produce(new LocalPlayerNicknameMessage
            {
                Nickname = _nameInputField.text
            });
            
            _startNetworkProducer.Produce(new StartNetworkMessage
            {
                IsHost = false,
            });
        }

        private void CreateButtonClicked_Callback()
        {
            _nicknameProd.Produce(new LocalPlayerNicknameMessage
            {
                Nickname = _nameInputField.text
            });
            
            _startNetworkProducer.Produce(new StartNetworkMessage
            {
                IsHost = true,
            });
        }

        public void Initialize(IProducer<StartNetworkMessage> startNetworkProducer,
            IProducer<LocalPlayerNicknameMessage> nicknameProd)
        {
            _startNetworkProducer = startNetworkProducer;
            _nicknameProd = nicknameProd;
            
            _connectButton.onClick.AddListener(ConnectButtonClicked_Callback);
            _createButton.onClick.AddListener(CreateButtonClicked_Callback);
        }
        
        public override void Dispose()
        {
            _connectButton.onClick.RemoveAllListeners();
            _createButton.onClick.RemoveAllListeners();
            
            base.Dispose();
        }
    }
}