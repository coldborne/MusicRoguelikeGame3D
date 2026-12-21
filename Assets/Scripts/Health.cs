using System;

public class Health : IDamagable
{
    private readonly int MinValue;
    private readonly int MaxValue;

    private int _value;

    public event Action Damaged;
    public event Action Healed;
    public event Action Died;

    public Health(int minValue, int maxValue)
    {
        if (minValue > maxValue)
        {
            throw new ArgumentException();
        }

        MinValue = minValue;
        MaxValue = maxValue;

        _value = MaxValue;
    }

    public bool TryGetDamage(int damage)
    {
        if (damage < 0)
        {
            return false;
        }

        _value = Math.Max(_value - damage, MinValue);
        Damaged?.Invoke();

        if (_value == MinValue)
        {
            Died?.Invoke();
        }

        return true;
    }

    public bool TryHeal(int healValue)
    {
        if (healValue < 0)
        {
            return false;
        }

        _value = Math.Min(_value + healValue, MaxValue);
        Healed?.Invoke();

        return true;
    }
}
