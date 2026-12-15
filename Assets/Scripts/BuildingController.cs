using System;
using System.Collections.Generic;
using UnityEngine;

// Fait le lien entre les données parsées et les salles de la scène
public class BuildingController : MonoBehaviour
{
    public BuildingConfigSO config;
    public DataParser parser;

    public event Action<RoomView> OnRoomUpdated;

    private readonly Dictionary<string, RoomView> views = new();

    void Awake()
    {
        foreach (var v in FindObjectsByType<RoomView>(FindObjectsSortMode.None))
        {
            if (string.IsNullOrEmpty(v.roomId))
            {
                Debug.LogWarning($"RoomView sans roomId sur {v.name}", v);
                continue;
            }
            if (!views.TryAdd(v.roomId, v))
                Debug.LogWarning($"roomId en double : {v.roomId}", v);
        }
    }

    void OnEnable()  { parser.OnRoomsParsed += Apply; }
    void OnDisable() { parser.OnRoomsParsed -= Apply; }

    // Bouton "refresh"
    public void Refresh() { parser.source.Refresh(); }

    private void Apply(RoomsData[] rooms)
    {
        var byId = new Dictionary<string, RoomsData>();
        foreach (var r in rooms) byId[r.id] = r;

        foreach (var kv in views)
        {
            if (byId.TryGetValue(kv.Key, out var data)) kv.Value.Apply(data, config.style);
            else
            {
                Debug.LogWarning($"Aucune donnée pour la salle {kv.Key} ({kv.Value.name})");
                kv.Value.SetUnknown(config.style);
            }
            OnRoomUpdated?.Invoke(kv.Value);
        }
    }
}