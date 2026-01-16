using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Enemy_MoveState : Enemy_GroundState
{
    public Enemy_MoveState(Enemy enemy, StateMachine stateMachine, string animBoolName) : base(enemy, stateMachine, animBoolName)
    {
    }
    public override void Enter()
    {
        base.Enter();
        if (enemy.groudDetected == false || enemy.wallDetected)
            enemy.Flip();
    }
    public override void Update()
    {
        base.Update();

        enemy.SetVelocity(enemy.GetMoveSpeed() * enemy.facingDir, rb.velocity.y);

        if(enemy.groudDetected == false || enemy.wallDetected)
            stateMachine.ChangeState(enemy.idleState);
    }
}
