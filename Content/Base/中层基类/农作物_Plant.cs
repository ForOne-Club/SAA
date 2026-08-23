public abstract class 农作物_灌木 : Plant
{
    public override bool CanBeReapedBySickle => false;
    protected override short FrameWidth => 34;
    protected override int GrowthRate => 12;
    public override bool CanPick => true;
    protected override void ModifyTileObjectData()
    {
        TileObjectData.newTile.CoordinateHeights = [8, 28];//每格最多显示16
        TileObjectData.newTile.CoordinateWidth = 32;
        TileObjectData.newTile.DrawYOffset = -12;//所以要上升12
    }
}
