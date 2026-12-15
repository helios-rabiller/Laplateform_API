using System;
using UnityEngine;

// Couleur d'une salle selon une clé (ici : son "type", sinon sa "category").
[CreateAssetMenu(menuName = "Viewer/Room Style", fileName = "RoomStyle")]
public class RoomStyleSO : ScriptableObject
{
    [Serializable]
    public struct Entry
    {
        public string key;
        public Color color;
    }

    public Entry[] entries =
    {
        new Entry { key = "OpenSpace",        color = new Color(0.30f, 0.60f, 0.90f) },
        new Entry { key = "Salle de travail", color = new Color(0.30f, 0.80f, 0.50f) },
        new Entry { key = "Salle de réunion", color = new Color(0.95f, 0.70f, 0.20f) },
        new Entry { key = "CONFERENCE_ROOM",  color = new Color(0.80f, 0.40f, 0.80f) },
    };
    public Color unknownColor = Color.gray;

    public Color GetColor(RoomsData room)
    {
        if (room != null)
        {
            if (!string.IsNullOrEmpty(room.color) &&
                ColorUtility.TryParseHtmlString(room.color, out var custom))
                return custom;

            if (TryFind(room.type, out var c)) return c;
            if (TryFind(room.category, out c)) return c;
        }
        return unknownColor;
    }

    private bool TryFind(string key, out Color color)
    {
        color = default;
        if (string.IsNullOrEmpty(key)) return false;
        foreach (var e in entries)
            if (string.Equals(e.key, key, StringComparison.OrdinalIgnoreCase))
            {
                color = e.color;
                return true;
            }
        return false;
    }
}
