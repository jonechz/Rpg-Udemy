using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Player_WallSlideState : PlayerState
{
    public Player_WallSlideState(Player player, StateMachine stateMachine, string animBoolName) : base(player, stateMachine, animBoolName)
    {
    }

    public override void Update()
    {
        base.Update();
        HnadleSlide();


        if (input.Player.jump.WasPerformedThisFrame())
            stateMachine.ChangeState(player.wallJumpState);
        if(player.wallDetected == false)
            stateMachine.ChangeState(player.fallState);
        if (player.groudDetected)
        {
            stateMachine.ChangeState(player.idleState);
            if(player.facingDir != player.moveInput.x)
                player.Flip();
        }
            

    }

    private void HnadleSlide()
    {
        if (player.moveInput.y < 0)
        {
            player.SetVelocity(player.moveInput.x, rb.velocity.y);
        }
        else 
        {
            player.SetVelocity(player.moveInput.x, rb.velocity.y * player.wallSlideSlowMultiplier);
        }
    }
}
