using MessagePipe;
using UnityEngine;

public class PlayerModel : IPlayerModel
{
    public int CurrentHp { get; set; } = 100;

    public int MaxHp { get; set; } = 100;

    public int CurrentStamina { get; set; } = 100;

    public int MaxStamina { get; set; } = 100;

    public int Damage { get; set; } = 50;
        

    #region Restore HP and Stamina
    public void Heal(int amount)
    {
        CurrentHp = Mathf.Min(CurrentHp + amount, MaxHp);
    }

    public void RecoverStamina(int amount)
    {
        CurrentStamina = Mathf.Min(CurrentStamina + amount, MaxStamina);
    }
    #endregion

    #region State
    public void TakeDamage(int amount)
    {
        CurrentHp = Mathf.Max(CurrentHp - amount, 0);
        if (CurrentHp == 0)
        {
            Debug.Log("Player die");
            GlobalMessagePipe.GetPublisher<PlayerDeathMessage>().Publish(new PlayerDeathMessage());
        }
    }

    public bool UseStamina(int amount)
    {
        if (CurrentStamina >= amount)
        {
            CurrentStamina -= amount;
            return true;
        }
        return false;
    }
    #endregion

    #region Get Percent
    public float GetHpPercent()
    {
        if (MaxHp == 0) return 0f;
        return (float)CurrentHp / MaxHp;
    }

    public float GetStaminaPercent()
    {
        if (MaxStamina == 0) return 0f;
        return (float)CurrentStamina / MaxStamina;
    }
    #endregion
}
