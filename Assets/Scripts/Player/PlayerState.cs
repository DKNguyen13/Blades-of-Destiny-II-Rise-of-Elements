
using System;
using UnityEngine;

public abstract class PlayerState
{
    protected PlayerMovement player;

    public PlayerState(PlayerMovement player)
    {
        this.player = player;
    }

    public abstract void Enter();
    public abstract void Update();
    public abstract void Exit();
}

#region Idle
public class PlayerIdleState : PlayerState
{
    public PlayerIdleState(PlayerMovement player) : base(player)
    {
    }

    public override void Enter()
    {
        player.SetHorizontalVelocity(0f);
        player.PlayAnimationState();
    }

    public override void Update()
    {
        if (Math.Abs(player.Horizontal) > 0.01f)
        {
            player.ChangeState(State.Run);
        }
        else if (Input.GetKeyDown(KeyCode.UpArrow))
        {
            player.ChangeState(State.Jump);
        }
        else if (Input.GetKeyDown(KeyCode.A) && player.GroundCheck())
        {
            player.ChangeState(State.Base_Atk);
        }
        else if (Input.GetKeyDown(KeyCode.S))
        {
            player.ChangeState(State.Defend);
        }
        else if (Input.GetKeyDown(KeyCode.D))
        {
            player.ChangeState(State.Roll);
        }
    }

    public override void Exit()
    {

    }
}
#endregion

#region Move
public class PlayerRunState : PlayerState
{
    public PlayerRunState(PlayerMovement player) : base(player)
    {
    }

    public override void Enter()
    {

    }

    public override void Update()
    {
        if (player.GroundCheck())
        {
            if (Mathf.Abs(player.Horizontal) <= 0.01f)
            {
                player.ChangeState(State.Idle);
            }
            else if (Input.GetKeyDown(KeyCode.UpArrow))
            {
                player.ChangeState(State.Jump);
            }
            else if (Input.GetKeyDown(KeyCode.A))
            {
                player.SetHorizontalVelocity(0f);
                player.ChangeState(State.Base_Atk);
            }
            else if (Input.GetKeyDown(KeyCode.S))
            {
                player.SetHorizontalVelocity(0f);
                player.ChangeState(State.Defend);
            }
            else if (Input.GetKeyDown(KeyCode.D))
            {
                player.ChangeState(State.Roll);
            }
            else
            {
                player.PlayAnimationState();
                player.PlayerMove();
            }
        }
    }

    public override void Exit()
    {
        player.SetHorizontalVelocity(0f);
    }
}

public class PlayerRollState : PlayerState
{

    public PlayerRollState(PlayerMovement player) : base(player)
    {
    }

    public override void Enter()
    {
        player.PlayAnimationState();
        player.Roll();
    }

    public override void Update()
    {

    }

    public override void Exit()
    {
        player.ActiveCollider2D();
    }
}

public class PlayerJumpState : PlayerState
{
    public PlayerJumpState(PlayerMovement player) : base(player)
    {
    }

    public override void Enter()
    {
        player.PlayAnimationState();
        player.Jump();
    }

    public override void Update()
    {
        if (player.GroundCheck())
        {
            if (Input.GetKey(KeyCode.UpArrow))
            {
                player.ChangeState(State.Jump);
                return;
            }

            if (Mathf.Abs(player.Horizontal) > 0.01f)
            {
                player.ChangeState(State.Run);
            }
            else
            {
                player.ChangeState(State.Idle);
            }
        }
        else
        {
            if (Input.GetKeyDown(KeyCode.A))
            {
                player.ChangeState(State.Air_Atk);
            }
            else if (Math.Abs(player.Horizontal) >= 0.01f)
            {
                player.PlayerMove();
            }
        }
    }
    public override void Exit()
    {

    }
}
#endregion

#region Defense
public class PlayerDefenseState : PlayerState
{
    public PlayerDefenseState(PlayerMovement player) : base(player)
    {
    }

    public override void Enter()
    {
        player.PlayAnimationState();
    }
    public override void Update()
    {
        if (Input.GetKeyDown(KeyCode.A))
        {
            player.ChangeState(State.Base_Atk);
        }
    }

    public override void Exit()
    {

    }
}
#endregion

#region Take hit
public class PlayerTakeHitState : PlayerState
{
    public PlayerTakeHitState(PlayerMovement player) : base(player)
    {
    }

    public override void Enter()
    {
        player.PlayAnimationState();
    }

    public override void Update()
    {
    }

    public override void Exit()
    {
    }
}

public class PlayerDeathState : PlayerState
{
    public PlayerDeathState(PlayerMovement player) : base(player)
    {
    }

    public override void Enter()
    {
        player.PlayAnimationState();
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
public class PlayerBaseAttackState : PlayerState
{
    public PlayerBaseAttackState(PlayerMovement player) : base(player)
    {
    }

    public override void Enter()
    {
        player.RegisterCombo();
        // player.PlayAnimationBaseComboAttack();
    }

    public override void Update()
    {
        AnimatorStateInfo infor = player.Animator.GetCurrentAnimatorStateInfo(0);
        if (infor.normalizedTime >= 1f)
        {
            if (Input.GetKeyDown(KeyCode.A))
            {
                player.RegisterCombo();
            }
            else
            {
                player.ChangeState(State.Idle);
            }
        }
        if (Input.GetKeyDown(KeyCode.S))
        {
            player.ChangeState(State.Defend);
        }

    }
    public override void Exit()
    {
    }
}

public class PlayerAirAttackState : PlayerState
{
    public PlayerAirAttackState(PlayerMovement player) : base(player)
    {
    }

    public override void Enter()
    {
        player.PlayAnimationState();
    }

    public override void Update()
    {
        if (player.GroundCheck())
        {
            player.ChangeState(State.Idle);
        }
    }
    public override void Exit()
    {
        
    }
}
#endregion
