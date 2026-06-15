using System;
using System.Collections;
using System.Collections.Generic;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.InputSystem;

public class GameInput : MonoBehaviour
{
    public static GameInput Instance { get; private set; }

    private PlayerInputActions _playerInputActions;

    public event EventHandler onPlayerAttack;
    public event EventHandler onPlayerDash;

    private void Awake()
    {
        Instance = this;
        _playerInputActions = new PlayerInputActions();
        _playerInputActions.Enable();

        _playerInputActions.Combat.Attack.started += PlayerAttack_started; // started - срабатывает сразу при нажатии кнопки
        _playerInputActions.Player.Dash.performed += PlayerDash_performed; // performed -  срабатывает после отпускания кнопки

    }

    private void PlayerDash_performed(InputAction.CallbackContext obj)
    {
        onPlayerDash?.Invoke(this, EventArgs.Empty);
    }

    public Vector2 GetMovementActions()
    {
        Vector2 inputVector = _playerInputActions.Player.Move.ReadValue<Vector2>();

        return inputVector;
    }

    public Vector2 GetMousePosition()
    {
        Vector2 mousePos = Mouse.current.position.ReadValue();
        return mousePos;
    }

    public void DisableMovement()
    {
        _playerInputActions.Disable();
    }

    private void PlayerAttack_started(InputAction.CallbackContext obj)
    {
        onPlayerAttack?.Invoke(this, EventArgs.Empty);
    }
}
