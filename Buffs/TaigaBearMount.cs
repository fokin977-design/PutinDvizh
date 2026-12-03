using Terraria;
using Terraria.ModLoader;

namespace PutinDvizh.Buffs
{
    // Mount buff for the rideable bear.
    public class TaigaBearMount : ModBuff
    {
        public override void SetStaticDefaults()
        {
            Main.buffNoTimeDisplay[Type] = true;
            Main.buffNoSave[Type] = true;
        }

        public override void Update(Player player, ref int buffIndex)
        {
            player.mount.SetMount(ModContent.MountType<Mounts.TaigaBear>(), player);
            player.buffTime[buffIndex] = 10; // keep while mounted
        }
    }
}
