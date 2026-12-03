using Terraria;
using Terraria.ID;
using Terraria.ModLoader;
using PutinDvizh.Buffs;

namespace PutinDvizh.Items.Consumables
{
    // Ginseng tonic: 8-minute Composure buff.
    public class GinsengTonic : ModItem
    {
        public override void SetStaticDefaults()
        {
            Item.ResearchUnlockCount = 10;
        }

        public override void SetDefaults()
        {
            Item.width = 20;
            Item.height = 30;
            Item.useStyle = ItemUseStyleID.DrinkLiquid;
            Item.useAnimation = 15;
            Item.useTime = 15;
            Item.useTurn = true;
            Item.UseSound = SoundID.Item3;
            Item.consumable = true;
            Item.maxStack = Item.CommonMaxStack;
            Item.rare = ItemRarityID.Blue;
            Item.value = Item.sellPrice(silver: 2);
            Item.buffType = ModContent.BuffType<Composure>();
            Item.buffTime = 28800; // 8 minutes
        }

        public override void AddRecipes()
        {
            Recipe recipe = CreateRecipe();
            recipe.AddIngredient(ItemID.BottledWater);
            recipe.AddIngredient(ItemID.Daybloom, 2);
            recipe.AddIngredient(ItemID.GlowingMushroom);
            recipe.AddTile(TileID.Bottles);
            recipe.Register();
        }
    }
}
