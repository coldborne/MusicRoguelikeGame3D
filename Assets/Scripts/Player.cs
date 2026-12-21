using UnityEngine;

[RequireComponent(typeof(Mover))]
[RequireComponent(typeof(Rotator))]
public class Player : MonoBehaviour
{
    [SerializeField] private InputReader _inputReader;

    [SerializeField] private float _lookSensivity = 0.15f;

    private Mover _mover;
    private Rotator _rotator;
    private Vector2 _inputDirection;

    private void Awake()
    {
        _mover = GetComponent<Mover>();
        _rotator = GetComponent<Rotator>();
    }

    private void OnEnable()
    {
        _inputReader.MoveDirectionChangingButtonPressed += ChangeInputMoveDirection;
        _inputReader.LookDeltaChangingButtonPressed += Turn;
    }

    private void OnDisable()
    {
        _inputReader.MoveDirectionChangingButtonPressed -= ChangeInputMoveDirection;
        _inputReader.LookDeltaChangingButtonPressed += Turn;
    }

    private void Update()
    {
        Move();
    }

    private void Move()
    {
        Vector3 direction = _inputDirection.x * transform.right +
        _inputDirection.y * transform.forward;

        _mover.Move(direction);
    }

    private void Turn(Vector2 lookDelta)
    {
        _rotator.Rotate(lookDelta.x * _lookSensivity);
    }

    private void ChangeInputMoveDirection(Vector2 inputDirection)
    {
        _inputDirection = inputDirection;
    }
}
