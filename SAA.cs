global using Microsoft.Xna.Framework;
global using Microsoft.Xna.Framework.Graphics;
global using System;
global using System.Collections.Generic;
global using System.Linq;
global using Terraria;
global using Terraria.Audio;
global using Terraria.DataStructures;
global using Terraria.ID;
global using Terraria.Localization;
global using Terraria.ModLoader;
global using Terraria.ObjectData;
using NetSimplified;
using SAA.Content.Buffs;
using SAA.Content.Sys;
using System.IO;
using System.Reflection;

namespace SAA
{
    public class SAA : Mod
    {
        public static List<int> FoodID = new List<int>();
        public override void PostSetupContent()
        {
            HungerforItem.LoadFoodID();
            if (ModLoader.TryGetMod("ForOne", out Mod mod))
            {
                HungerSetting.ForOne = true;
            }
            if (ModLoader.TryGetMod("ImproveGame", out Mod qot))
            {
                qot.Call("IgnoreInfItem", FoodID);
            }
            HungerforPlayer.HungerBuff = [26, 206, 207, 332, 333, ModContent.BuffType<饿瘪了>(), ModContent.BuffType<一级饱和>(), ModContent.BuffType<二级饱和>(), ModContent.BuffType<三级饱和>(), ModContent.BuffType<强效饱和>(), ModContent.BuffType<超级饱和>(), ModContent.BuffType<吃撑>()];
            ;
        }
        public override void Load()
        {
            NetModuleLoader.LoadAutoSyncsFrom(Assembly.GetExecutingAssembly());
            NetModuleLoader.LoadNetModules();
            //消耗饱食度生成臭臭
            On_Player.TryToPoop += On_Player_TryToPoop;
        }
        public override void HandlePacket(BinaryReader reader, int whoAmI) => NetModule.ReceiveModule(reader, whoAmI);

        private void On_Player_TryToPoop(On_Player.orig_TryToPoop orig, Player self)
        {
            HungerforPlayer player = self.GetModPlayer<HungerforPlayer>();
            if (player.Hunger > 10 && player.PoopTime == 0)
            {
                player.Hunger--;
                player.PoopTime = 300;
                int num4 = Item.NewItem(null, self.MountedCenter, Vector2.Zero, 5395, 1, noBroadcast: false, 0, noGrabDelay: true);
                if (Main.netMode == NetmodeID.SinglePlayer)
                    Main.item[num4].noGrabDelay = 100;

                if (Main.netMode == NetmodeID.MultiplayerClient)
                    NetMessage.SendData(MessageID.SyncItem, -1, -1, null, num4);
            }
        }
    }
}