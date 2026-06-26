using System;
using Microsoft.Xna.Framework;
using Terraria.ModLoader;
using Terraria.ModLoader.IO;

namespace placeholder.Content.Players
{
	public class ExpandedManaPlayer : ModPlayer
	{
		public const int MaxExtraManaCrystals = 10;
		public const int ManaPerCrystal = 20;
		private const float ShieldDashSpeed = 9.5f;
		private const int ShieldDashDuration = 14;
		private const float StackedDashSpeed = 19f;
		private const int StackedDashDuration = 18;

		public int ExtraManaCrystals { get; private set; }
		public bool HasReworkedShieldOfCthulhu { get; set; }
		public bool HasTabiDashAccessory { get; set; }

		private int reworkedDashTimer;
		private int reworkedDashDirection;
		private int previousDashDelay;

		public bool CanUseExtraManaCrystal()
		{
			return Player.ConsumedManaCrystals >= Terraria.Player.ManaCrystalMax && ExtraManaCrystals < MaxExtraManaCrystals;
		}

		public bool UseExtraManaCrystal()
		{
			if (!CanUseExtraManaCrystal())
			{
				return false;
			}

			ExtraManaCrystals++;
			Player.statMana = Math.Min(Player.statMana + ManaPerCrystal, Player.statManaMax2 + ManaPerCrystal);
			return true;
		}

		public override void ModifyMaxStats(out StatModifier health, out StatModifier mana)
		{
			base.ModifyMaxStats(out health, out mana);
			mana.Base += ExtraManaCrystals * ManaPerCrystal;
		}

		public override void ResetEffects()
		{
			HasReworkedShieldOfCthulhu = false;
			HasTabiDashAccessory = false;
		}

		public override void PostUpdateEquips()
		{
			if (HasReworkedShieldOfCthulhu)
			{
				Player.dashType = 2;
				Player.eocDash = 0;
			}
		}

		public override void PreUpdateMovement()
		{
			if (!HasReworkedShieldOfCthulhu)
			{
				reworkedDashTimer = 0;
				reworkedDashDirection = 0;
				previousDashDelay = Player.dashDelay;
				return;
			}

			bool justStartedDash = previousDashDelay != -1 && Player.dashDelay == -1;

			if (justStartedDash && Math.Abs(Player.velocity.X) > 2f)
			{
				reworkedDashDirection = Math.Sign(Player.velocity.X);
				reworkedDashTimer = HasTabiDashAccessory ? StackedDashDuration : ShieldDashDuration;
			}

			previousDashDelay = Player.dashDelay;

			if (reworkedDashTimer <= 0 || reworkedDashDirection == 0)
			{
				return;
			}

			float speed = HasTabiDashAccessory ? StackedDashSpeed : ShieldDashSpeed;
			Player.velocity.X = reworkedDashDirection * speed;
			Player.armorEffectDrawShadowEOCShield = true;
			Player.eocDash = 0;
			reworkedDashTimer--;

			if (reworkedDashTimer == 0)
			{
				reworkedDashDirection = 0;
			}

			if (Player.velocity.Y > 0f)
			{
				Player.velocity.Y *= 0.96f;
			}
		}

		public override void SaveData(TagCompound tag)
		{
			if (ExtraManaCrystals > 0)
			{
				tag["extraManaCrystals"] = ExtraManaCrystals;
			}
		}

		public override void LoadData(TagCompound tag)
		{
			ExtraManaCrystals = Math.Clamp(tag.GetInt("extraManaCrystals"), 0, MaxExtraManaCrystals);
		}
	}
}
