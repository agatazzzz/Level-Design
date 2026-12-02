
using UnityEngine;
using UnityEngine.InputSystem;

[RequireComponent(typeof(CharacterController))]
public class PlayerMovement : MonoBehaviour
{
    public float walkSpeed = 5f;
    public float runSpeed = 8f;
    public float jumpHeight = 1.8f;
    public float gravity = -20f;
    public float mouseSensitivity = 0.15f;

    private CharacterController controller;
    private Transform playerCamera;
    private float verticalVelocity;
    private float cameraRotation;
    private Vector3 spawnPosition;

    void Start()
    {
        controller = GetComponent<CharacterController>();
        playerCamera = GetComponentInChildren<Camera>().transform;
        spawnPosition = transform.position;

        Cursor.lockState = CursorLockMode.Locked;
        Cursor.visible = false;
    }

    void Update()
    {
        var keyboard = Keyboard.current;
        var mouse = Mouse.current;

        if (keyboard == null || mouse == null)
            return;

        if (keyboard.escapeKey.wasPressedThisFrame)
        {
            Cursor.lockState = CursorLockMode.None;
            Cursor.visible = true;
        }

        if (mouse.leftButton.wasPressedThisFrame)
        {
            Cursor.lockState = CursorLockMode.Locked;
            Cursor.visible = false;
        }

        if (Cursor.lockState == CursorLockMode.Locked)
        {
            Vector2 look = mouse.delta.ReadValue();

            transform.Rotate(0, look.x * mouseSensitivity, 0);

            cameraRotation -= look.y * mouseSensitivity;
            cameraRotation = Mathf.Clamp(cameraRotation, -85f, 85f);

            playerCamera.localRotation =
                Quaternion.Euler(cameraRotation, 0, 0);
        }

        float x = 0;
        float z = 0;

        if (keyboard.wKey.isPressed) z += 1;
        if (keyboard.sKey.isPressed) z -= 1;
        if (keyboard.dKey.isPressed) x += 1;
        if (keyboard.aKey.isPressed) x -= 1;

        float speed = keyboard.leftShiftKey.isPressed
            ? runSpeed : walkSpeed;

        Vector3 movement =
            transform.right * x + transform.forward * z;

        movement = Vector3.ClampMagnitude(movement, 1f);

        if (controller.isGrounded)
        {
            verticalVelocity = -2f;

            if (keyboard.spaceKey.wasPressedThisFrame)
            {
                verticalVelocity =
                    Mathf.Sqrt(jumpHeight * -2f * gravity);
            }
        }

        verticalVelocity += gravity * Time.deltaTime;

        movement *= speed;
        movement.y = verticalVelocity;

        controller.Move(movement * Time.deltaTime);

        if (transform.position.y < -20f ||
            keyboard.rKey.wasPressedThisFrame)
        {
            controller.enabled = false;
            transform.position = spawnPosition;
            verticalVelocity = 0;
            controller.enabled = true;
        }
    }
}
