using UnityEngine;

[RequireComponent(typeof(Mover))]
public class Player : MonoBehaviour
{
    [SerializeField] private InputReader _inputReader;
    private Mover _mover;
    private Vector2 _inputDirection;

    private void Awake()
    {
        _mover = GetComponent<Mover>();
    }

    private void OnEnable()
    {
        _inputReader.MoveDirectionChangingButtonPressed += ChangeInputMoveDirection;
    }

    private void OnDisable()
    {
        _inputReader.MoveDirectionChangingButtonPressed += ChangeInputMoveDirection;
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

    private void ChangeInputMoveDirection(Vector2 inputDirection)
    {
        _inputDirection = inputDirection;
    }
}
