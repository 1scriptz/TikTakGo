using System;
using System.Collections;
using UnityEngine;
using UnityEngine.Networking;

public class NetworkCheck : MonoBehaviour
{
    IEnumerator CheckInternetConnection(Action<bool> action)
    {
        using (UnityWebRequest request = UnityWebRequest.Get("https://google.com"))
        {
            yield return request.SendWebRequest();
            bool ok = request.result == UnityWebRequest.Result.Success
                      && request.downloadHandler != null
                      && request.downloadHandler.text.Contains("schema.org/WebPage");
            action?.Invoke(ok);
        }
    }
}
