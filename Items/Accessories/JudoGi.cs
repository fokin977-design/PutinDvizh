using Terraria;
using Terraria.ID;
using Terraria.ModLoader;

namespace PutinDvizh.Items.Accessories
{
    // Judo gi: the Master of Sport training outfit. Boosts melee damage,
    // melee speed and crit chance — nothing personal, just sport.
    public class JudoGi : ModItem
    {
        public override void SetStaticDefaults()
        {
            Item.ResearchUnlockCount = 1;
        }

        public override void SetDefaults()
        {
            Item.width = 26;
            Item.height = 26;
            Item.accessory = true;
            Item.rare = ItemRarityID.Green;
            Item.value = Item.sellPrice(gold: 1, silver: 50);
        }

        public override void UpdateAccessory(Player player, bool hideVisual)
        {
            player.GetDamage(DamageClass.Melee) += 0.1f;
            player.GetAttackSpeed(DamageClass.Melee) += 0.1f;
            player.GetCritChance(DamageClass.Melee) += 8;
        }

        public override void AddRecipes()
        {
            Recipe recipe = CreateRecipe();
            recipe.AddIngredient(ItemID.Silk, 12);
            recipe.AddIngredient(ItemID.BlackThread, 1);
            recipe.AddTile(TileID.Loom);
            recipe.Register();
        }
    }
}
