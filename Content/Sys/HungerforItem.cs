using MonoMod.Cil;
using SAA.Content.Buffs;
using SAA.Content.DamageClasses;
using SAA.Content.Foods;
using SAA.Content.Items;
using SAA.Content.Planting.Tiles.Plants;
using SAA.Content.Projectiles;
using System.IO;
using Terraria.ModLoader.IO;

namespace SAA.Content.Sys
{
    public class HungerforItem : GlobalItem
    {
        public int HealHunger = 0;//饱食度
        /// <summary>
        /// 保质期（-1表示不会腐败），16.66秒即1000帧保质期为1
        /// </summary>
        public int ShelfLife = -1;
        public int ShelfLifeMax = -1;//保质期上限
        public override void Load()
        {
            IL_Player.QuickBuff += IL_Player_QuickBuff;//变成了快速吃饱，悲
            On_Player.QuickBuff_ShouldBotherUsingThisBuff += On_Player_QuickBuff_ShouldBotherUsingThisBuff;
            base.Load();
        }

        private bool On_Player_QuickBuff_ShouldBotherUsingThisBuff(On_Player.orig_QuickBuff_ShouldBotherUsingThisBuff orig, Player self, int attemptedType)
        {
            bool result = true;
            for (int i = 0; i < Player.MaxBuffs; i++)
            {
                if (attemptedType == 27 && (self.buffType[i] == 27 || self.buffType[i] == 101 || self.buffType[i] == 102))
                {
                    result = false;
                    break;
                }
                if (BuffID.Sets.IsWellFed[attemptedType] && BuffID.Sets.IsWellFed[self.buffType[i]])
                {
                    result = false;
                    break;
                }
                if (self.buffType[i] == attemptedType)
                {
                    result = false;
                    break;
                }
                if (Main.meleeBuff[attemptedType] && Main.meleeBuff[self.buffType[i]])
                {
                    result = false;
                    break;
                }
            }
            if (Main.lightPet[attemptedType] || Main.vanityPet[attemptedType])
            {
                for (int j = 0; j < Player.MaxBuffs; j++)
                {
                    if (Main.lightPet[self.buffType[j]] && Main.lightPet[attemptedType])
                    {
                        result = false;
                    }
                    if (Main.vanityPet[self.buffType[j]] && Main.vanityPet[attemptedType])
                    {
                        result = false;
                    }
                }
            }
            return result;
        }

        private void IL_Player_QuickBuff(ILContext il)
        {
            var cursor = new ILCursor(il);
            if (cursor.TryGotoNext(MoveType.After,
                i => i.MatchLdarg0(),
                i => i.MatchCall(out _),
                i => i.MatchStloc1()))
            {
                cursor.Index--;
                cursor.EmitLdarg0();
                cursor.EmitDelegate<Func<Item, Player, Item>>((item, player) =>
                {
                    return QuickBuff_PickBestFoodItem(player);
                });
            }

            if (cursor.TryGotoNext(MoveType.AfterLabel,//相对Before更容易适配
                i => i.MatchLdarg0(),
                i => i.MatchLdloc1(),
                i => i.MatchLdfld(out _),
                i => i.MatchLdloc2(),
                i => i.MatchCall<Player>("AddBuff")))
            {
                int start = cursor.Index;
                if (cursor.TryGotoNext(MoveType.AfterLabel,
                    i => i.MatchLdloc1(),
                    i => i.MatchLdfld<Item>("consumable"),
                    i => i.MatchBrfalse(out _)))
                {
                    int end = cursor.Index;
                    cursor.Index = start;
                    cursor.RemoveRange(end - start);
                }
            }
            // 通过删除后面代码确定快速增益问题来自后面的代码
            //if (cursor.TryGotoNext(MoveType.AfterLabel,//相对Before更容易适配
            //    i => i.MatchLdarg0(),
            //    i => i.MatchCall(out _),
            //    i => i.MatchCall(out _),
            //    i => i.MatchBeq(out _),
            //    i => i.MatchLdcI4(out _),
            //    i => i.MatchStloc3()))
            //{
            //    int start = cursor.Index;
            //    if (cursor.TryGotoNext(MoveType.AfterLabel,
            //        i => i.MatchRet()))
            //    {
            //        int end = cursor.Index;
            //        cursor.Index = start;
            //        cursor.RemoveRange(end - start);
            //    }
            //}
        }

