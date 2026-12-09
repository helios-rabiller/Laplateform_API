using System;
using UnityEngine;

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

public class DataParser : MonoBehaviour
{
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    // string json = @"{""exportDate"": ""2026-01-30T08:44:51.383Z"", ""totalRooms"": 39,";
    
    void Start()
    {   
        string veryInsaneUglyTest = @"{""exportDate"": ""2026-01-30T08:44:51.383Z"", ""totalRooms"": 39, ""rooms"": [{""id"": ""1847161106"",""name"": ""Jaune-OpenSpace"",""email"": ""c_1887174q0dnsehodk504r6tnmsfdo@resource.calendar.google.com"",""type"": ""OpenSpace"",""capacity"": 100,""building"": ""La-Plateforme-Hangar"",""floor"": ""RDC"",""category"": ""OTHER"",""features"": [],""generatedResourceName"": ""(OpenSpace)-La-Plateforme-Hangar-RDC-Jaune-OpenSpace (100)""}]}";
        JSONData dataparsing = JsonUtility.FromJson<JSONData>(veryInsaneUglyTest);
        Debug.Log($"{dataparsing.exportDate}, {dataparsing.totalRooms}, {dataparsing.rooms[0].id}");
        foreach (RoomsData roomsdata in dataparsing.rooms) {
            Debug.Log($"{roomsdata.id}, {roomsdata.name}, {roomsdata.capacity}");
        }
    }

    // // Update is called once per frame
    // void Update()
    // {
        
    // }
}
