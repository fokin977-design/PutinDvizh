using Terraria;
using Terraria.ModLoader;

namespace PutinDvizh.Buffs
{
    // Composure: steady nerves. Defense, melee crit and melee damage up.
    public class Composure : ModBuff
    {
        public override void SetStaticDefaults()
        {
            Main.buffNoTimeDisplay[Type] = false;
        }

        public override void Update(Player player, ref int buffIndex)
        {
            player.statDefense += 4;
            player.GetCritChance(DamageClass.Melee) += 6;
            player.GetDamage(DamageClass.Melee) += 0.05f;
        }
    }
}
