using SAA.Content.Planting.Seeds;

namespace SAA.Content.Planting.Tiles.Plants;

public class 黑醋栗 : 农作物_灌木
{
    protected override int HerbItemType => ItemID.BlackCurrant;
    protected override int SeedItemType => ModContent.ItemType<黑醋栗种子>();
}
