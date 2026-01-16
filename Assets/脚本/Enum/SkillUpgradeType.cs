public enum SkillUpgradeType
{
    None,

    Dash, //冲刺以避免受伤
    Dash_CloneOnStart,//当冲刺开始时创建一个克隆体
    Dssh_CloneOnStartAndArrival,//当冲刺开始和结束时创建一个克隆体
    Dash_ShardOnShart,//当冲刺开始时创建一个碎片
    Dash_ShardOnStartAndArrival,//当冲刺开始和结束时创建一个碎片


    Shard,//当碎片被敌人触碰或时间耗尽时，它会爆炸
    Shard_MoveToEnemy,//碎片会向最近的敌人移动
    Shard_Multicast,//分片能力最多可以有N个电荷。你可以把它们全部铸成未经处理的样子
    Shard_Teleport,//你可以用你创建的最后一个分片交换位置
    Shard_TeleportHpRewind,//当你与shard交换位置时，你的hp%与创建shard时相同


    SwordThrow,//你可以投掷到一定范围内伤害敌人
    SwordThrow_Spin,//你的剑会在一个点上旋转，像链锯一样伤害敌人
    SwordThrow_Pierce,//刺剑将刺穿N个目标
    SwordThrow_Bounce,//反弹剑会在敌人之间反弹

    TimeEcho,// 创建一个玩家的克隆，它可以受到敌人的伤害
    TimeEcho_SingleAttack,//时间回声可以执行一次攻击
    TimeEcho_MultiAttack,//时间回声可以执行多次攻击
    TimeEcho_ChanceToDuplicate,//时间回声有机会在攻击时产生另一个时间回声

    TimeEcho_HealWisp,//当时间回声消失时，它会产生一个向玩家飞来的雨刷来治愈它

    TimeEcho_CleanseWisp,//wips现在将消除玩家的负面影响
    TimeEcho_CooldownWisp,//小精灵将使所有技能的冷却时间减少N秒

    Domain_SlowingDown,//创建一片黑色区域，区域内的敌人会减速
    Domain_EchoSpam,//区域内的敌人会被回声攻击
    Domain_ShardSpam//区域内的敌人会被水晶攻击


}
