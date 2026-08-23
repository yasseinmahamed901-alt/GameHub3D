using UnityEngine;
using UnityEngine.InputSystem;
using System;

/// <summary>
/// Handles all player input
/// </summary>
public class PlayerInput : MonoBehaviour
{
    private PlayerInputActions _inputActions;

    // Events
    public event Action<Vector2> OnMoveInput;
    public event Action<bool> OnRunInput;
    public event Action OnJumpInput;
    public event Action<bool> OnCrouchInput;

    private void Start()
    {
        Debug.Log("[PlayerInput] Initializing input system");

        // Create input actions
        _inputActions = new PlayerInputActions();
        _inputActions.Player.Enable();

        // Subscribe to input actions
        _inputActions.Player.Move.performed += ctx => OnMoveInput?.Invoke(ctx.ReadValue<Vector2>());
        _inputActions.Player.Move.canceled += ctx => OnMoveInput?.Invoke(Vector2.zero);

        _inputActions.Player.Run.started += ctx => OnRunInput?.Invoke(true);
        _inputActions.Player.Run.canceled += ctx => OnRunInput?.Invoke(false);

        _inputActions.Player.Jump.started += ctx => OnJumpInput?.Invoke();

        _inputActions.Player.Crouch.started += ctx => OnCrouchInput?.Invoke(true);
        _inputActions.Player.Crouch.canceled += ctx => OnCrouchInput?.Invoke(false);

        Debug.Log("[PlayerInput] Input subscriptions setup");
    }

    private void OnDestroy()
    {
        if (_inputActions != null)
        {
            _inputActions.Player.Disable();
            _inputActions.Dispose();
        }
    }
}
