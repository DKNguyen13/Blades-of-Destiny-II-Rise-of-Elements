using System;
using System.Collections.Generic;
using MessagePipe;
using UnityEngine;
using VContainer;

public class PlayerMovement : MonoBehaviour
{
    [Inject] private readonly ISubscriber<PlayerHitMessage> _playerHitSubscriber;
    [Inject] private readonly ISubscriber<PlayerDeathMessage> _playerDeathSubscriber;
    [Inject] private PlayerPresenter _playerPresenter;
    private IDisposable _hitSub, _deathSub;
    private Animator _anim;
    private Rigidbody2D _rb;
    private Collider2D _col;
    private PlayerState _playerState;
    private PlayerSound _playerSound;
    private Dictionary<State, PlayerState> _stateCache;

    [Header("Movement Config")]
    [SerializeField] private float _moveSpeed = 5f;
    [SerializeField] private float _moveStrength = 7f;
    [SerializeField] private float _horizontal = 0f;

    [Header("Ground check")]
    [SerializeField] private Transform _groundCheck;
    [SerializeField] private float _radius = 0.1f;
    [SerializeField] private LayerMask _groundLayer;

    [Header("PLayer state")]
    [SerializeField] private State _playerCurrentState = State.Idle;

    [Header("Combo")]
    [SerializeField] private int _maxCombo = 3;
    [SerializeField] private int _countCombo = 0;
    [SerializeField] private float _comboResetTime = 0.8f;
    private float _lastComboTime = 0f;

    [Header("Animation")]
    [SerializeField] private static readonly int IdleAnim = Animator.StringToHash("idle");
    [SerializeField] private static readonly int RunAnim = Animator.StringToHash("run");
    [SerializeField] private static readonly int JumpUp = Animator.StringToHash("jump_up");
    [SerializeField] private static readonly int DefendAnim = Animator.StringToHash("defense");
    [SerializeField] private static readonly int RollAnim = Animator.StringToHash("roll");
    [SerializeField] private static readonly int AirAtkAnim = Animator.StringToHash("air_atk");
    [SerializeField] private static readonly int TakeHitAnim = Animator.StringToHash("take_hit");
    [SerializeField] private static readonly int DeathAnim = Animator.StringToHash("death");

    [Header("Attack point")]
    [SerializeField] private Transform _attackPoint;
    [SerializeField] private float _radiusAttackPoint = 0.1f;
    [SerializeField] private LayerMask _enemyMask;

    void Awake()
    {
        _anim = GetComponent<Animator>();
        _rb = GetComponent<Rigidbody2D>();
        _col = GetComponent<Collider2D>();
        _playerSound = GetComponent<PlayerSound>();

        _stateCache = new Dictionary<State, PlayerState>
        {
            {State.Idle, new PlayerIdleState(this)}, {State.Run, new PlayerRunState(this)}, {State.TakeHit, new PlayerTakeHitState(this)},
            {State.Jump, new PlayerJumpState(this)}, {State.Base_Atk, new PlayerBaseAttackState(this)}, {State.Death, new PlayerDeathState(this)},
            {State.Defend, new PlayerDefenseState(this)}, {State.Roll, new PlayerRollState(this)}, {State.Air_Atk, new PlayerAirAttackState(this)}
        };
    }

    void Start()
    {
        _hitSub = _playerHitSubscriber.Subscribe(OnPlayerHit);
        _deathSub = _playerDeathSubscriber.Subscribe(OnPlayerDeath);
        ChangeState(State.Idle);
    }

    void Update()
    {
        _horizontal = Input.GetAxisRaw("Horizontal");
        _playerState.Update();
    }

    #region State
    public void ChangeState(State _newState)
    {
        _playerState?.Exit();
        _playerState = _stateCache[_newState];
        _playerCurrentState = _newState;
        _playerState?.Enter();
    }
    #endregion

    #region Animation
    public void PlayAnimationState()
    {
        int anim = _playerCurrentState switch
        {
            State.Idle => IdleAnim, State.Run => RunAnim, State.Defend => DefendAnim, State.Jump => JumpUp,
            State.Roll => RollAnim, State.Air_Atk => AirAtkAnim, State.TakeHit => TakeHitAnim,
            State.Death => DeathAnim,
            _ => IdleAnim
        };
        _anim.Play(anim);
    }

