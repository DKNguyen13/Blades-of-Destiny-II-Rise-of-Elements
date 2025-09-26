using MessagePipe;
using UnityEngine;

public class SlimeModel : IEnemyModel
{
    public int MaxHp { get; set; }

    public int CurrentHp { get; set; }

    public int Damage { get; set; }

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
            Debug.Log("Slime die");
            GlobalMessagePipe.GetPublisher<EnemyDeathMessage>().Publish(new EnemyDeathMessage());
        }
    }
}