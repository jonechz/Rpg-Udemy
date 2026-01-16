using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Player_GroundState : PlayerState
{
    public Player_GroundState(Player player, StateMachine stateMachine, string animBoolName) : base(player, stateMachine, animBoolName)
    {
    }

    public override void Update()
    {
        base.Update();

        if (rb.velocity.y < 0 && player.groudDetected == false)
            stateMachine.ChangeState(player.fallState);
        if (input.Player.jump.WasPressedThisFrame())
            stateMachine.ChangeState(player.jumpState);
        if (input.Player.Attack.WasPressedThisFrame())
            stateMachine.ChangeState(player.basicAttackState);
        if (input.Player.CounterAttack.WasPressedThisFrame())
            stateMachine.ChangeState(player.counterAttackState);
        if (input.Player.RangeAttack.WasPerformedThisFrame() && skillManager.swordThrow.CanUseSkill())
            stateMachine.ChangeState(player.swordThrowState);
    }
}
