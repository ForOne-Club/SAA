using SAA.Content.Planting.Tiles;
using SAA.Content.Planting.Tiles.Plants;

namespace SAA.Content.Sys;

public class GlobalSeed : GlobalItem
{
    public override void SetDefaults(Item entity)
    {
        if (entity.type == ItemID.JungleSpores)
        {
            entity.useTurn = true;
            entity.useStyle = 1;
            entity.useAnimation = 15;
            entity.useTime = 10;
            entity.consumable = true;
            entity.createTile = ModContent.TileType<丛林孢子>();
            entity.placeStyle = 0;
            entity.autoReuse = true;
        }
    }
    public override void ModifyTooltips(Item item, List<TooltipLine> tooltips)
    {
        if (item.type == ItemID.JungleSpores)
        {
            TooltipLine text = new(Mod, "描述", Language.GetTextValue("Mods.SAA.Tooltips.2") + $"{TileLoader.GetTile(ModContent.TileType<丛林孢子>()).Name}");
            tooltips.Insert(tooltips.Count - 1, text);
        }
    }
    public override bool CanUseItem(Item item, Player player)
    {
        if (item.type == ItemID.JungleSpores)
        {
            int i = Player.tileTargetX, j = Player.tileTargetY;
            Tile tile = Main.tile[i, j + 1];
            if (tile.HasTile && tile.TileType == ModContent.TileType<Arable>() && !Main.tile[i, j].HasTile)
            {
                return true;
            }
            return false;
        }
        return base.CanUseItem(item, player);
    }
}
