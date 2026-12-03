using Terraria;
using Terraria.ID;
using Terraria.ModLoader;
using PutinDvizh.Mounts;

namespace PutinDvizh.Items.Mounts
{
    // Whistle that summons the rideable bear. Mount items are not consumed.
    public class TaigaWhistle : ModItem
    {
        public override void SetStaticDefaults()
        {
            Item.ResearchUnlockCount = 1;
        }

        public override void SetDefaults()
        {
            Item.width = 26;
            Item.height = 26;
            Item.useStyle = ItemUseStyleID.HoldUp;
            Item.useTime = 25;
            Item.useAnimation = 25;
            Item.UseSound = SoundID.Item25;
            Item.noMelee = true;
            Item.rare = ItemRarityID.Pink;
            Item.value = Item.sellPrice(gold: 5);
            Item.mountType = ModContent.MountType<TaigaBear>();
        }

        public override void AddRecipes()
        {
            Recipe recipe = CreateRecipe();
            recipe.AddIngredient(ItemID.HoneyBlock, 5);
            recipe.AddIngredient(ItemID.Silk, 6);
            recipe.AddIngredient(ItemID.SoulofNight, 3);
            recipe.AddTile(TileID.Anvils);
            recipe.Register();
        }
    }
}
