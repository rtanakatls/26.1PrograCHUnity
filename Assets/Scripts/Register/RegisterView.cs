using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class RegisterView : MonoBehaviour
{
    [SerializeField] private TMP_InputField usernameInput;
    [SerializeField] private TMP_InputField passwordInput;
    [SerializeField] private Button sendButton;
    [SerializeField] private TextMeshProUGUI messageText;

    private RegisterController controller;

    private void Awake()
    {
        controller = GetComponent<RegisterController>();
        sendButton.onClick.AddListener(Send);
    }

    private void Send()
    {
        string username = usernameInput.text;
        string password = passwordInput.text;
        controller.Send(username, password, OnRegister);
    }

    private void OnRegister(string message)
    {
        messageText.text= message;
    }

}
