using Terraria;
using Terraria.DataStructures;
using Terraria.ID;
using Terraria.ModLoader;

namespace PutinDvizh.Items.Accessories
{
    // Crane wings: flight time a bit above Angel/Demon wings with swift
    // horizontal speed — flying south in style.
    [AutoloadEquip(EquipType.Wings)]
    public class CraneWings : ModItem
    {
        public override void SetStaticDefaults()
        {
            // Fly time: 160 ticks, horizontal speed 9.5, acceleration x2.6
            ArmorIDs.Wing.Sets.Stats[Item.wingSlot] = new WingStats(160, 9.5f, 2.6f);
            Item.ResearchUnlockCount = 1;
        }

        public override void SetDefaults()
        {
            Item.width = 26;
            Item.height = 26;
            Item.accessory = true;
            Item.rare = ItemRarityID.LightRed;
            Item.value = Item.sellPrice(gold: 3);
        }

        public override void VerticalWingSpeeds(Player player, ref float ascentWhenFalling, ref float ascentWhenRising,
            ref float maxCanAscendMultiplier, ref float maxAscentMultiplier, ref float constantAscend)
        {
            ascentWhenFalling = 0.85f;
            ascentWhenRising = 0.15f;
            maxCanAscendMultiplier = 1f;
            maxAscentMultiplier = 3f;
            constantAscend = 0.135f;
        }

        public override void AddRecipes()
        {
            Recipe recipe = CreateRecipe();
            recipe.AddIngredient(ItemID.SoulofFlight, 14);
            recipe.AddIngredient(ItemID.Feather, 8);
            recipe.AddTile(TileID.MythrilAnvil);
            recipe.Register();
        }
    }
}
