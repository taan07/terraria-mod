using Microsoft.Xna.Framework;
using System;
using Terraria;
using Terraria.ModLoader;

namespace placeholder.Content.Players
{
	public class GunEffectsPlayer : ModPlayer
	{
		private int screenShakeTime;
		private int screenShakeMaxTime;
		private float screenShakeStrength;

		public int WeaponKickTime;
		public int WeaponKickMaxTime;
		public float WeaponKickStrength;
		public Vector2 LastShotDirection = Vector2.UnitX;
		public int MuzzleFlashTime;
		public int MuzzleFlashMaxTime;
		public int MuzzleFlashStyle;
		public float MuzzleFlashScale;
		public bool MusketCasingPending;

		public void ApplyGunKick(Vector2 shotVelocity, float strength, int duration)
		{
			if (shotVelocity.LengthSquared() > 0.001f)
			{
				LastShotDirection = Vector2.Normalize(shotVelocity);
			}

			WeaponKickStrength = strength;
			WeaponKickTime = duration;
			WeaponKickMaxTime = duration;

			screenShakeStrength = MathHelper.Max(screenShakeStrength, strength * 0.55f);
			screenShakeTime = Math.Max(screenShakeTime, duration);
			screenShakeMaxTime = Math.Max(screenShakeMaxTime, duration);
		}

		public void StartMuzzleFlash(float power, int duration)
		{
			MuzzleFlashTime = duration;
			MuzzleFlashMaxTime = duration;
			MuzzleFlashStyle = Main.rand.Next(3);
			MuzzleFlashScale = MathHelper.Clamp(0.75f + power * 0.25f, 0.85f, 1.35f);
		}

		public void ScheduleMusketCasing()
		{
			MusketCasingPending = true;
		}

		public override void PostUpdate()
		{
			if (WeaponKickTime > 0)
			{
				WeaponKickTime--;
			}

			if (screenShakeTime > 0)
			{
				screenShakeTime--;
			}
			else
			{
				screenShakeStrength = 0f;
				screenShakeMaxTime = 0;
			}

			if (MuzzleFlashTime > 0)
			{
				MuzzleFlashTime--;
			}
		}

		public override void ModifyScreenPosition()
		{
			if (Player.whoAmI != Main.myPlayer || screenShakeTime <= 0 || screenShakeMaxTime <= 0)
			{
				return;
			}

			float fade = screenShakeTime / (float)screenShakeMaxTime;
			float angle = Main.rand.NextFloat(MathHelper.TwoPi);
			float distance = Main.rand.NextFloat(screenShakeStrength) * fade;

			Main.screenPosition += new Vector2(MathF.Cos(angle), MathF.Sin(angle)) * distance;
		}
	}
}
