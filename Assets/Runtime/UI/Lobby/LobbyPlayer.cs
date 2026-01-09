namespace Runtime.UI.Lobby
{
    using TMPro;
    using UnityEngine;
    using UnityEngine.UI;

    public class LobbyPlayer : MonoBehaviour
    {
        [SerializeField] private TextMeshProUGUI _name;
        [SerializeField] private Image _colorIcon;

        public void SetName(string value)
        {
            _name.text = value;
        }

        public void SetColor(Color value)
        {
            _colorIcon.color = value;
        }
    }
}