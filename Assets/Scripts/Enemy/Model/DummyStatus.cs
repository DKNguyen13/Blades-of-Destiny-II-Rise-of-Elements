using System.Collections;
using UnityEngine;
using UnityEngine.UI;

public class DummyStatus : MonoBehaviour
{
    private Animator _ani;
    [Header("Status")]
    [SerializeField] private int _maxHealth;
    [SerializeField] private int _currentHealth;
    private int _health;

    [Header("Time")]
    [SerializeField] private float _timeToDestroy = 1f;
    
    [Header("Hp bar")]
    [SerializeField] private GameObject _enemyHealth;
    [SerializeField] private GameObject _healthBar;

    [Header("Recive damage")]
    [SerializeField] private int _damageModifier;
    
    private void Awake()
    {
        _ani = GetComponent<Animator>(); 
    }

    private void Start()
    {
        CurrentHealth = _maxHealth;
        _health = _maxHealth;
    }
    
    void Update()
    {
        if(_currentHealth < _health && _currentHealth > 0)
        {
            _ani.SetTrigger("hurt");
            _health = _currentHealth;
        }
        else if(_currentHealth <= 0)
        {
            _ani.SetBool("die",true);
            _enemyHealth.SetActive(false);
            StartCoroutine(WaitToDestroy());
        }
        UpdateUI();
    }

    IEnumerator WaitToDestroy()
    {
        yield return new WaitForSeconds(_timeToDestroy);
        Destroy(gameObject);
    }

    public void TakeDamage()
    {
        _currentHealth -= _damageModifier;
    }

    //Update UI
    private void UpdateUI()
    {
        _healthBar.GetComponent<Image>().fillAmount = (float)_currentHealth / _maxHealth;
    }

    //Setter getter
    public int Health { get => _maxHealth; set => _maxHealth = value; }
    public int CurrentHealth { get => _currentHealth; set => _currentHealth = value; }
    public int DamageModifier { get => _damageModifier; set => _damageModifier = value; }
}
