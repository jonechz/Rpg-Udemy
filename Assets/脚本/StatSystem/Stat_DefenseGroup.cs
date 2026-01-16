using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
[Serializable]
public class Stat_DefenseGroup
{
    //Physical defense
    [Header("防御力")]
    public Stat armor;
    [Header("闪避率")]
    public Stat evasion;
    // Elemental resistance
    [Header("火免")]
    public Stat fireRes;
    [Header("冰免")]
    public Stat iceRes;
    [Header("闪电免")]
    public Stat lightningRes;
}
