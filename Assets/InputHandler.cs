using System;
using UnityEngine;
using UnityEngine.InputSystem;

public class InputHandler : MonoBehaviour
{
    private PlayerInputs _playerInputs;
    private void Awake()
    {
        _playerInputs = new PlayerInputs();
        _playerInputs.Player.Enable();
        _playerInputs.Player.Jump.performed += PlayerJump;
    }

    private void PlayerJump(InputAction.CallbackContext context)
    {
        Debug.Log(context);
        if (context.ReadValueAsButton())
        {
            PlayerMovement.Instance.HandleJump();
        }
    }

    public Vector2 GetMovementVector2Normalized()
    {
        Vector2 inputVector = _playerInputs.Player.Move.ReadValue<Vector2>();
        return inputVector;
    }
}
