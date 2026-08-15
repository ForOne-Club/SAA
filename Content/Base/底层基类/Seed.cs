using SAA.Content.Planting.Tiles;
using SAA.Content.Planting.Tiles.Plants;

public abstract class Seed : ModItem
{
    protected virtual int Width => 20;
    protected virtual int Height => 18;
    protected virtual int TileType => ModContent.TileType<海麦作物>();
    protected virtual int CreateTileType => ModContent.TileType<Arable>();
    public override void SetDefaults()
    {
        Item.width = Width;
        Item.height = Height;
        Item.useTurn = true;
        Item.useStyle = 1;
        Item.useAnimation = 15;
        Item.useTime = 10;
        Item.maxStack = 9999;
        Item.consumable = true;
        Item.createTile = TileType;
        Item.placeStyle = 0;
        Item.value = 20;
        Item.autoReuse = true;
    }
    public override void ModifyTooltips(List<TooltipLine> tooltips)
    {
        TooltipLine text = new(Mod, "描述", Language.GetTextValue("Mods.SAA.Tooltips.2"));// + $"{TileLoader.GetTile(TileType).Name}");
        tooltips.Insert(tooltips.Count - 1, text);
    }
    public override bool CanUseItem(Player player)
    {
        int i = Player.tileTargetX, j = Player.tileTargetY;
        return  PlayerCreateCondition(player, i, j);
    }
    protected virtual bool PlayerCreateCondition(Player player, int i, int j)
    {
        Tile below = Main.tile[i, j + 1];
        return below.HasTile && below.TileType == CreateTileType;
    }
}
