using Terraria;
using Terraria.ID;
using Terraria.ModLoader;

namespace PutinDvizh.Items.Weapons
{
    // Hypersonic dagger launcher: throws fast blades that slightly home in on
    // enemies. Uses the vanilla MagicDagger projectile so the AI stays crisp.
    public class HypersonicDagger : ModItem
    {
        public override void SetStaticDefaults()
        {
            Item.ResearchUnlockCount = 1;
        }

        public override void SetDefaults()
        {
            Item.width = 28;
            Item.height = 28;
            Item.DamageType = DamageClass.Throwing;
            Item.damage = 38;
            Item.knockBack = 2f;
            Item.useStyle = ItemUseStyleID.Swing;
            Item.useTime = 14;
            Item.useAnimation = 14;
            Item.useTurn = true;
            Item.noMelee = true;
            Item.shoot = ProjectileID.MagicDagger;
            Item.shootSpeed = 16f;
            Item.UseSound = SoundID.Item1;
            Item.rare = ItemRarityID.Pink;
            Item.value = Item.sellPrice(gold: 2);
        }

        public override void AddRecipes()
        {
            Recipe recipe = CreateRecipe();
            recipe.AddRecipeGroup(RecipeGroupID.IronBar, 12);
            recipe.AddIngredient(ItemID.SoulofNight, 3);
            recipe.AddTile(TileID.Anvils);
            recipe.Register();
        }
    }
}
