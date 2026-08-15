public abstract class 饱和Buff : 增益Buff
{
    protected virtual int Level => 1;
    public override void SetStaticDefaults()
    {
        base.SetStaticDefaults();
        Main.buffNoTimeDisplay[Type] = true;
        BuffID.Sets.IsWellFed[Type] = true;
        BuffID.Sets.TimeLeftDoesNotDecrease[Type] = true;
    }
    public override void Update(Player player, ref int buffIndex)
    {
        player.wellFed = true;
        player.statDefense += Level;
        player.GetCritChance(DamageClass.Generic) += Level;
        player.GetDamage(DamageClass.Generic) += 0.03f * Level;
        player.GetAttackSpeed(DamageClass.Melee) += 0.03f * Level;
        player.GetKnockback(DamageClass.Summon) += 0.3f * Level;
        player.moveSpeed += 0.1f * Level;
        player.pickSpeed -= 0.04f * Level;
    }
}
