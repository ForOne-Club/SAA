using SAA.Content.Planting.Seeds;

namespace SAA.Content.Planting.Tiles.Plants;

public class 蓝莓 : 农作物_灌木
{
    protected override int HerbItemType => ModContent.ItemType<Foods.蓝莓>();
    protected override int SeedItemType => ModContent.ItemType<蓝莓种子>();
}
