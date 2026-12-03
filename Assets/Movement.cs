using UnityEngine;
using UnityEngine.InputSystem;

[RequireComponent(typeof(CharacterController))]
public class PlayerMovement : MonoBehaviour
{
    [Header("Movement")]
    public float moveSpeed = 6f;
    public float jumpHeight = 1.5f;
    public float gravity = -19.62f;

    [Header("Camera Look")]
    public Transform playerCamera;
    public float mouseSensitivity = 0.15f;

    private CharacterController controller;
    private Vector3 velocity;
    private bool isGrounded;
    private float xRotation = 0f;

    void Start()
    {
        controller = GetComponent<CharacterController>();

        // Locks and hides the cursor while playing (press ESC in Editor to unlock)
        Cursor.lockState = CursorLockMode.Locked;
    }

    void Update()
    {
        // --- 1. MOUSE LOOK ---
        var mouse = Mouse.current;
        if (mouse != null && playerCamera != null)
        {
            Vector2 mouseDelta = mouse.delta.ReadValue() * mouseSensitivity;

            // Tilt camera up and down (clamped so you can't flip upside down)
            xRotation -= mouseDelta.y;
            xRotation = Mathf.Clamp(xRotation, -90f, 90f);
            playerCamera.localRotation = Quaternion.Euler(xRotation, 0f, 0f);

            // Rotate the player Capsule left and right
            transform.Rotate(Vector3.up * mouseDelta.x);
        }

        // --- 2. GROUND CHECK & MOVEMENT ---
        isGrounded = controller.isGrounded;
        if (isGrounded && velocity.y < 0)
        {
            velocity.y = -2f;
        }

        Vector2 input = Vector2.zero;
        var keyboard = Keyboard.current;
        if (keyboard != null)
        {
            if (keyboard.wKey.isPressed || keyboard.upArrowKey.isPressed) input.y += 1f;
            if (keyboard.sKey.isPressed || keyboard.downArrowKey.isPressed) input.y -= 1f;
            if (keyboard.dKey.isPressed || keyboard.rightArrowKey.isPressed) input.x += 1f;
            if (keyboard.aKey.isPressed || keyboard.leftArrowKey.isPressed) input.x -= 1f;
        }

        if (input.sqrMagnitude > 1f) input.Normalize();

        Vector3 move = transform.right * input.x + transform.forward * input.y;
        controller.Move(move * moveSpeed * Time.deltaTime);

        // --- 3. JUMP & GRAVITY ---
        if (keyboard != null && keyboard.spaceKey.wasPressedThisFrame && isGrounded)
        {
            velocity.y = Mathf.Sqrt(jumpHeight * -2f * gravity);
        }

        velocity.y += gravity * Time.deltaTime;
        controller.Move(velocity * Time.deltaTime);
    }
}
