using SAA.Content.Planting.Seeds;

namespace SAA.Content.Planting.Tiles.Plants;

public class 辣椒 : 农作物_灌木
{
    protected override int HerbItemType => 5277;
    protected override int SeedItemType => ModContent.ItemType<辣椒种子>();
}
