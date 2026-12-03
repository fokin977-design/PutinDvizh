using Terraria;
using Terraria.ID;
using Terraria.ModLoader;

namespace PutinDvizh.Items.Boss
{
    // The Special Folder — drops from the Strategist. A little of everything.
    public class SpecialFolder : ModItem
    {
        public override void SetStaticDefaults()
        {
            Item.ResearchUnlockCount = 1;
        }

        public override void SetDefaults()
        {
            Item.width = 30;
            Item.height = 28;
            Item.accessory = true;
            Item.rare = ItemRarityID.LightPurple;
            Item.value = Item.sellPrice(gold: 4);
        }

        public override void UpdateAccessory(Player player, bool hideVisual)
        {
            player.statDefense += 6;
            player.GetDamage(DamageClass.Generic) += 0.08f;
        }
    }
}
