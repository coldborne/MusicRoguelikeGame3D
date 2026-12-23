using System;
using UnityEngine;

[RequireComponent(typeof(Mover))]
[RequireComponent(typeof(Rotator))]
[RequireComponent(typeof(Interactor))]
[RequireComponent(typeof(Inventory))]
public class Player : MonoBehaviour, IDamagable
{
    [SerializeField] private int _minHealth;
    [SerializeField] private int _maxHealth;
    [SerializeField] private InputReader _inputReader;

    [SerializeField] private float _lookSensivity = 0.15f;

    private Mover _mover;
    private Rotator _rotator;
    private Interactor _interactor;
    private Vector2 _inputDirection;

    private Health _health;

    private Inventory _inventory;

    public event Action Damaged;
    public event Action Healed;
    public event Action Died;

    private void Awake()
    {
        _mover = GetComponent<Mover>();
        _rotator = GetComponent<Rotator>();
        _interactor = GetComponent<Interactor>();
        _inventory = GetComponent<Inventory>();

        _health = new Health(_minHealth, _maxHealth);
    }

    private void OnEnable()
    {
        _inputReader.MoveDirectionChangingButtonPressed += ChangeInputMoveDirection;
        _inputReader.LookDeltaChangingButtonPressed += Turn;
        _inputReader.InteractButtonPressed += Interact;

        _health.Died += Die;
    }

    private void OnDisable()
    {
        _inputReader.MoveDirectionChangingButtonPressed -= ChangeInputMoveDirection;
        _inputReader.LookDeltaChangingButtonPressed -= Turn;
        _inputReader.InteractButtonPressed -= Interact;

        _health.Died -= Die;
    }

    private void Update()
    {
        Move();
    }

    public bool TryGetDamage(int damage)
    {
        bool isDamaged = _health.TryGetDamage(damage);

        if (isDamaged)
        {
            Damaged?.Invoke();
        }

        return isDamaged;
    }

    public bool TryHeal(int healValue)
    {
        bool canHeal = _health.TryHeal(healValue);

        if (canHeal)
        {
            Healed?.Invoke();
        }

        return canHeal;
    }

    public void Take(Item item)
    {
        if (item is HealingItem healingItem)
        {
            TryHeal(healingItem.HealValue);
            return;
        }

        _inventory.Add(item);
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

    private void Interact()
    {
        _interactor.Interact(this);
    }

    private void Die()
    {
        Died?.Invoke();
    }

    private void ChangeInputMoveDirection(Vector2 inputDirection)
    {
        _inputDirection = inputDirection;
    }
}
