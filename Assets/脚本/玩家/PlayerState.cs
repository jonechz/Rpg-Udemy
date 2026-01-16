using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public abstract class PlayerState : EntityState 
{
    protected Player player;
    protected PlayerInput input;
    protected Player_SkillManager skillManager;

    public PlayerState(Player player, StateMachine stateMachine, string animBoolName) : base(stateMachine, animBoolName)
    {
        this.player = player;

        anima = player.anima;
        rb = player.rb;
        input = player.input;
        stats = player.stats;   
        skillManager = player.skillManager;
    }
    public override void Update()
    {
        base.Update();
        if (input.Player.Dash.WasPressedThisFrame() && CanDash())
        {
            skillManager.dash.SetSkillOnCooldown();
            stateMachine.ChangeState(player.dashState);
        }
        if(input.Player.UltimateSpell.WasPressedThisFrame() && skillManager.domainExpansion.CanUseSkill())
        {
            if (skillManager.domainExpansion.InstantDomain())
                skillManager.domainExpansion.CreateDomain();
            else
            {
                stateMachine.ChangeState(player.domainExpansionState);
            }
            skillManager.domainExpansion.SetSkillOnCooldown();
        }
    }
    public override void UpdateAnimationParameters()
    {
        base.UpdateAnimationParameters();
        anima.SetFloat("yVelocity", rb.velocity.y);
    }
    private bool CanDash()
    {
        if(skillManager.dash.CanUseSkill() == false)
            return false;
        if (player.wallDetected)
            return false;

        if(stateMachine.currenstate == player.dashState || stateMachine.currenstate == player.domainExpansionState)
            return false ;

        return true;
    }
}
