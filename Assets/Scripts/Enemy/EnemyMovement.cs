using System;
using System.Collections.Generic;
using DG.Tweening;
using MessagePipe;
using UnityEngine;
using VContainer;

public class EnemyMovement : MonoBehaviour
{
    [Inject] private readonly EnemyPresenter _enemyPresenter;
    [Inject] private readonly ISubscriber<EnemyHitMessage> _enemyHitSubcriber;
    private IDisposable _enemyHitSubscription;

    private EnemyState _enemyState;
    private Animator _anim;

    [Header("Movement")]
    private Transform _playerTransform;
    [SerializeField] private float _moveSpeed = 3f;
    [SerializeField] private float _stopDistance = 5f;

    [Header("State")]
    [SerializeField] private State _enemyCurrentState = State.Idle;
    [SerializeField] private bool _isAngry = false;
    [SerializeField] private bool _isStop = false;

    [Header("Timing")]
    [SerializeField] private float _attackCooldown = 2f;
    [SerializeField] private float _attackChance = 0.6f;
    private float _lastAttackTime = -999f;
    
    [Header("Animation")]
    [SerializeField] private static readonly int EnemyIdleAnim = Animator.StringToHash("idle");
    [SerializeField] private static readonly int EnemyRunAnim = Animator.StringToHash("run");
    [SerializeField] private static readonly int EnemyTakeHitAnim = Animator.StringToHash("take_hit");
    [SerializeField] private static readonly int EnemyBaseAtkAnim = Animator.StringToHash("base_atk");
    private Dictionary<State, EnemyState> _enemyCache;

    [Header("Attack point")]
    [SerializeField] private Transform _attackPoint;
    [SerializeField] private float _attackRadius = 2.5f;
    [SerializeField] private LayerMask _playerMask;

    void Awake()
    {
        _anim = GetComponent<Animator>();
        _enemyCache = new Dictionary<State, EnemyState>()
        {
            {State.Idle, new EnemyIdleState(this)}, {State.Run, new EnemyRunState(this)}, {State.TakeHit, new EnemyTakeHitState(this)},
            {State.Base_Atk, new EnemyAttackState(this)}
        };
    }

    void Start()
    {
        _enemyHitSubscription = _enemyHitSubcriber.Subscribe(OnEnemyHit);
        ChangeState(State.Idle);

        GameObject _playerObj = GameObject.FindGameObjectWithTag("Player");
        if (_playerObj != null)
        {
            _playerTransform = _playerObj.transform;
        }
    }

    void Update()
    {
        if (_playerTransform == null) return;
        if (_isStop) return;
        FacePlayer();
        // if (_enemyCurrentState == State.TakeHit)
        // {
        //     ChangeState(State.TakeHit);
        //     return;
        // }
        if (!_isAngry)
        {
            if (_enemyCurrentState == State.Base_Atk)
            {
                _enemyState.Update();
                return;
            }
        }

        float distance = Vector2.Distance(transform.position, _playerTransform.position);
        if (distance > _stopDistance)
        {
            ChangeState(State.Run);
        }
        else
        {
            if (!_isAngry)
            {
                if (Time.time - _lastAttackTime > _attackCooldown)
                {
                    if (UnityEngine.Random.value < _attackChance)
                    {
                        ChangeState(State.Base_Atk);
                    }
                    else
                    {
                        ChangeState(State.Idle);
                    }
                    _lastAttackTime = Time.time;
                }
            }
            else
            {
                ChangeState(State.Base_Atk);
            }
        }
        _enemyState.Update();
    }

    #region Move
    public void FacePlayer()
    {
        if (_playerTransform == null) return;

        float dir = _playerTransform.position.x - transform.position.x;
        if (dir > 0.05f) 
            transform.localScale = new Vector3(-1, 1, 1);
        else if (dir < -0.05f)
            transform.localScale = Vector3.one;
    }

    public void EnemyMove()
    {
        transform?.DOKill();
        Vector2 direction = (_playerTransform.position - transform.position).normalized;

        Vector2 targetPos = new Vector2(_playerTransform.position.x - direction.x * _stopDistance, transform.position.y);

        float duration = Vector2.Distance(transform.position, targetPos) / _moveSpeed;

        transform.DOMove(targetPos, duration).SetEase(Ease.Linear);

        if (_playerTransform.position.x > transform.position.x)
            transform.localScale = new Vector3(-1, 1, 1);
        else
            transform.localScale = Vector3.one;
    }
    #endregion

    #region State
    public void ChangeState(State _newState)
    {
        _enemyState?.Exit();
        _enemyState = _enemyCache[_newState];
        _enemyCurrentState = _newState;
        _enemyState?.Enter();
    }
    #endregion

    #region Animation
    public void PlayStateAnimation()
    {
        int anim = _enemyCurrentState switch
        {
            State.Idle => EnemyIdleAnim,
            State.Run => EnemyRunAnim,
            State.TakeHit => EnemyTakeHitAnim,
            State.Base_Atk => EnemyBaseAtkAnim,
            _ => EnemyIdleAnim
        };
        _anim.Play(anim);
    }
    #endregion

    #region Take hit
    private void OnEnemyHit(EnemyHitMessage _)
    {
        _enemyPresenter.TakeDamage(_.Damage);
        if (_enemyPresenter.FinalMode())
        {
            _isAngry = true;
        }
        //_enemyCurrentState = State.TakeHit;
    }
    #endregion

    #region Attack
    public void DoAttack()
    {
        GlobalMessagePipe.GetPublisher<CameraShakeMessage>().Publish(new CameraShakeMessage(0.3f, 1.3f, 10, 90f));
        Collider2D[] hits = Physics2D.OverlapCircleAll(_attackPoint.position, _attackRadius, _playerMask);
        foreach (Collider2D player in hits)
        {
            Debug.Log("Attack player");
            var playerMovement = player.GetComponent<PlayerMovement>();
            if (playerMovement != null && !playerMovement.PlayerDeath())
            {
                int _enemyDamage = _enemyPresenter.EnemyDamage;
                if (_isAngry)
                {
                    _enemyDamage = _enemyPresenter.EnemyDamage * 2;
                }
                GlobalMessagePipe.GetPublisher<PlayerHitMessage>().Publish(new PlayerHitMessage(_enemyDamage));
                Vector2 knockbackDir = (player.transform.position - transform.position).normalized; // hướng từ enemy tới player
                float knockbackStrength = 5f; // chỉnh độ mạnh
                playerMovement.ApplyKnockback(knockbackDir * knockbackStrength);
            }
            else
            {
                _isStop = true;
            }

        }
    }
    #endregion

    #region Draw
    void OnDrawGizmos()
    {
        if (_attackPoint != null)
        {
            Gizmos.color = Color.red;
            Gizmos.DrawSphere(_attackPoint.position, _attackRadius);
        }
    }
    #endregion

    void OnDisable()
    {
        _enemyHitSubscription?.Dispose();
    }

    //Getter, setter
    public Animator EnemyAnimator { get => _anim; }
}