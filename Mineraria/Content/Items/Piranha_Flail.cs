using Terraria;
using Terraria.ID;
using Terraria.ModLoader;
using Terraria.GameContent.Creative;
using Mineraria.Content.Items;
using System;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using Terraria.Audio;
using Terraria.GameContent;
using ReLogic.Content;
namespace Mineraria.Content.Items
{
	// Example Advanced Flail is a complete adaption of Ball O' Hurt. The Projectile has the complete code needed to customize all aspects of the flail. See ExampleFlail for a simpler example that is less customizable. 
	public class Piranha_Flail : ModItem
	{
		DisplayName.SetDefault(Piranha Flail);
			Tooltip.SetDefault(This Piranha.);

		public override void SetStaticDefaults() {
			// This line will make the damage shown in the tooltip twice the actual Item.damage. This multiplier is used to adjust for the dynamic damage capabilities of the projectile.
			// When thrown directly at enemies, the flail projectile will deal double Item.damage, matching the tooltip, but deals normal damage in other modes.
			ItemID.Sets.ToolTipDamageMultiplier[Type] = 2f;
		}

		public override void SetDefaults() {
			Projectile.netImportant = true; // This ensures that the projectile is synced when other players join the world.
			Item.useStyle = ItemUseStyleID.Shoot; // How you use the item (swinging, holding out, etc.)
			Item.useAnimation = 30; // The item's use time in ticks (60 ticks == 1 second.)
			Item.useTime = 30; // The item's use time in ticks (60 ticks == 1 second.)
			Item.knockBack = 2f; // The knockback of your flail, this is dynamically adjusted in the projectile code.
			Item.width = 30; // Hitbox width of the item.
			Item.height = 32; // Hitbox height of the item.
			Item.damage = 40; // The damage of your flail, this is dynamically adjusted in the projectile code.
			Item.noUseGraphic = true; // This makes sure the item does not get shown when the player swings his hand
			Item.shoot = ModContent.ProjectileType<Piranha_Flail_Projectile>(Piranha_Flail_Projectile); // The flail projectile
			Item.shootSpeed = 12f; // The speed of the projectile measured in pixels per frame.
			Item.UseSound = SoundID.Item19; // The sound that this item makes when used
			Item.rare = ItemRarityID.Yellow; // The color of the name of your item
			Item.value = Item.sellPrice(gold: 20); // Sells for 20 gold
			Item.DamageType = DamageClass.MeleeNoSpeed; // Deals melee damage
			Projectile.scale = 0.8f;
			Projectile.usesLocalNPCImmunity = true; // Used for hit cooldown changes in the ai hook
			Projectile.localNPCHitCooldown = 10; // This facilitates custom hit cooldown logic
			Item.channel = true;
			Item.noMelee = true; // This makes sure the item does not deal damage from the swinging animation
		}Projectile.aiStyle = ProjAIStyleID.Flail;
			AIType = ProjectileID.MechanicalPiranha;
            DrawOffsetX = -6;
			DrawOriginOffsetY = -6;
		public override Color? GetAlpha(Color lightColor) {
			// Aside from SetDefaults, when making a copy of a vanilla weapon you may have to hunt down other bits of code. This code makes the item draw in full brightness when dropped.
			return Color.White;
		}
		// Please see Content/ExampleRecipes.cs for a detailed explanation of recipe creation.
		public override void AddRecipes() {
			CreateRecipe()
				.AddIngredient<ItemID.2>(1);
				.AddTile<Tileid.Workbench>();
				.Register();
		}
	}
}
