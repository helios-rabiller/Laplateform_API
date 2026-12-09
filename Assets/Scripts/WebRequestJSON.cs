using System.Collections;
using UnityEngine;
using UnityEngine.Networking;

public class WebRequestJSON : MonoBehaviour
{
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        StartCoroutine(GetRequest(""));
    }

    IEnumerator GetRequest(string url)
    {
        using (UnityWebRequest request = UnityWebRequest.Get(url))
        {
            yield return request.SendWebRequest();
            if (request.result == UnityWebRequest.Result.Success)
            {
                Debug.Log("Success");
            }
            else
            {
                Debug.Log("Failed");
            }
        }
    }


};