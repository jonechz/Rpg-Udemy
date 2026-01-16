using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Player_CounterAttackState : PlayerState
{
    private Player_Combat combat;
    private bool counteredSombody;
    public Player_CounterAttackState(Player player, StateMachine stateMachine, string animBoolName) : base(player, stateMachine, animBoolName)
    {
        combat = player.GetComponent<Player_Combat>();
    }

    public override void Enter()
    {
        base.Enter();
        stateTimer = combat.GetCounterRecoveryDuration(); 
        counteredSombody = combat.CounterAttackPerformed();

        anima.SetBool("counterAttackPerform", counteredSombody);
    }

    public override void Update()
    {
        base.Update();
        player.SetVelocity(0, rb.velocity.y);
        if(triggerCalled)
            stateMachine.ChangeState(player.idleState);
        if (stateTimer < 0 && counteredSombody == false )
        {
            stateMachine.ChangeState(player.idleState);
        }


    }
}
