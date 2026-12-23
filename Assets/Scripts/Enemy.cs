using System;
using UnityEngine;

public class Enemy : MonoBehaviour, IDamagable
{
    [SerializeField] private int _minHealth = 0;
    [SerializeField] private int _maxHealth = 100;
    [SerializeField] private Attacker _attacker;

    private Player _target;
    private Health _health;

    public event Action<Enemy> Died;

    private void Awake()
    {
        _health = new Health(_minHealth, _maxHealth);
    }

    private void OnEnable()
    {
        _health.Died += Die;
    }

    private void OnDisable()
    {
        _health.Died -= Die;
    }

    [ContextMenu("Атаковать героя")]
    private void Attack()
    {
        if (_target == null)
        {
            Debug.LogWarning("Враг ещё не видит героя");
            return;
        }

        _attacker.Attack(_target);
    }

    [ContextMenu("Убить врага")]
    private void Kill()
    {
        TryGetDamage(_maxHealth);
    }

    public bool TryGetDamage(int damage)
    {
        return _health.TryGetDamage(damage);
    }

    public bool TryHeal(int healValue)
    {
        return _health.TryHeal(healValue);
    }

    public void SetTarget(Player player)
    {
        _target = player;
    }

    private void Die()
    {
        Died?.Invoke(this);
        Destroy(gameObject);
    }
}
