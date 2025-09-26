using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class EnemyView : MonoBehaviour, IEnemyView
{
    [Header("Hp bar")]
    [SerializeField] private Image _hpBar;

    [Header("PingPong Color Effect")]
    [SerializeField] private Color _lowHpColor = Color.grey;
    [SerializeField] private float _pingPongSpeed = 3f;

    public EnemyType Type { get; set; } = EnemyType.Base;

    private Color _originalHpColor;

    
    void Awake()
    {
        _originalHpColor = _hpBar.color;
    }

    void Update()
    {
        if (transform.localScale.x == 1)
        {
            _hpBar.fillOrigin = (int)Image.OriginHorizontal.Right;
        }
        else {
            _hpBar.fillOrigin = (int)Image.OriginHorizontal.Left;
        }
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

    public void UpdateBarUI(float hpPercent)
    {
        // Smooth fill
        _hpBar.fillAmount = hpPercent;
    }
}
