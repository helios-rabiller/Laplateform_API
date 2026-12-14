using System.Collections;
using UnityEngine;
using UnityEngine.Networking;

public class WebRequestJSON : MonoBehaviour
{
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        StartCoroutine(GetRequest("http://localhost:8080/api/v1/rooms?campus=default")); // -H 'accept: */*'
    }

    IEnumerator GetRequest(string url)
    {
        using (UnityWebRequest request = UnityWebRequest.Get(url))
        {
            yield return request.SendWebRequest();
            if (request.result == UnityWebRequest.Result.Success)
            {
                Debug.Log("Success");
                string responseString = request.downloadHandler.text;
                Debug.Log(responseString);
            }
            else
            {
                Debug.Log("Failed");
            }
        }
    }


};