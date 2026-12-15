using UnityEngine;
using UnityEngine.InputSystem;

public class FreeCameraController : MonoBehaviour
{
    [Header("Vitesses")]
    public float moveSpeed = 10f;
    public float verticalSpeed = 8f;
    public float sprintMultiplier = 2f;

    [Header("Rotation (clic droit)")]
    public float lookSensitivity = 0.15f;
    public float maxLookAngle = 85f;

    private float pitch = 0f;
    private float yaw = 0f;

    void Start()
    {
        Vector3 angles = transform.eulerAngles;
        yaw = angles.y;
        pitch = angles.x;
        if (pitch > 180f) pitch -= 360f;
    }

    void Update()
    {
        if (Mouse.current == null || Keyboard.current == null)
            return;

        HandleRotation();
        HandleMovement();
    }

    void HandleRotation()
    {
        Mouse mouse = Mouse.current;

        if (mouse.rightButton.isPressed)
        {
            Cursor.lockState = CursorLockMode.Locked;
            Cursor.visible = false;

            Vector2 mouseDelta = mouse.delta.ReadValue();
            yaw += mouseDelta.x * lookSensitivity;
            pitch -= mouseDelta.y * lookSensitivity;
            pitch = Mathf.Clamp(pitch, -maxLookAngle, maxLookAngle);

            transform.eulerAngles = new Vector3(pitch, yaw, 0f);
        }
        else
        {
            Cursor.lockState = CursorLockMode.None;
            Cursor.visible = true;
        }
    }

    void HandleMovement()
    {
        Keyboard kb = Keyboard.current;

        float speed = moveSpeed;
        if (kb.leftShiftKey.isPressed)
        {
            speed *= sprintMultiplier;
        }

        // ZQSD / WASD / Flèches
        float moveX = 0f;
        if (kb.dKey.isPressed || kb.rightArrowKey.isPressed) moveX += 1f;
        if (kb.qKey.isPressed || kb.aKey.isPressed || kb.leftArrowKey.isPressed) moveX -= 1f;

        float moveZ = 0f;
        if (kb.zKey.isPressed || kb.wKey.isPressed || kb.upArrowKey.isPressed) moveZ += 1f;
        if (kb.sKey.isPressed || kb.downArrowKey.isPressed) moveZ -= 1f;

        Vector3 forwardFlat = Vector3.ProjectOnPlane(transform.forward, Vector3.up).normalized;
        Vector3 rightFlat = Vector3.ProjectOnPlane(transform.right, Vector3.up).normalized;

        Vector3 moveDirection = new Vector3(moveX, 0f, moveZ).sqrMagnitude > 0.001f
            ? (forwardFlat * moveZ + rightFlat * moveX).normalized * speed
            : Vector3.zero;

        float verticalInput = 0f;
        if (kb.spaceKey.isPressed) verticalInput += 1f;
        if (kb.leftCtrlKey.isPressed || kb.rightCtrlKey.isPressed) verticalInput -= 1f;

        Vector3 totalMove = moveDirection + Vector3.up * (verticalInput * verticalSpeed);

        transform.position += totalMove * Time.deltaTime;
    }
}