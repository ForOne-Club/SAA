public abstract class 增益Buff : ModBuff
{
    public override void SetStaticDefaults()
    {
        //Main.buffNoSave[Type] = false;
        //Main.debuff[Type] = false;
        BuffID.Sets.NurseCannotRemoveDebuff[Type] = true;
        //Main.lightPet[Type] = false;
        //Main.buffNoTimeDisplay[Type] = false;
        //Main.vanityPet[Type] = false;
    }
}
