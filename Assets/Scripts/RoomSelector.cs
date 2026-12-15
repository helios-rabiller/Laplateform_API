using System;
using UnityEngine;
using UnityEngine.EventSystems;

public class RoomSelector : MonoBehaviour
{
    public Camera cam;
    public LayerMask mask = ~0;

    public event Action<RoomView> OnRoomSelected;
    public event Action<RoomView> OnRoomHovered;

    private RoomView lastHovered;

    void Awake()
    {
        if (cam == null) cam = Camera.main;
    }

    void Update()
    {
        RoomView hovered = null;

        bool overUI = EventSystem.current != null && EventSystem.current.IsPointerOverGameObject();
        if (!overUI)
        {
            Ray ray = cam.ScreenPointToRay(Input.mousePosition);
            if (Physics.Raycast(ray, out RaycastHit hit, 1000f, mask))
                hovered = hit.collider.GetComponentInParent<RoomView>();
        }

        if (hovered != lastHovered)
        {
            lastHovered = hovered;
            OnRoomHovered?.Invoke(hovered);
        }

        if (Input.GetMouseButtonDown(0) && hovered != null)
            OnRoomSelected?.Invoke(hovered);
    }
}