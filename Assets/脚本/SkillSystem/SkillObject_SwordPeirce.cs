using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class SkillObject_SwordPeirce : SkillObject_Sword
{
    private int amountToPoerce;

    public override void SetupSword(Skill_SwordThrow swordManager, Vector2 direction)
    {
        base.SetupSword(swordManager, direction);
        amountToPoerce = swordManager.amountToPierce;
    }


    protected override void OnTriggerEnter2D(Collider2D collision)
    {
        bool groundHit = collision.gameObject.layer == LayerMask.NameToLayer("Ground");

        if (amountToPoerce <= 0 || groundHit)
        {
            DamageEnemiesInRadius(transform, .3f);
            StopSword(collision);
            return;
        }

        amountToPoerce--;
        DamageEnemiesInRadius(transform, .3f);
    }
}
