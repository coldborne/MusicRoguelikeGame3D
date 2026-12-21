public interface IDamagable
{
    public bool TryGetDamage(int damage);
    public bool TryHeal(int healValue);
}
