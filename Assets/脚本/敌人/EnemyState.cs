using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class EnemyState : EntityState
{
    protected Enemy enemy;
    public EnemyState(Enemy enemy,StateMachine stateMachine, string animBoolName) : base(stateMachine, animBoolName)
    {
        this.enemy = enemy;
        rb = enemy.rb;
        anima = enemy.anima;
        stats = enemy.stats;
    }
    public override void UpdateAnimationParameters()
    {
        base.UpdateAnimationParameters();
        float battleAnimaSpeedMultiplier = enemy.battleMoveSpeed / enemy.moveSpeed;
        anima.SetFloat("battleAnimSpeedMultiplier", battleAnimaSpeedMultiplier);
        anima.SetFloat("moveAnimSpeedMultiplier", enemy.moveAnimSpeedMultiplier);
        anima.SetFloat("xVelocity", rb.velocity.x);
    }
}

