namespace Runtime.UI.Waiting
{
    using TMPro;
    using UnityEngine;

    public sealed class WaitingPlayer : MonoBehaviour
    {
        [SerializeField] private TextMeshProUGUI _nameTmp;
        [SerializeField] private TextMeshProUGUI _statusTmp;
        
        public void SetName(string name)
        {
            _nameTmp.text = name;
        }

        public void SetStatus(string status)
        {
            _statusTmp.text = status;
        }
    }
}