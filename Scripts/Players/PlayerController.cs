using UnityEngine;
using UnityEngine.InputSystem;

/// <summary>
/// Main player controller - handles movement, input, and animation
/// </summary>
public class PlayerController : MonoBehaviour
{
    [Header("Movement")]
    [SerializeField] private float walkSpeed = 5f;
    [SerializeField] private float runSpeed = 10f;
    [SerializeField] private float jumpForce = 5f;
    [SerializeField] private float crouchSpeed = 2.5f;
    [SerializeField] private float groundDrag = 5f;
    [SerializeField] private float airDrag = 2f;

    [Header("Ground Check")]
    [SerializeField] private float groundCheckDistance = 0.2f;
    [SerializeField] private LayerMask groundLayer;

    [Header("References")]
    [SerializeField] private CharacterController characterController;
    [SerializeField] private Transform groundCheckPoint;
    [SerializeField] private Animator animator;

    private PlayerMovement _playerMovement;
    private PlayerInput _playerInput;
    private PlayerData _playerData;

    // Input values
    private Vector2 _moveInput;
    private bool _isRunning = false;
    private bool _isCrouching = false;
    private bool _isJumping = false;

    // State
    private bool _isGrounded = false;
    private Vector3 _velocity = Vector3.zero;
    private float _currentSpeed = 0f;

    private void Start()
    {
        Debug.Log("[PlayerController] Initializing player controller");

        // Get components
        if (characterController == null)
            characterController = GetComponent<CharacterController>();
        if (animator == null)
            animator = GetComponent<Animator>();

        _playerMovement = GetComponent<PlayerMovement>();
        _playerInput = GetComponent<PlayerInput>();
        _playerData = GameManager.Instance.PlayerData;

        if (_playerMovement != null && _playerInput != null)
        {
            // Subscribe to input events
            _playerInput.OnMoveInput += HandleMoveInput;
            _playerInput.OnRunInput += HandleRunInput;
            _playerInput.OnJumpInput += HandleJumpInput;
            _playerInput.OnCrouchInput += HandleCrouchInput;

            Debug.Log("[PlayerController] Input subscriptions setup");
        }
    }

    private void Update()
    {
        // Check if grounded
        CheckGrounded();

        // Apply movement
        if (_playerMovement != null)
        {
            _playerMovement.Move(_moveInput, _currentSpeed, _isGrounded);
        }

        // Update animations
        UpdateAnimations();
    }

    /// <summary>
    /// Check if player is on ground
    /// </summary>
    private void CheckGrounded()
    {
        _isGrounded = Physics.CheckSphere(groundCheckPoint.position, groundCheckDistance, groundLayer);
    }

    /// <summary>
    /// Handle movement input
    /// </summary>
    private void HandleMoveInput(Vector2 input)
    {
        _moveInput = input;
        
        // Determine current speed
        if (input.magnitude > 0)
        {
            _currentSpeed = _isCrouching ? crouchSpeed : (_isRunning ? runSpeed : walkSpeed);
        }
        else
        {
            _currentSpeed = 0f;
        }
    }

    /// <summary>
    /// Handle running input
    /// </summary>
    private void HandleRunInput(bool isRunning)
    {
        _isRunning = isRunning && !_isCrouching;
        Debug.Log($"[PlayerController] Running: {_isRunning}");
    }

    /// <summary>
    /// Handle jump input
    /// </summary>
    private void HandleJumpInput()
    {
        if (_isGrounded && !_isCrouching)
        {
            _isJumping = true;
            if (_playerMovement != null)
            {
                _playerMovement.Jump(jumpForce);
            }
            Debug.Log("[PlayerController] Jump!");
        }
    }

    /// <summary>
    /// Handle crouch input
    /// </summary>
    private void HandleCrouchInput(bool isCrouching)
    {
        _isCrouching = isCrouching;
        _isRunning = false; // Can't run while crouching
        Debug.Log($"[PlayerController] Crouching: {_isCrouching}");
    }

    /// <summary>
    /// Update animator parameters based on current state
    /// </summary>
    private void UpdateAnimations()
    {
        if (animator == null)
            return;

        // Speed parameter
        animator.SetFloat("Speed", _currentSpeed);

        // Grounded parameter
        animator.SetBool("IsGrounded", _isGrounded);

        // Running parameter
        animator.SetBool("IsRunning", _isRunning);

        // Crouching parameter
        animator.SetBool("IsCrouching", _isCrouching);

        // Jumping parameter
        if (_isJumping && _isGrounded)
        {
            _isJumping = false;
        }
        animator.SetBool("IsJumping", _isJumping);
    }

    /// <summary>
    /// Get player data
    /// </summary>
    public PlayerData GetPlayerData()
    {
        return _playerData;
    }

    /// <summary>
    /// Check if player is grounded
    /// </summary>
    public bool IsGrounded => _isGrounded;

    /// <summary>
    /// Get current movement speed
    /// </summary>
    public float CurrentSpeed => _currentSpeed;
}
