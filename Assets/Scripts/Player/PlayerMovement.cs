using UnityEngine;

/// <summary>
/// Handles third-person player movement using Unity's CharacterController.
/// Supports WASD / arrow-key movement with smooth rotation toward the movement direction.
/// Movement speed is configurable; default is 5 units per second.
/// </summary>
[RequireComponent(typeof(CharacterController))]
public class PlayerMovement : MonoBehaviour
{
    [Header("Movement Settings")]
    [Tooltip("Movement speed in units per second.")]
    public float moveSpeed = 5f;

    [Tooltip("How quickly the player rotates to face the movement direction (degrees per second).")]
    public float rotationSpeed = 10f;

    [Tooltip("Gravity applied when the player is airborne (units per second squared).")]
    public float gravity = -9.81f;

    [Tooltip("Force applied when jumping (Space key).")]
    public float jumpForce = 7f;

    // Reference to the CharacterController component attached to the same GameObject.
    private CharacterController controller;

    // Current downward velocity used for gravity calculation.
    private float verticalVelocity = 0f;

    // Whether the player is currently on the ground.
    private bool isGrounded = true;

    /// <summary>
    /// Unity Awake — cache the CharacterController reference.
    /// </summary>
    private void Awake()
    {
        controller = GetComponent<CharacterController>();
    }

    /// <summary>
    /// Unity Update — read input, apply movement and rotation, handle gravity.
    /// </summary>
    private void Update()
    {
        MovePlayer();
    }

    /// <summary>
    /// Reads horizontal/vertical input, moves the player, and smoothly rotates
    /// the capsule to face the direction of travel.
    /// </summary>
    private void MovePlayer()
    {
        // Read WASD / arrow key input. Returns -1 to 1 on each axis.
        float horizontal = Input.GetAxis("Horizontal");
        float vertical = Input.GetAxis("Vertical");

        // Build a movement direction relative to world space.
        // We flatten movement to the XZ plane (no flying).
        Vector3 moveDirection = new Vector3(horizontal, 0f, vertical).normalized;

        // If there is meaningful input, rotate and move.
        if (moveDirection.magnitude >= 0.1f)
        {
            // Calculate the target rotation (yaw) based on movement direction.
            float targetAngle = Mathf.Atan2(moveDirection.x, moveDirection.z) * Mathf.Rad2Deg;

            // Smoothly rotate the player toward the target angle.
            Quaternion targetRotation = Quaternion.Euler(0f, targetAngle, 0f);
            transform.rotation = Quaternion.Slerp(
                transform.rotation,
                targetRotation,
                rotationSpeed * Time.deltaTime
            );

            // Apply horizontal movement.
            Vector3 horizontalMove = moveDirection * moveSpeed;
            controller.Move(horizontalMove * Time.deltaTime);
        }

        // Check if grounded.
        isGrounded = controller.isGrounded;

        // Jump when Space is pressed and the player is on the ground.
        if (isGrounded && Input.GetKeyDown(KeyCode.Space))
        {
            verticalVelocity = jumpForce;
            isGrounded = false;
        }

        // Apply gravity. If grounded, reset vertical velocity; otherwise accumulate.
        if (isGrounded && verticalVelocity < 0f)
        {
            verticalVelocity = -2f; // small downward force keeps the player planted
        }
        else
        {
            verticalVelocity += gravity * Time.deltaTime;
        }

        // Apply vertical movement (gravity / jump).
        controller.Move(new Vector3(0f, verticalVelocity, 0f) * Time.deltaTime);
    }
}