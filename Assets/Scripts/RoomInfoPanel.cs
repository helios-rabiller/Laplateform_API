using System.Text;
using TMPro;
using UnityEngine;

public class RoomInfoPanel : MonoBehaviour
{
    public BuildingController controller;
    public RoomSelector selector;
    public GameObject panelRoot;
    public TMP_Text titleText;
    public TMP_Text bodyText;

    [Tooltip("Coché : le panneau s'affiche au survol. Un clic le fixe jusqu'à ce que tu le fermes.")]
    public bool showOnHover = true;

    private RoomView selected;
    private bool pinned;

    void OnEnable()
    {
        selector.OnRoomSelected += OnClicked;
        selector.OnRoomHovered += OnHover;
        controller.OnRoomUpdated += OnUpdated;
    }

    void OnDisable()
    {
        selector.OnRoomSelected -= OnClicked;
        selector.OnRoomHovered -= OnHover;
        controller.OnRoomUpdated -= OnUpdated;
    }

    void Start() { panelRoot.SetActive(false); }

    public void Hide()
    {
        pinned = false;
        selected = null;
        panelRoot.SetActive(false);
    }

    private void OnClicked(RoomView v)
    {
        pinned = true;
        Show(v);
    }

    private void OnHover(RoomView v)
    {
        if (!showOnHover || pinned) return;
        if (v == null) Hide(); else Show(v);
    }

    private void OnUpdated(RoomView v)
    {
        if (v == selected) Show(v);   
    }

    private void Show(RoomView v)
    {
        selected = v;
        panelRoot.SetActive(true);

        if (v.Current == null || v.HasError)
        {
            titleText.text = v.roomId;
            bodyText.text = "Données indisponibles";
            return;
        }

        var r = v.Current;
        titleText.text = r.name;

        var sb = new StringBuilder();
        sb.AppendLine($"Type : {(string.IsNullOrEmpty(r.type) ? "non précisé" : r.type)}");
        sb.AppendLine($"Capacité : {r.capacity} personnes");
        sb.AppendLine($"Bâtiment : {r.building}");
        sb.AppendLine($"Étage : {r.floor}");
        sb.AppendLine($"Catégorie : {r.category}");
        if (r.features != null && r.features.Length > 0)
            sb.AppendLine($"Équipements : {string.Join(", ", r.features)}");
        bodyText.text = sb.ToString();
    }
}