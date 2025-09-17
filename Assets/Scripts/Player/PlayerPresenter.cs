public class PlayerPresenter
{
    private IPlayerModel _playerModel;
    private IPlayerView _playerView;

    public PlayerPresenter(IPlayerModel playerModel, IPlayerView playerView)
    {
        _playerModel = playerModel;
        _playerView = playerView;
    }

    public int PlayerDamage => _playerModel.Damage;

    public void TakeDamage(int amount)
    {
        _playerModel.TakeDamage(amount);
        float hpPercent = _playerModel.GetHpPercent();
        float staminaPercent = _playerModel.GetStaminaPercent();
        _playerView.UpdateUI(hpPercent, staminaPercent);
    }

    
}