        public static int QuickBuff_FindFoodPriority(int buffType)
        {
            return buffType == 26 || buffType == ModContent.BuffType<腹泻>() ? 1 : buffType == 206 ? 2 : buffType == 207 ? 4 : 0;
        }
        public override void SetDefaults(Item entity)
        {
            //原版食物原材料部分能吃
            int[] fish = [2290, 2297, 2299];
            if (fish.Contains(entity.type))
            {
                Helper.SetFoodMaterials(entity, entity.width, entity.height, 0, 7, true);
            }
            int[] freshfish = [2300, 2298, 2301, 4401];
            if (freshfish.Contains(entity.type))
            {
                Helper.SetFoodMaterials(entity, entity.width, entity.height, 0, 16, true);
            }
            int[] shrimp = [ItemID.Shrimp, 4402];
            if (shrimp.Contains(entity.type))
            {
                Helper.SetFoodMaterials(entity, entity.width, entity.height, 0, 18, true);
            }

            if (Helper.IsFoods(entity, out int buff, out int time))
            {
                entity.GetGlobalItem<HungerforItem>().HealHunger = QuickBuff_FindFoodPriority(buff) * time / 3600;
                entity.GetGlobalItem<HungerforItem>().ShelfLife = 173;//游戏中两天（现实中48分钟）
                entity.GetGlobalItem<HungerforItem>().ShelfLifeMax = 173;
                if (entity.type <= ItemLoader.ItemCount)
                {
                    int level = buff switch
                    {
                        26 => 0,
                        206 => 1,
                        207 => 2,
                        _ => 0
                    };
                    int hunger = QuickBuff_FindFoodPriority(buff) * time / 3600;
                    entity.value = hunger * 300 * (level + 1);
                }
            }
            if (entity.type == ItemID.Seed)
            {
                entity.DamageType = ModContent.GetInstance<BotanistDamageClass>();
            }
            base.SetDefaults(entity);
        }
        private Item QuickBuff_PickBestFoodItem(Player player)//如果饱食度机制开了应该选最合适的食物
        {
            Item item = null;
            HungerforPlayer modplayer = player.GetModPlayer<HungerforPlayer>();
            float hunger = modplayer.HungerMax - modplayer.Hunger;
            int hungerheal0 = 0;
            for (int j = 0; j < 58; j++)
            {
                Item item2 = player.inventory[j];
                if (!item2.IsAir)
                {
                    int hungerheal = item2.GetGlobalItem<HungerforItem>().HealHunger;
                    if (hungerheal > 0 && hungerheal <= hunger && (item == null || hungerheal0 < hungerheal))
                    {
                        item = item2;
                        hungerheal0 = hungerheal;
                    }
                }
            }
            return item;
        }
        private bool QuickBuff_ShouldBotherUsingThisBuff(Player player, int attemptedType)
        {
            bool result = true;
            for (int i = 0; i < Player.MaxBuffs; i++)
            {
                if (attemptedType == 27 && (player.buffType[i] == 27 || player.buffType[i] == 101 || player.buffType[i] == 102))
                {
                    result = false;
                    break;
                }
                if (BuffID.Sets.IsWellFed[attemptedType] && BuffID.Sets.IsWellFed[player.buffType[i]])
                {
                    result = false;
                    break;
                }
                if (player.buffType[i] == attemptedType)
                {
                    result = false;
                    break;
                }
                if (Main.meleeBuff[attemptedType] && Main.meleeBuff[player.buffType[i]])
                {
                    result = false;
                    break;
                }
            }
            if (Main.lightPet[attemptedType] || Main.vanityPet[attemptedType])
            {
                for (int j = 0; j < Player.MaxBuffs; j++)
                {
                    if (Main.lightPet[player.buffType[j]] && Main.lightPet[attemptedType])
                    {
                        result = false;
                    }
                    if (Main.vanityPet[player.buffType[j]] && Main.vanityPet[attemptedType])
                    {
                        result = false;
                    }
                }
            }
            return result;
        }
        public override void OnConsumeItem(Item item, Player player)
        {
            if (Helper.IsFoods(item, out _, out _))
            {
                var a = item.GetGlobalItem<HungerforItem>();
                int hungerheal = a.HealHunger;
                if (HungerSetting.FoodSpoilt)
                {
                    int life = a.ShelfLife;
                    int lifemax = a.ShelfLifeMax;
                    if (life > 0)
                    {
                        if (life < lifemax / 8 || (life < lifemax / 2 && Main.rand.NextBool(life - lifemax / 8 + 1)))
                        {
                            player.AddBuff(ModContent.BuffType<腹泻>(), hungerheal * 3600);
                        }
                    }
                }
                HungerforPlayer hungerforPlayer = player.GetModPlayer<HungerforPlayer>();
                float hunger = hungerforPlayer.HungerMax - hungerforPlayer.Hunger;
                if (hunger > -(hungerforPlayer.HungerMax / 2))//1.5倍极限胃容量
                {
                    hungerforPlayer.Hunger += hungerheal; //> hunger ? hunger : hungerheal;
                    if (hungerheal >= 10 && hungerforPlayer.HungerReduce > 0)
                    {
                        hungerforPlayer.HungerReduce--;
                        hungerforPlayer.Hunger++;
                    }
                    HungerHeal(hungerheal, player);
                    Gluttony(player, hungerheal, 1);
                }
                else
                {
                    //吃东西掉血需要绕开护盾不能用Hurt
                    //player.Hurt(PlayerDeathReason.ByCustomReason(player.name + Language.GetTextValue("Mods.SAA.PlayerDeathReason")), HealHunger, 1, false, true, -1, false, 9999, 99, 0);
                    player.statLife -= HealHunger;
                    CombatText.NewText(new Rectangle((int)player.position.X, (int)player.position.Y, player.width, player.height), CombatText.LifeRegen, HealHunger, dramatic: false, dot: true);
                    if (player.statLife <= 0 && player.whoAmI == Main.myPlayer)
                    {
                        player.KillMe(PlayerDeathReason.ByCustomReason(player.name + Language.GetTextValue("Mods.SAA.PlayerDeathReason1")), 10.0, 0);
                    }
                }
                //hungerheal = hungerheal > hunger ? hunger - (int)hunger - 0.5f > 0 ? hunger + 1 : hunger : hungerheal;
            }
        }
        //暴食Buff吃东西回血
        private static void Gluttony(Player player, int hungerheal, float open)
        {
            //YZPlayer yzp = player.YZP();
            //float convert = 0.2f * yzp.Relicparam;
            //var (ex, type) = yzp.relic;
            //if (type != YZRelicSystem.RelicType.Gluttony) return;
            //if (ex)
            //{
            //    if (player.statLife == player.statLifeMax2)
            //    {
            //        int value = (int)(hungerheal * convert * open);
            //        yzp.gluttonyHeal += value;
            //        player.statLifeMax2 += value;
            //        player.Cure(value, CombatText.HealLife);
            //        return;
            //    }
            //    convert = 0.3f * yzp.Relicparam;
            //}
            //player.Cure((int)(hungerheal * convert * open), CombatText.HealLife);
        }
        public static void HungerHeal(int hungerheal, Player player)
        {
            CombatText.NewText(new Rectangle((int)player.position.X, (int)player.position.Y, player.width, player.height), new Color(240, 220, 30, 255), hungerheal, false, false);
        }
        public override void ModifyTooltips(Item item, List<TooltipLine> tooltips)
        {
            bool test = false;
            if (Main.LocalPlayer.name.Contains("testmod")) test = true;
            if (HungerSetting.FoodSpoilt)
            {
                int life = item.GetGlobalItem<HungerforItem>().ShelfLife;
                int lifemax = item.GetGlobalItem<HungerforItem>().ShelfLifeMax;
                if (life > 0)
                {
                    if (life < lifemax / 8)
                    {
                        TooltipLine text = new(Mod, "保质期", Language.GetTextValue("Mods.SAA.Tooltips.5"));
                        tooltips.Insert(2, text);//第几行插入，1在名称下面
                    }
                    else if (life < lifemax / 2)
                    {
                        TooltipLine text = new(Mod, "保质期", Language.GetTextValue("Mods.SAA.Tooltips.4"));
                        tooltips.Insert(2, text);//第几行插入，1在名称下面
                    }
                }
                if (test)
                {
                    tooltips.Add(new TooltipLine(Mod, "腐烂倒计时", "腐烂倒计时:" + life.ToString()));
                }
            }
            int heal = item.GetGlobalItem<HungerforItem>().HealHunger;
            if (heal > 0)
            {
                TooltipLine text = new(Mod, "饱食度", Language.GetTextValue("Mods.SAA.Tooltips.1") + $":{heal}");
                tooltips.Insert(2, text);//第几行插入，1在名称下面
            }
            if (test)
            {
                //参考物品价值和ID，测试使用
                tooltips.Add(new TooltipLine(Mod, "价值", Language.GetTextValue("价值") + $":{item.value}"));
                tooltips.Add(new TooltipLine(Mod, "ID", Language.GetTextValue("ID") + $":{item.type}"));
            }
            base.ModifyTooltips(item, tooltips);
        }
        public override void OnStack(Item destination, Item source, int numToTransfer)
        {
            int k = destination.GetGlobalItem<HungerforItem>().ShelfLife * destination.stack + source.GetGlobalItem<HungerforItem>().ShelfLife * source.stack;
            destination.GetGlobalItem<HungerforItem>().ShelfLife = k / (destination.stack + source.stack);
            base.OnStack(destination, source, numToTransfer);
        }
        public override void UpdateInventory(Item item, Player player)
        {
            if (HungerSetting.FoodSpoilt)
            {
                var a = item.GetGlobalItem<HungerforItem>();
                if (a.ShelfLife > 0 && Main.rand.NextBool(1000))
                {
                    a.ShelfLife--;
                }
                if (a.ShelfLife == 0)
                {
                    int stack = item.stack;
                    item.SetDefaults(ModContent.ItemType<腐烂物>());
                    item.stack = stack;
                }
            }
            base.UpdateInventory(item, player);
        }
        public override void NetSend(Item item, BinaryWriter writer)
        {
            writer.Write(item.GetGlobalItem<HungerforItem>().ShelfLife);
            base.NetSend(item, writer);
        }
        public override void NetReceive(Item item, BinaryReader reader)
        {
            item.GetGlobalItem<HungerforItem>().ShelfLife = reader.ReadInt32();
            base.NetReceive(item, reader);
        }
        public override void SaveData(Item item, TagCompound tag)
        {
            tag.Add("ShelfLife", item.GetGlobalItem<HungerforItem>().ShelfLife);
            base.SaveData(item, tag);
        }
        public override void LoadData(Item item, TagCompound tag)
        {
            var a = item.GetGlobalItem<HungerforItem>();
            a.ShelfLife = tag.GetAsInt("ShelfLife");
            if (a.ShelfLife < 0 && a.ShelfLifeMax > 0)
            {
                a.ShelfLife = a.ShelfLifeMax;
            }
            base.LoadData(item, tag);
        }
        //镰刀收割
        public override void MeleeEffects(Item item, Player player, Rectangle hitbox)
        {
            if (item.type == ItemID.Sickle || item.type == ModContent.ItemType<丰收镰刀>())
            {
                int minX = hitbox.X / 16;
                int maxX = (hitbox.X + hitbox.Width) / 16 + 1;
                int minY = hitbox.Y / 16;
                int maxY = (hitbox.Y + hitbox.Height) / 16 + 1;
                Utils.ClampWithinWorld(ref minX, ref minY, ref maxX, ref maxY);
                for (int i = minX; i < maxX; i++)
                {
                    for (int j = minY; j < maxY; j++)
                    {
                        Tile tile = Framing.GetTileSafely(i, j);
                        if (tile.HasTile && TileLoader.GetTile(tile.TileType) is Plant plant)
                        {
                            if (plant.CanBeReapedBySickle)
                            {
                                if (HungerSetting.GrownCut)
                                {
                                    if (plant.GetStage(i, j) == PlantStage.Grown)
                                    {
                                        player.PickTile(i, j, 10000);
                                    }
                                }
                                else
                                {
                                    player.PickTile(i, j, 10000);
                                }
                            }
                        }
                    }
                }
            }
            if (item.type == ModContent.ItemType<长棍>())
            {
                int minX = hitbox.X / 16;
                int maxX = (hitbox.X + hitbox.Width) / 16 + 1;
                int minY = hitbox.Y / 16;
                int maxY = (hitbox.Y + hitbox.Height) / 16 + 1;
                Utils.ClampWithinWorld(ref minX, ref minY, ref maxX, ref maxY);
                for (int i = minX; i < maxX; i++)
                {
                    for (int j = minY; j < maxY; j++)
                    {
                        Tile tile = Framing.GetTileSafely(i, j);
                        if (tile.HasTile && TileLoader.GetTile(tile.TileType) is Plant plant)
                        {
                            if (plant.CanPick && !plant.PickJustOneTime)
                            {
                                if (HungerSetting.GrownCut)
                                {
                                    if (plant.GetStage(i, j) == PlantStage.Grown)
                                    {
                                        plant.TryPick(i, j);
                                    }
                                }
                                else
                                {
                                    plant.TryPick(i, j);
                                }
                            }
                        }
                    }
                }
            }
        }
        public override void GrabRange(WorldItem item, Player player, ref int grabRange)
        {
            foreach (Projectile p in Main.projectile)
            {
                if (p != null && p.type == ModContent.ProjectileType<采集>() && p.active)
                {
                    if (Vector2.Distance(p.Center, item.Center) < 18 && player.whoAmI == p.owner)
                    {
                        if (player.active && !player.dead)
                        {
                            grabRange = 10000;
                            //item.velocity += (player.Center - item.Center).SafeNormalize(Vector2.Zero);
                        }
                    }
                }
            }
        }
        internal static void LoadFoodID()
        {
            //Item item = new();
            SAA.FoodID = new();
            for (int i = 0; i < ItemLoader.ItemCount; i++)
            {
                //item.SetDefaults(i);
                if (Helper.IsFoods(ContentSamples.ItemsByType[i], out _, out _))
                {
                    SAA.FoodID.Add(ContentSamples.ItemsByType[i].type);
                }
            }
        }
        public override bool InstancePerEntity => true;
    }
}