public interface IEnemyModel
{
    public int MaxHp { get; }
    public int CurrentHp { get; }
    public int Damage { get; }

    void TakeDamage(int amount);
    void Healing(int amount);
    float GetHpPercent();
}

public enum EnemyType
{
    Base, DemonBoss
}