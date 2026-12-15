using System;
using System.Collections.Generic;
using UnityEngine;


// BESPOKE DATA SERIALIZATION OF THE ROOMS.JSON FILE
[System.Serializable]
public class RoomsData
{
    public string id; // "1847161106" (string : c'est du texte dans le JSON et trop grand pour un int)
    public string name; // "Jaune-OpenSpace",
    public string email; // "c_1887174q0dnsehodk504r6tnmsfdo@resource.calendar.google.com",
    public string type; // "OpenSpace" (absent pour certaines salles => null)
    public int capacity; // 100
    public string building; // "La-Plateforme-Hangar",
    public string floor; // "RDC"
    public string category; // "OTHER"
    public string[] features; // []
    public string generatedResourceName; // "(OpenSpace)-La-Plateforme-Hangar-RDC-Jaune-OpenSpace (100)"
    public string color; // optionnel
}

[System.Serializable]
public class JSONData
{
    public string exportDate;
    public int totalRooms;
    public RoomsData[] rooms;
}

// BESPOKE DATA SERIALIZATION OF ROOMSTATUSCAMPUS API (non utilisé pour l'instant)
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

// Transforme le JSON brut en données exploitables (sans toucher à la scène)
public class DataParser : MonoBehaviour
{
    public BuildingConfigSO config;
    public WebRequestJSON source;

    public event Action<RoomsData[]> OnRoomsParsed;
    public JSONData LastData { get; private set; }

    void OnEnable()  { source.OnJsonReceived += Parse; }
    void OnDisable() { source.OnJsonReceived -= Parse; }

    public void Parse(string json)
    {
        JSONData data;
        try
        {
            data = JsonUtility.FromJson<JSONData>(json);
        }
        catch (Exception e)
        {
            Debug.LogWarning($"JSON illisible : {e.Message}");
            return;   // on garde l'affichage précédent
        }

        if (data == null || data.rooms == null)
        {
            Debug.LogWarning("JSON sans liste 'rooms' : ignoré.");
            return;
        }
        if (data.totalRooms != data.rooms.Length)
            Debug.LogWarning($"totalRooms={data.totalRooms} mais {data.rooms.Length} salles reçues.");

        var kept = new List<RoomsData>();
        foreach (var r in data.rooms)
        {
            if (r == null || string.IsNullOrEmpty(r.id))
            {
                Debug.LogWarning("Salle sans id ignorée.");
                continue;
            }
            if (!string.IsNullOrEmpty(config.buildingFilter) && r.building != config.buildingFilter)
                continue;
            kept.Add(r);
        }

        LastData = data;
        Debug.Log($"{data.exportDate} : {kept.Count} salles retenues sur {data.rooms.Length}");
        OnRoomsParsed?.Invoke(kept.ToArray());
    }

    // VERSION API (désactivée) : convertit la réponse de l'API vers RoomsData
    // pour que le reste du projet (RoomView, style, panneau) ne change pas.
    // public void ParseApi(string json)
    // {
    //     APIData data = JsonUtility.FromJson<APIData>(json);
    //     var list = new List<RoomsData>();
    //     foreach (var a in data.rooms)
    //     {
    //         list.Add(new RoomsData
    //         {
    //             id = a.code,
    //             name = a.name,
    //             type = a.type,
    //             capacity = a.capacity,
    //             building = a.building != null ? a.building.name : null,
    //             floor = a.floor.ToString(),
    //         });
    //     }
    //     OnRoomsParsed?.Invoke(list.ToArray());
    // }
}