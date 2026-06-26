using System.Collections.Generic;
using Microsoft.Xna.Framework;
using Terraria;
using Terraria.Audio;
using Terraria.DataStructures;
using Terraria.ID;
using Terraria.ModLoader;
using placeholder.Content.Players;
using placeholder.Content.Projectiles;

namespace placeholder.Content.Items
{
	public class VanillaItemTweaks : GlobalItem
	{
		public override void SetDefaults(Item entity)
		{
			if (entity.type == ItemID.Muramasa)
			{
				entity.damage = 19;
			}

			if (entity.type == ItemID.AquaScepter)
			{
				entity.damage = 49;
				entity.mana = 12;
				entity.knockBack = 6f;
				entity.useTime = 38;
				entity.useAnimation = 38;
				entity.reuseDelay = 8;
				entity.useStyle = ItemUseStyleID.Shoot;
				entity.noMelee = true;
				entity.channel = true;
				entity.autoReuse = true;
				entity.shoot = ModContent.ProjectileType<AquaScepterCharge>();
				entity.shootSpeed = 1f;
				entity.UseSound = null;
			}

			if (entity.type == ItemID.EoCShield)
			{
				entity.damage = 0;
			}

			if (entity.type == ItemID.Handgun)
			{
				entity.damage = 20;
				entity.crit = 12;
			}

			if (entity.type == ItemID.Musket)
			{
				entity.damage = 87;
				entity.crit = 20;
				entity.useTime = 98;
				entity.useAnimation = 98;
				entity.autoReuse = true;
				entity.shootSpeed = 11f;
			}

			if (entity.type == ItemID.SniperRifle)
			{
				entity.shootSpeed *= 4f;
			}

			if (entity.type == ItemID.BookofSkulls)
			{
				entity.shoot = ProjectileID.Skull;
				entity.shootSpeed = 4.4f;
				entity.damage = 40;
				entity.mana = 22;
				entity.useTime = 46;
				entity.useAnimation = 46;
				entity.knockBack = 4f;
			}

			if (entity.type == ItemID.DemonScythe)
			{
				entity.autoReuse = true;
			}
		}

		public override void UpdateInventory(Item item, Player player)
		{
			RemoveDeletedItem(item);
		}

		public override void PostUpdate(Item item)
		{
			RemoveDeletedItem(item);
		}

		public override void UseStyle(Item item, Player player, Rectangle heldItemFrame)
		{
			if (item.type != ItemID.AquaScepter)
			{
				return;
			}

			int elapsedUseTime = item.useAnimation - player.itemAnimation;

			if (elapsedUseTime < AquaScepterCharge.ChargeTime)
			{
				float chargeProgress = elapsedUseTime / (float)AquaScepterCharge.ChargeTime;
				float shakeStrength = MathHelper.Lerp(0.5f, 1.8f, chargeProgress);
				float shakeDirection = elapsedUseTime % 4 < 2 ? -1f : 1f;
				Vector2 aimDirection = new Vector2(player.direction, 0f).RotatedBy(player.itemRotation * player.direction);
				Vector2 shakeOffset = aimDirection.RotatedBy(MathHelper.PiOver2) * shakeDirection * shakeStrength;

				player.itemLocation += shakeOffset;
				player.itemRotation += MathHelper.ToRadians(1.2f) * shakeDirection * player.direction;
			}
		}

		public override void ModifyShootStats(Item item, Player player, ref Vector2 position, ref Vector2 velocity, ref int type, ref int damage, ref float knockback)
		{
			if (item.type == ItemID.BookofSkulls)
			{
				type = ProjectileID.Skull;
				velocity *= Main.rand.NextFloat(0.96f, 1.04f);
			}
		}

		public override bool Shoot(Item item, Player player, EntitySource_ItemUse_WithAmmo source, Vector2 position, Vector2 velocity, int type, int damage, float knockback)
		{
			if (item.type != ItemID.BookofSkulls)
			{
				return true;
			}

			player.GetModPlayer<BookOfSkullsPlayer>().StartBurst(velocity, damage, knockback);

			return false;
		}

