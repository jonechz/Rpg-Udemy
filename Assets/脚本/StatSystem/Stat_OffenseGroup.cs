using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
[Serializable]
public class Stat_OffenseGroup 
{
    [Header("攻击速度")]
    public Stat attackSpeed;

    // Physical damage
    [Header("伤害")]
    public Stat damage;
    [Header("暴击伤害")]
    public Stat critPower;
    [Header("暴击率")]
    public Stat critChance;
    [Header("穿甲")]
    public Stat armorReduction;

    // Elemental damage
    [Header("火焰伤害")]
    public Stat FireDamage;
    [Header("冰伤害")]
    public Stat iceDamage;
    [Header("闪电伤害")]
    public Stat lightningDamage;
}
