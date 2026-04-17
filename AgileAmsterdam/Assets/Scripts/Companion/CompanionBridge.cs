using System.Collections;
using System.Text;
using UnityEngine;
using UnityEngine.Networking;

public class CompanionLocalBridgeClient : MonoBehaviour
{
    [SerializeField] private string bridgeBaseUrl = "http://127.0.0.1:8000";

    public string BridgeBaseUrl
    {
        get { return bridgeBaseUrl; }
    }

    public IEnumerator RequestDecision(
        BrainContextRequest context,
        System.Action<CompanionDecision> onSuccess,
        System.Action<string> onError)
    {
        string url = bridgeBaseUrl + "/brain";
        string json = JsonUtility.ToJson(context);

        using UnityWebRequest request = new UnityWebRequest(url, "POST");
        byte[] bodyRaw = Encoding.UTF8.GetBytes(json);

        request.uploadHandler = new UploadHandlerRaw(bodyRaw);
        request.downloadHandler = new DownloadHandlerBuffer();
        request.SetRequestHeader("Content-Type", "application/json");

        yield return request.SendWebRequest();

        if (request.result != UnityWebRequest.Result.Success)
        {
            onError?.Invoke(request.error + " | " + request.downloadHandler.text);
            yield break;
        }

        string responseText = request.downloadHandler.text;

        CompanionDecision decision = null;
        try
        {
            decision = JsonUtility.FromJson<CompanionDecision>(responseText);
        }
        catch
        {
            onError?.Invoke("Kon AI decision niet parsen: " + responseText);
            yield break;
        }

        if (decision == null)
        {
            onError?.Invoke("Lege AI decision ontvangen.");
            yield break;
        }

        onSuccess?.Invoke(decision);
    }
}