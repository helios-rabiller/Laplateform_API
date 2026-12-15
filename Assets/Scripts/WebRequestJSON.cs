using System;
using System.Collections;
using System.IO;
using UnityEngine;
using UnityEngine.Networking;

// Récupère le JSON brut. Version active : fichier local (rooms.json dans StreamingAssets) a changer pour l'API (commentée plus bas)
public class WebRequestJSON : MonoBehaviour
{
    public BuildingConfigSO config;

    public event Action<string> OnJsonReceived;
    public event Action<string> OnError;

    private bool busy;

    void Start()
    {
        Refresh();
        if (config.refreshInterval > 0f) StartCoroutine(AutoRefresh());
    }

    // Branché aussi sur le bouton "Rafraîchir" (via BuildingController.Refresh)
    public void Refresh()
    {
        if (busy) return;

        // StartCoroutine(GetFromApi());   // version API 
        StartCoroutine(GetFromJson());     // version JSON
    }

    private IEnumerator AutoRefresh()
    {
        var wait = new WaitForSeconds(config.refreshInterval);
        while (true)
        {
            yield return wait;
            Refresh();
        }
    }

    // Version JSON Local
    private IEnumerator GetFromJson()
    {
        busy = true;
        string url = ResolveUrl();

        using (UnityWebRequest request = UnityWebRequest.Get(url))
        {
            request.timeout = 10;
            yield return request.SendWebRequest();

            if (request.result == UnityWebRequest.Result.Success)
            {
                OnJsonReceived?.Invoke(request.downloadHandler.text);
            }
            else
            {
                string msg = $"Échec de lecture ({url}) : {request.error}";
                Debug.LogWarning(msg);
                OnError?.Invoke(msg);
            }
        }
        busy = false;
    }

    private string ResolveUrl()
    {
        string source = config.dataSource.Trim();
        if (source.StartsWith("http://") || source.StartsWith("https://")) return source;

        string path = Path.Combine(Application.streamingAssetsPath, source);
        if (path.Contains("://")) return path;      // Android / WebGL
        return new Uri(path).AbsoluteUri;           // Windows / Mac / Linux : file:///...
    }

    // ---------------------------------------------------------------------
    // VERSION API (désactivée)
    // ---------------------------------------------------------------------
    // private const string apiUrl = "http://localhost:8080/api/v1/rooms?campus=default";
    //
    // private IEnumerator GetFromApi()
    // {
    //     busy = true;
    //     using (UnityWebRequest request = UnityWebRequest.Get(apiUrl))
    //     {
    //         request.timeout = 5;
    //         request.SetRequestHeader("accept", "*/*");
    //         yield return request.SendWebRequest();
    //
    //         if (request.result == UnityWebRequest.Result.Success)
    //         {
    //             // Le JSON de l'API est au format APIData : voir DataParser.ParseApi (commenté)
    //             OnJsonReceived?.Invoke(request.downloadHandler.text);
    //         }
    //         else
    //         {
    //             Debug.LogWarning("API indisponible, bascule sur le JSON local");
    //             busy = false;
    //             yield return GetFromJson();
    //             yield break;
    //         }
    //     }
    //     busy = false;
    // }
    //
    // Détail d'une salle (au clic) : GET {baseUrl}/rooms/{code}
    // private IEnumerator GetRoomDetail(string code, Action<string> onJson) { ... }
}