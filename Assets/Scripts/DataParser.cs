using System;
using System.IO;
using UnityEngine;


// BESPOKE DATA SERIALIZATION OF THE ROOMS.JSON FILE
[System.Serializable]
public class RoomsData
{
    public int id; //"1847161106",
    public string name; // "Jaune-OpenSpace",
    public string email; // "c_1887174q0dnsehodk504r6tnmsfdo@resource.calendar.google.com",
    public string type; // "OpenSpace"
    public int capacity; // 100
    public string building; // "La-Plateforme-Hangar",
    public string floor; // "RDC"
    public string category; // "OTHER"
    public string[] features; // []
    public string generatedResourceName; // "(OpenSpace)-La-Plateforme-Hangar-RDC-Jaune-OpenSpace (100)"
}

[System.Serializable]
public class JSONData
{
    public string exportDate;
    public int totalRooms;
    public RoomsData[] rooms;
}

// BESPOKE DATA SERIALIZATION OF ROOMSTATUSCAMPUS API
[System.Serializable]
public class APIBuildingInfo
{
    public string id;
    public string name; 
}

[System.Serializable]
public class APIEventInfo
{
    public string title;
    public string start;
    public string end;
    public string organizer;
}

[System.Serializable]
public class APIRoomsData
{
    public string code;
    public string name;
    public APIBuildingInfo building;
    public int floor;
    public int capacity;
    public string type;
    public string status;
    public APIEventInfo currentEvent;
    public APIEventInfo nextEvent;
}

[System.Serializable]
public class APIData
{
    public string timestamp;
    public string[] filters;
    public int count;
    public APIRoomsData[] rooms;
};
public class DataParser : MonoBehaviour
{
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    // string json = @"{""exportDate"": ""2026-01-30T08:44:51.383Z"", ""totalRooms"": 39,";
    
    void Start()
    {   
        // string json = File.ReadAllText(Application.dataPath + "/DataJSON/rooms.json");
        // JSONData dataparsing = JsonUtility.FromJson<JSONData>(json);
        // Debug.Log($"{dataparsing.exportDate}, {dataparsing.totalRooms}, {dataparsing.rooms[0].id}");
        // foreach (RoomsData roomsdata in dataparsing.rooms) {
        //     Debug.Log($"{roomsdata.id}, {roomsdata.name}, {roomsdata.capacity}");
        // }
    }

    // // Update is called once per frame
    // void Update()
    // {
        
    // }
}
