using UnityEngine;

public abstract class EnemyState
{
    protected EnemyMovement _enemyMovement;
    public EnemyState(EnemyMovement _enemy)
    {
        this._enemyMovement = _enemy;
    }

    public abstract void Enter();
    public abstract void Update();
    public abstract void Exit();
}

#region Idle
public class EnemyIdleState : EnemyState
{
    public EnemyIdleState(EnemyMovement _enemy) : base(_enemy)
    {
    }

    public override void Enter()
    {
        _enemyMovement.PlayStateAnimation();
    }

    public override void Update()
    {

    }

    public override void Exit()
    {

    }
}
#endregion

#region Move

public class EnemyRunState : EnemyState
{
    public EnemyRunState(EnemyMovement _enemy) : base(_enemy)
    {
    }

    public override void Enter()
    {
        _enemyMovement.PlayStateAnimation();
    }
    public override void Update()
    {
        _enemyMovement.EnemyMove();
    }
    public override void Exit()
    {
    }
}

#endregion

#region Take hit
public class EnemyTakeHitState : EnemyState
{
    public EnemyTakeHitState(EnemyMovement _enemy) : base(_enemy)
    {
    }

    public override void Enter()
    {
        _enemyMovement.PlayStateAnimation();
    }

    public override void Update()
    {        
    }

    public override void Exit()
    {
    }
}
#endregion

#region Attack
public class EnemyAttackState : EnemyState
{
    public EnemyAttackState(EnemyMovement _enemy) : base(_enemy)
    {
    }

    public override void Enter()
    {
        _enemyMovement.PlayStateAnimation();
    }

    public override void Update()
    {
    }

    public override void Exit()
    {
    }
}
#endregion