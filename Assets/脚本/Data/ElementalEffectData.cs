using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
[Serializable]
public class ElementalEffectData 
{
    public float chillDuration;
    public float chillSlowMultiplier;

    public float burnDuration;
    public float totalBurnDamage;

    public float shockdDuration;
    public float shockDamage;
    public float shockCharge;

    public ElementalEffectData(Entity_Stats entityStats,DamageScaleData damageScale)
    {
        chillDuration = damageScale.chillDuration;
        chillSlowMultiplier = damageScale.chillSlowMulitplier;

        totalBurnDamage = damageScale.burnDuratin;
        totalBurnDamage = entityStats.offense.FireDamage.GetValue() * damageScale.burnDamageScale;

        shockdDuration = damageScale.chillDuration;
        shockDamage = entityStats.offense.lightningDamage.GetValue() * damageScale.shockDamageScale;
        shockCharge = damageScale.shockCharge;
    }
}
