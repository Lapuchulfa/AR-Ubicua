using System.Collections;
using UnityEngine;
using UnityEngine.Networking;
using TMPro;

public class UbidotsAR : MonoBehaviour
{
    [Header("Ubidots Config")]
    private string token = "BBUS-GavcCGM8Lo0e460xuO4pw6FbHzydPu";
    private string device = "nano33";

    private string urlTemp;
    private string urlHum;
    private string urlLight;
    private string urlPulse;

    [Header("UI Text")]
    public TextMeshProUGUI txtTemp;
    public TextMeshProUGUI txtHum;
    public TextMeshProUGUI txtLight;
    public TextMeshProUGUI txtPulse;

    void Start()
    {
        urlTemp = $"https://industrial.api.ubidots.com/api/v1.6/devices/{device}/temperature/lv";
        urlHum = $"https://industrial.api.ubidots.com/api/v1.6/devices/{device}/humidity/lv";
        urlLight = $"https://industrial.api.ubidots.com/api/v1.6/devices/{device}/light/lv";
        urlPulse = $"https://industrial.api.ubidots.com/api/v1.6/devices/{device}/pulse/lv";

        StartCoroutine(UpdateData());
    }

    IEnumerator UpdateData()
    {
        while (true)
        {
            yield return GetValue(urlTemp, txtTemp, "Temp");
            yield return GetValue(urlHum, txtHum, "Hum");
            yield return GetValue(urlLight, txtLight, "Luz");
            yield return GetValue(urlPulse, txtPulse, "Pulso");

            yield return new WaitForSeconds(5f);
        }
    }

    IEnumerator GetValue(string url, TextMeshProUGUI textUI, string label)
    {
        UnityWebRequest request = UnityWebRequest.Get(url);
        request.SetRequestHeader("X-Auth-Token", token);

        yield return request.SendWebRequest();

        if (request.result == UnityWebRequest.Result.Success)
        {
            textUI.text = $"{label}: {request.downloadHandler.text}";
        }
        else
        {
            textUI.text = $"{label}: Error";
        }
    }
}

