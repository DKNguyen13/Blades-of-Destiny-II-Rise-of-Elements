public class EnemyPresenter
{
    private IEnemyModel _enemyModel;
    private IEnemyView _enemyView;

    public EnemyPresenter(IEnemyModel enemyModel, IEnemyView enemyView)
    {
        _enemyModel = enemyModel;
        _enemyView = enemyView;
    }

    public int EnemyDamage { get => _enemyModel.Damage; }
    public int EnemyCurrentHp { get => _enemyModel.CurrentHp; }

    public void TakeDamage(int amount)
    {
        _enemyModel.TakeDamage(amount);
        float _hpPercent = _enemyModel.GetHpPercent();
        _enemyView.UpdateBarUI(_hpPercent);
    }

    public bool FinalMode()
    {
        if (_enemyView.Type == EnemyType.DemonBoss)
        {
            if (_enemyModel.GetHpPercent() == 0.3f)
            {
                return true;
            }
        }
        return false;
    }
}