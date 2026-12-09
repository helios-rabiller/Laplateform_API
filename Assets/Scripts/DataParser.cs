using System;
using UnityEngine;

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

public class JSONData
{
    public string exportDate;
    public int totalRooms;
    public RoomsData[] rooms;
}



// public class DataParser : MonoBehaviour
// {
//     // Start is called once before the first execution of Update after the MonoBehaviour is created
//     void Start()
//     {
        
//     }

//     // Update is called once per frame
//     void Update()
//     {
        
//     }
// }
