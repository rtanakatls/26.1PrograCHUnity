using System;
using System.Collections;
using UnityEngine;
using UnityEngine.Networking;

public class LoginController : MonoBehaviour
{
    private const string url = "http://localhost/prograch261/login_user.php";

    public void Send(string username, string password, Action<string> callback)
    {
        StartCoroutine(SendRequest(username, password, callback));
    }

    private IEnumerator SendRequest(string username, string password, Action<string> callback)
    {
        WWWForm form = new WWWForm();
        form.AddField("username", username);
        form.AddField("password", password);

        using (UnityWebRequest www = UnityWebRequest.Post(url, form))
        {
            yield return www.SendWebRequest();

            if (www.result == UnityWebRequest.Result.Success)
            {
                callback?.Invoke(www.downloadHandler.text);
            }
            else
            {
                callback?.Invoke("Error: " + www.error);
            }
        }
    }
}
