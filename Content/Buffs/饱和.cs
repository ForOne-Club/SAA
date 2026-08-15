using SAA.Content.Sys;

namespace SAA.Content.Buffs
{
    public class 一级饱和 : 饱和Buff
    {
    }
    public class 二级饱和 : 饱和Buff
    {
        protected override int Level => 2;
    }
    public class 三级饱和 : 饱和Buff
    {
        protected override int Level => 3;
    }
    public class 强效饱和 : 饱和Buff
    {
        protected override int Level => 4;
        public override void Update(Player player, ref int buffIndex)
        {
            base.Update(player, ref buffIndex);
            player.lifeRegen += 1;
        }
    }
    public class 超级饱和 : 饱和Buff
    {
        protected override int Level => 5;
        public override void Update(Player player, ref int buffIndex)
        {
            base.Update(player, ref buffIndex);
            player.lifeRegen += 2;
        }
    }
    public class 吃撑 : 饱和Buff
    {
        public override void SetStaticDefaults()
        {
            base.SetStaticDefaults();
            Main.debuff[Type] = true;
        }
        public override void Update(Player player, ref int buffIndex)
        {
            var hp = player.GetModPlayer<HungerforPlayer>();
            float k = 1 - hp.Hunger / hp.HungerMax;
            if (k < -0.5f) k = -0.5f;//限制上限
            player.GetDamage(DamageClass.Generic) += k;
            player.GetAttackSpeed(DamageClass.Melee) += 0.5f * k;
            player.pickSpeed -= k;
            player.moveSpeed += k;
        }
    }
}