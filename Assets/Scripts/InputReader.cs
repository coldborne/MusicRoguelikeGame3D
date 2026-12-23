using System;
using UnityEngine;
using UnityEngine.InputSystem;

public class InputReader : MonoBehaviour
{
    [SerializeField] private InputActionReference _moveAction;
    [SerializeField] private InputActionReference _lookAction;
    [SerializeField] private InputActionReference _attackAction;
    [SerializeField] private InputActionReference _interactAction;

    public event Action<Vector2> AttackButtonPressed;
    public event Action<Vector2> MoveDirectionChangingButtonPressed;
    public event Action<Vector2> LookDeltaChangingButtonPressed;
    public event Action InteractButtonPressed;

    private Vector2 _moveDirection;

    private void Update()
    {
        ReadPointer();
        ReadMoveDirection();
        ReadLookDelta();
        ReadInteraction();
    }

    private void OnEnable()
    {
        _moveAction.action.Enable();
        _lookAction.action.Enable();
        _attackAction.action.Enable();
        _interactAction.action.Enable();
    }

    private void OnDisable()
    {
        _moveAction.action.Disable();
        _lookAction.action.Disable();
        _attackAction.action.Disable();
        _interactAction.action.Disable();
    }

    private void ReadPointer()
    {
        Pointer pointer = Pointer.current;

        if (pointer == null)
        {
            return;
        }

        Vector2 position = pointer.position.ReadValue();

        if (pointer.press.wasPressedThisFrame)
        {
            AttackButtonPressed?.Invoke(position);
        }
    }

    private void ReadMoveDirection()
    {
        Vector2 direction = _moveAction.action.ReadValue<Vector2>();

        if (direction != _moveDirection)
        {
            _moveDirection = direction;
            MoveDirectionChangingButtonPressed?.Invoke(_moveDirection);
        }
    }

    private void ReadLookDelta()
    {
        Vector2 lookDelta = _lookAction.action.ReadValue<Vector2>();

        if (lookDelta != Vector2.zero)
        {
            LookDeltaChangingButtonPressed?.Invoke(lookDelta);
        }
    }

    private void ReadInteraction()
    {
        if (_interactAction.action.WasPressedThisFrame())
        {
            InteractButtonPressed?.Invoke();
        }
    }
}
