public interface IPlayerModel
{
    public int CurrentHp { get; }
    public int MaxHp { get; }
    public int CurrentStamina { get; }
    public int MaxStamina { get; }
    public int Damage { get; }

    void TakeDamage(int amount);
    void Heal(int amount);
    bool UseStamina(int amount);
    void RecoverStamina(int amount);
    float GetStaminaPercent();
    float GetHpPercent();
}

public enum PlayerType
{
    Base, Wind
}