    public void PlayAnimationBaseComboAttack()
    {
        string baseAnim = "base_atk";
        if (_countCombo != 1)
        {
            baseAnim = "base_atk" + _countCombo;
        }
        _anim.Play(baseAnim);
    }
    #endregion

    #region Movement
    public void PlayerMove()
    {
        if (_horizontal > 0.01f)
        {
            transform.localScale = Vector3.one;
        }
        else if (_horizontal < -0.01f)
        {
            transform.localScale = new Vector3(-1, 1, 1);
        }
        _rb.velocity = new Vector2(_moveSpeed * _horizontal, _rb.velocity.y);
    }

    public void Roll()
    {
        Physics2D.IgnoreLayerCollision(LayerMask.NameToLayer("Player"), LayerMask.NameToLayer("Enemy"), true);

        // Thêm lực roll
        float dir = transform.localScale.x;
        _rb.velocity = new Vector2(_moveSpeed * 4 * dir, 0f);
    }

    public void ActiveCollider2D()
    {
        Physics2D.IgnoreLayerCollision(LayerMask.NameToLayer("Player"), LayerMask.NameToLayer("Enemy"), false);
    }

    public void Jump()
    {
        if (GroundCheck())
        {
            _rb.velocity = new Vector2(_rb.velocity.x, _moveStrength);
        }
    }

    public void SetHorizontalVelocity(float x)
    {
        _rb.velocity = new Vector2(x, _rb.velocity.y);
    }
    public void ApplyKnockback(Vector2 force)
    {
        _rb.velocity = Vector2.zero;
        _rb.AddForce(force, ForceMode2D.Impulse);
    }
    #endregion

    #region Attack
    public void RegisterCombo()
    {
        if (Time.time - _lastComboTime > _comboResetTime)
        {
            _countCombo = 0;
        }
        _countCombo++;
        if (_countCombo > _maxCombo)
            _countCombo = 1;
        PlayAnimationBaseComboAttack();
        _lastComboTime = Time.time;
    }

    public void DoAttack()
    {
        Collider2D[] hits = Physics2D.OverlapCircleAll(_attackPoint.position, _radiusAttackPoint, _enemyMask);
        foreach (Collider2D enemy in hits)
        {
            Debug.Log("Attack Enemy");

            if (enemy.CompareTag("Enemy"))
            {
                GlobalMessagePipe.GetPublisher<EnemyHitMessage>().Publish(new EnemyHitMessage(_playerPresenter.PlayerDamage));
            }
            else if (enemy.CompareTag("Dummy"))
            {
                DummyStatus status = enemy.GetComponent<DummyStatus>();
                status.TakeDamage();
            }
        }
    }

    public void OnPlayerHit(PlayerHitMessage _)
    {
        if (_playerCurrentState != State.Defend && _playerCurrentState != State.Death)
        {
            _playerPresenter.TakeDamage(_.Damage);
            if (_playerCurrentState != State.TakeHit && _playerCurrentState != State.Death)
            {
                ChangeState(State.TakeHit);
            }
        }
        else if (_playerCurrentState == State.Defend)
        {
            _playerSound.PlaySFX((int)PlayerSound.SoundKey.Defend);
        }
    }

    public void OnPlayerDeath(PlayerDeathMessage _)
    {
        ChangeState(State.Death);
    }

    public bool PlayerDeath()
    {
        if (_playerCurrentState == State.Death) return true;
        return false;
    }
    #endregion

    #region Check ground
    public bool GroundCheck()
    {
        return Physics2D.OverlapCircle(_groundCheck.position, _radius, _groundLayer);
    }
    #endregion

    #region Draw
    public void OnDrawGizmos()
    {
        if (_groundCheck != null)
        {
            Gizmos.color = Color.black;
            Gizmos.DrawWireSphere(_groundCheck.position, _radius);
        }
        if (_attackPoint != null)
        {
            Gizmos.color = Color.red;
            Gizmos.DrawSphere(_attackPoint.position, _radiusAttackPoint);
        }
    }
    #endregion

    void OnDisable()
    {
        _hitSub?.Dispose();
        _deathSub?.Dispose();
    }

    //Getter, setter
    public float Horizontal { get => _horizontal; }
    public int MaxCombo { get => _maxCombo; }
    public int CountCombo { get => _countCombo; }
    public Animator Animator { get => _anim; }
}
