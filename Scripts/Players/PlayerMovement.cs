using UnityEngine;

/// <summary>
/// Handles player movement physics and gravity
/// </summary>
public class PlayerMovement : MonoBehaviour
{
    [SerializeField] private CharacterController characterController;
    [SerializeField] private float gravity = -9.81f;
    [SerializeField] private float terminalVelocity = -53f;

    private Vector3 _velocity = Vector3.zero;
    private float _currentGravity = 0f;

    private void Start()
    {
        if (characterController == null)
            characterController = GetComponent<CharacterController>();

        Debug.Log("[PlayerMovement] Initialized");
    }

    /// <summary>
    /// Move the player
    /// </summary>
    public void Move(Vector2 input, float speed, bool isGrounded)
    {
        // Calculate movement direction based on camera or player facing
        Vector3 moveDirection = transform.forward * input.y + transform.right * input.x;
        moveDirection.y = 0; // Keep movement on horizontal plane
        moveDirection = moveDirection.normalized;

        // Apply gravity
        if (isGrounded && _currentGravity < 0)
        {
            _currentGravity = -2f; // Small negative to keep grounded
        }
        else if (!isGrounded)
        {
            _currentGravity = Mathf.Max(_currentGravity + gravity * Time.deltaTime, terminalVelocity);
        }

        // Apply movement
        Vector3 movement = moveDirection * speed + Vector3.up * _currentGravity;
        characterController.Move(movement * Time.deltaTime);

        // Store for physics calculations
        _velocity = movement;
    }

    /// <summary>
    /// Make the player jump
    /// </summary>
    public void Jump(float jumpForce)
    {
        _currentGravity = jumpForce;
    }

    /// <summary>
    /// Get current velocity
    /// </summary>
    public Vector3 GetVelocity()
    {
        return _velocity;
    }
}
