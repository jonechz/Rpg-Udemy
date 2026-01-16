using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Enemy_MageSpellCastState : EnemyState
{
    public Enemy_Mage enemyMage;

    public Enemy_MageSpellCastState(Enemy enemy, StateMachine stateMachine, string animBoolName) : base(enemy, stateMachine, animBoolName)
    {
        enemyMage = enemy as Enemy_Mage;
    }

    public override void Enter()
    {
        base.Enter();

        enemy.SetVelocity(0, 0);
        enemyMage.SetSpellCastPerformed(false);
    }

    public override void Update()
    {
        base.Update();

        if(enemyMage.spellCastPerformed)
            anima.SetBool("spellcastperform", true);

        if (triggerCalled)
            stateMachine.ChangeState(enemy.battleState);
    }
    public override void Exit()
    {
        base.Exit();
        anima.SetBool("spellcastperform", false);
    }
}
