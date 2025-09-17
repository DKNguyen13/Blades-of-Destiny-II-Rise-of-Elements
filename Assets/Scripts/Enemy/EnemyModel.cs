using MessagePipe;
using UnityEngine;

public class EnemyModel : IEnemyModel
{
    public int MaxHp { get; private set; } = 10000;
    public int CurrentHp { get; private set; } = 10000;
    public int Damage { get; private set; } = 10;

    public float GetHpPercent()
    {
        if (MaxHp == 0) return 0f;
        return (float)CurrentHp / MaxHp;
    }

    public void Healing(int amount)
    {
        CurrentHp = Mathf.Min(CurrentHp + amount, MaxHp);
    }

    public void TakeDamage(int amount)
    {
        CurrentHp = Mathf.Max(CurrentHp - amount, 0);
        if (CurrentHp == 0)
        {
            Debug.Log("Enemy die");
            GlobalMessagePipe.GetPublisher<EnemyDeathMessage>().Publish(new EnemyDeathMessage());
        }
    }
}