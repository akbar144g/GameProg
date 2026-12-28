using System;
using UnityEngine;
using UnityEngine.InputSystem;

public class PlayerInput : MonoBehaviour
{
    public Vector2 MoveDirection { get; private set; }
    private PlayerControls playerControls;
    public bool IsFiring { get; private set; }
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Awake()
    {
        playerControls = new PlayerControls();
    }

    private void OnEnable()
    {
        playerControls.Gameplay.Enable();

        playerControls.Gameplay.Move.performed += OnMove;
        playerControls.Gameplay.Move.canceled += OnMove;
        
        playerControls.Gameplay.Fire.performed += OnFireStarted;
        playerControls.Gameplay.Fire.canceled += OnFireCanceled;

    }
    private void OnDisable()
    {
        playerControls.Gameplay.Move.performed -= OnMove;
        playerControls.Gameplay.Move.canceled -= OnMove;
        
        playerControls.Gameplay.Fire.performed -= OnFireStarted;
        playerControls.Gameplay.Fire.canceled -= OnFireCanceled;
        
        playerControls.Gameplay.Disable();
    }

    void OnMove(InputAction.CallbackContext context)
    {
        MoveDirection = context.ReadValue<Vector2>();
    }
    
    private void OnFireStarted(InputAction.CallbackContext context)
    {
        IsFiring = true;
    }
    
    private void OnFireCanceled(InputAction.CallbackContext context)
    {
        IsFiring = false;
    }

}
