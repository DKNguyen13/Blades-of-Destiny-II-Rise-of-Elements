using UnityEngine;
using UnityEngine.UI;

public class PlayerView : MonoBehaviour, IPlayerView
{
    [Header("Player system bar")]
    [SerializeField] private Image _hpBar;
    [SerializeField] private Image _staminaBar;

    [Header("PingPong Color Effect")]
    [SerializeField] private Color _lowHpColor = Color.yellow;
    [SerializeField] private float _pingPongSpeed = 3f;

    [Header("Player type")]
    [SerializeField] private PlayerType _playerType = PlayerType.Base;

    private Color _originalHpColor;

    void Awake()
    {
        _originalHpColor = _hpBar.color;
    }
    void Update()
    {
        if (_hpBar.fillAmount < 0.3f)
        {
            float t = Mathf.PingPong(Time.time * _pingPongSpeed, 1f);
            _hpBar.color = Color.Lerp(_originalHpColor, _lowHpColor, t);
        }
        else
        {
            _hpBar.color = _originalHpColor;
        }
    }

    #region Update UI
    public void UpdateUI(float hpPercent, float staminaPercent)
    {
        // Smooth fill
        _hpBar.fillAmount = hpPercent;
        _staminaBar.fillAmount = staminaPercent;
    }
    #endregion
}
