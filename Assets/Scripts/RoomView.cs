using UnityEngine;

// À poser sur chaque salle du modèle 3D (avec un Collider).
// roomId = le champ "id" du JSON (à copier-coller depuis rooms.json).
public class RoomView : MonoBehaviour
{
    public string roomId;
    [SerializeField] private Renderer targetRenderer;

    public RoomsData Current { get; private set; }
    public bool HasError { get; private set; }

    void Awake()
    {
        if (targetRenderer == null) targetRenderer = GetComponentInChildren<Renderer>();
    }

    public void Apply(RoomsData data, RoomStyleSO style)
    {
        Current = data;
        HasError = false;
        SetColor(style.GetColor(data));
    }

    public void SetUnknown(RoomStyleSO style)
    {
        HasError = true;
        SetColor(style.unknownColor);
    }

    private void SetColor(Color c)
    {
        if (targetRenderer != null) targetRenderer.material.color = c;
    }
}