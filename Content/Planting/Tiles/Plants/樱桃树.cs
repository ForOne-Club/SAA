using SAA.Content.Planting.Seeds;

namespace SAA.Content.Planting.Tiles.Plants;

public class 樱桃树 : 农作物_灌木
{
    protected override int HerbItemType => 4286;
    protected override int SeedItemType => ModContent.ItemType<樱桃种子>();
}
