using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Player_JumpAttackState : PlayerState
{

    private bool touchedGroud;
    public Player_JumpAttackState(Player player, StateMachine stateMachine, string animBoolName) : base(player, stateMachine, animBoolName)
    {
    }

    public override void Enter()
    {
        base.Enter();
        touchedGroud = false;
        player.SetVelocity(player.jumpAttackVelocity.x * player.facingDir, player.jumpAttackVelocity.y);
    }
    public override void Update()
    {
        base.Update();

        if (player.groudDetected && touchedGroud == false)
        {
            touchedGroud = true;
            anima.SetTrigger("jumpAttackTrigger");
            player.SetVelocity(0, rb.velocity.y);
        }

        if (triggerCalled && player.groudDetected)
            stateMachine.ChangeState(player.idleState);
    }
}
