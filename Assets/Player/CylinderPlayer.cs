using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.Rendering;

[RequireComponent(typeof(CharacterController))]
public sealed class CylinderPlayer : MonoBehaviour
{
    [SerializeField, Min(0f)] private float moveSpeed = 1.6f;
    [SerializeField, Min(0f), Tooltip("Degrees per pixel of mouse movement.")]
    private float mouseSensitivity = 0.12f;
    [SerializeField] private Transform view;

    private CharacterController controller;
    private InputAction move;
    private InputAction look;
    private float pitch;
    private float verticalSpeed;
    private bool controlsActive;

    private void Awake()
    {
        controller = GetComponent<CharacterController>();
        move = InputSystem.actions.FindAction("Player/Move", throwIfNotFound: true);
        look = InputSystem.actions.FindAction("Player/Look", throwIfNotFound: true);
        pitch = Mathf.DeltaAngle(0f, view.localEulerAngles.x);

        // Keep the cylinder visible in the editor, but out of the first-person view.
        foreach (MeshRenderer body in GetComponentsInChildren<MeshRenderer>())
            body.shadowCastingMode = ShadowCastingMode.ShadowsOnly;
    }

    private void OnEnable() => CaptureMouse(true);
    private void OnDisable() => CaptureMouse(false);

    private void OnApplicationFocus(bool focused)
    {
        if (!focused)
            CaptureMouse(false);
    }

    private void CaptureMouse(bool capture)
    {
        controlsActive = capture;
        Cursor.lockState = capture ? CursorLockMode.Locked : CursorLockMode.None;
        Cursor.visible = !capture;
    }

    private void Update()
    {
        if (Keyboard.current?.escapeKey.wasPressedThisFrame == true)
        {
            CaptureMouse(false);
            return;
        }

        if (!controlsActive)
        {
            if (Mouse.current?.leftButton.wasPressedThisFrame == true)
                CaptureMouse(true);
            return;
        }

        // Mouse delta already represents the full movement since the previous frame.
        Vector2 delta = look.ReadValue<Vector2>() * mouseSensitivity;
        transform.Rotate(0f, delta.x, 0f);
        pitch = Mathf.Clamp(pitch - delta.y, -85f, 85f);
        view.localRotation = Quaternion.Euler(pitch, 0f, 0f);

        Vector2 input = Vector2.ClampMagnitude(move.ReadValue<Vector2>(), 1f);
        Vector3 direction = transform.right * input.x + transform.forward * input.y;

        if (controller.isGrounded && verticalSpeed < 0f)
            verticalSpeed = -1f;

        verticalSpeed += Physics.gravity.y * Time.deltaTime;
        Vector3 velocity = direction * moveSpeed + Vector3.up * verticalSpeed;
        controller.Move(velocity * Time.deltaTime);
    }
}
