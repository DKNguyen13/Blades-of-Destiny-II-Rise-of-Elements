public interface IEnemyView
{
    EnemyType Type { get; }
    void UpdateBarUI(float hpPercent);
}