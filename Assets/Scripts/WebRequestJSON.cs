using System.Collections;
using System.IO;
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
                // string responseString = request.downloadHandler.text;
                APIData responseString = JsonUtility.FromJson<APIData>(request.downloadHandler.text);
                // foreach (APIRoomsData roomsdata in responseString.rooms)
                // {
                //     Debug.Log(roomsdata.name);  
                // }
            }
            else // We take data from JSON
            {
                Debug.Log("Failed!");
                string json = File.ReadAllText(Application.dataPath + "/DataJSON/rooms.json");
                JSONData dataparsing = JsonUtility.FromJson<JSONData>(json);
                Debug.Log($"{dataparsing.exportDate}, {dataparsing.totalRooms}, {dataparsing.rooms[0].id}");
                foreach (RoomsData roomsdata in dataparsing.rooms) {
                    Debug.Log($"{roomsdata.id}, {roomsdata.name}, {roomsdata.capacity}");
                }
            }
        }
    }


};