		public override bool CanUseItem(Item item, Player player)
		{
			if (item.type == ItemID.ManaCrystal && player.ConsumedManaCrystals >= Player.ManaCrystalMax)
			{
				return player.GetModPlayer<ExpandedManaPlayer>().CanUseExtraManaCrystal();
			}

			return true;
		}

		public override bool? UseItem(Item item, Player player)
		{
			if (item.type != ItemID.ManaCrystal || player.ConsumedManaCrystals < Player.ManaCrystalMax)
			{
				return null;
			}

			if (player.GetModPlayer<ExpandedManaPlayer>().UseExtraManaCrystal())
			{
				SoundEngine.PlaySound(SoundID.Item4, player.Center);
				return true;
			}

			return false;
		}

		public override void UpdateAccessory(Item item, Player player, bool hideVisual)
		{
			if (item.type == ItemID.EoCShield)
			{
				player.GetModPlayer<ExpandedManaPlayer>().HasReworkedShieldOfCthulhu = true;
				player.eocDash = 0;
			}

			if (item.type == ItemID.Tabi || item.type == ItemID.MasterNinjaGear)
			{
				player.GetModPlayer<ExpandedManaPlayer>().HasTabiDashAccessory = true;
			}
		}

		public override void UpdateVisibleAccessory(Item item, Player player, bool hideVisual)
		{
			if (item.type == ItemID.EoCShield)
			{
				player.eocDash = 0;
			}
		}

		public override void UpdateVanity(Item item, Player player)
		{
			if (item.type == ItemID.EoCShield)
			{
				player.eocDash = 0;
			}
		}

		public override bool CanAccessoryBeEquippedWith(Item equippedItem, Item incomingItem, Player player)
		{
			if (IsDashStackPair(equippedItem.type, incomingItem.type))
			{
				return true;
			}

			return base.CanAccessoryBeEquippedWith(equippedItem, incomingItem, player);
		}

		public override void ModifyTooltips(Item item, List<TooltipLine> tooltips)
		{
			if (item.type == ItemID.AquaScepter)
			{
				ReplaceTooltip(tooltips, "Tooltip0", "Hold to charge a compressed water pulse");
				tooltips.Add(new TooltipLine(Mod, "ReworkTooltip", "Releasing early cancels the spell"));
			}

			if (item.type == ItemID.EoCShield)
			{
				ReplaceTooltip(tooltips, "Tooltip0", "Grants a short evasive dash");
				tooltips.Add(new TooltipLine(Mod, "ReworkTooltip", "Deals no contact damage; stacks with Tabi-style dashes"));
			}
		}

		private static bool IsDashStackPair(int firstType, int secondType)
		{
			return firstType == ItemID.EoCShield && IsTabiDashAccessory(secondType)
				|| secondType == ItemID.EoCShield && IsTabiDashAccessory(firstType);
		}

		private static bool IsTabiDashAccessory(int itemType)
		{
			return itemType == ItemID.Tabi || itemType == ItemID.MasterNinjaGear;
		}

		private static bool IsDeletedItem(int itemType)
		{
			return itemType == ItemID.NightsEdge || itemType == ItemID.ManaFlower;
		}

		private static void RemoveDeletedItem(Item item)
		{
			if (IsDeletedItem(item.type))
			{
				item.TurnToAir();
			}
		}

		private void ReplaceTooltip(List<TooltipLine> tooltips, string name, string text)
		{
			TooltipLine line = tooltips.Find(tooltip => tooltip.Mod == "Terraria" && tooltip.Name == name);

			if (line != null)
			{
				line.Text = text;
			}
			else
			{
				tooltips.Add(new TooltipLine(Mod, name, text));
			}
		}
	}
}
