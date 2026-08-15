namespace SAA.Content.Foods
{
    public class 海带苗 : 种子袋
    {
        protected override int TileType => TileID.Seaweed;
        protected override int ItemType => ModContent.ItemType<Foods.海带>();
        protected override bool PlayerCreateCondition(Player player, int i, int j)
        {
            Tile tile = Main.tile[i, j];
            Tile below = Main.tile[i, j + 1];
            return below.HasTile && TileID.Sets.Conversion.Sand[below.TileType] && tile.LiquidType == LiquidID.Water && tile.LiquidAmount >= 200;
        }
        public override void AddRecipes()
        {
            CreateRecipe()
            .AddIngredient<Foods.海带>()
            .Register();
        }
        public override void Load()
        {
            On_WorldGen.CanUnderwaterPlantGrowHere += On_WorldGen_CanUnderwaterPlantGrowHere;
            base.Load();
        }

        private bool On_WorldGen_CanUnderwaterPlantGrowHere(On_WorldGen.orig_CanUnderwaterPlantGrowHere orig, ushort type, int x, int y, bool ignoreSelf)
        {
            if (!WorldGen.InWorld(x, y, 50))
            {
                return false;
            }
            Tile tileSafely = Framing.GetTileSafely(x, y);
            if (!ignoreSelf && tileSafely.HasTile)
            {
                return false;
            }
            if (tileSafely.LiquidAmount < 200 || tileSafely.LiquidType != LiquidID.Water)//允许顶格生长
            {
                return false;
            }
            Tile tileSafely2 = Framing.GetTileSafely(x, y + 1);
            if (!tileSafely2.HasUnactuatedTile)
            {
                return false;
            }
            if ((!TileID.Sets.Conversion.Sand[(int)(tileSafely2.TileType)] || !WorldGen.TopEdgeCanBeAttachedTo(x, y + 1)) && type != tileSafely2.TileType)
            {
                return false;
            }
            // 移除墙壁限制
            return true;
        }

        public static void GrowSeaweed(int x, int y)
        {
            if (Main.netMode == NetmodeID.MultiplayerClient)
                return;

            Tile tile = Main.tile[x, y];

            // ★ 核心修改：本格必须是海草
            if (!tile.HasTile || tile.TileType != TileID.Seaweed)
                return;

            // 目标生长位置：正上方
            int targetX = x;
            int targetY = y - 1;

            // 检查目标位置是否在世界内（避免越界）
            if (!WorldGen.InWorld(targetX, targetY, 10))
                return;

            Tile targetTile = Main.tile[targetX, targetY];

            // 条件1：目标位置必须为空
            if (targetTile.HasTile)
                return;

            // 条件2：目标位置必须有水
            if (targetTile.LiquidAmount < 200 || targetTile.LiquidType != LiquidID.Water)
                return;

            // 海草密度限制（以目标位置为中心，检查周围海草数量,比原版限制小）
            int offset = 4;
            int maxCount = 60;
            int count = 0;
            for (int i = targetX - offset; i <= targetX + offset; i++)
            {
                for (int j = targetY; j <= targetY + offset * 2; j++) // 扫描范围适当调整，可沿用原版
                {
                    if (Main.tile[i, j].HasTile && Main.tile[i, j].TileType == TileID.Seaweed)
                    {
                        count++;
                        if (count > maxCount)
                            return;
                    }
                }
            }

            // 在目标位置种植海草
            WorldGen.PlaceTile(targetX, targetY, TileID.Seaweed, true, false, -1, 0);
            if (Main.netMode == NetmodeID.Server)
                NetMessage.SendTileSquare(-1, targetX, targetY, TileChangeType.None);
        }
    }
}