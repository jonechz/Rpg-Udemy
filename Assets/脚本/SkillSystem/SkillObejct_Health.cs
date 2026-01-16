using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class SkillObejct_Health : Entity_Health
{
    protected override void Die()
    {
        SkillObject_TimeEcho timeEcho = GetComponent <SkillObject_TimeEcho>();
        timeEcho.HandleDeath();
    }
}
