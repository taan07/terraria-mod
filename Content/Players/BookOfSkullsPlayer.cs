using Microsoft.Xna.Framework;
using Terraria;
using Terraria.ID;
using Terraria.ModLoader;
using placeholder.Content.Projectiles;

namespace placeholder.Content.Players
{
	public class BookOfSkullsPlayer : ModPlayer
	{
		private const int BurstCount = 4;

		private int burstShotsRemaining;
		private int burstTimer;
		private int burstIndex;
		private Vector2 burstBaseVelocity;
		private int burstDamage;
		private float burstKnockback;

		private static readonly float[] BurstOffsets = { -7f, -2f, 3f, 8f };

		public void StartBurst(Vector2 baseVelocity, int damage, float knockback)
		{
			burstShotsRemaining = BurstCount;
			burstTimer = 0;
			burstIndex = 0;
			burstBaseVelocity = baseVelocity;
			burstDamage = damage;
			burstKnockback = knockback;
		}

		public override void PostUpdate()
		{
			if (burstShotsRemaining <= 0)
			{
				return;
			}

			if (burstTimer > 0)
			{
				burstTimer--;
				return;
			}

			SpawnBurstSkull();
			burstShotsRemaining--;
			burstIndex++;
			burstTimer = 4;
		}

		private void SpawnBurstSkull()
		{
			Vector2 aimDirection = burstBaseVelocity.SafeNormalize(Vector2.UnitX * Player.direction);
			Vector2 spawnPosition = Player.RotatedRelativePoint(Player.MountedCenter) + aimDirection * 20f;
			float angleOffset = BurstOffsets[burstIndex] + Main.rand.NextFloat(-5f, 5f);
			Vector2 velocity = aimDirection.RotatedBy(MathHelper.ToRadians(angleOffset)) * Main.rand.NextFloat(4.2f, 5.5f);

			float curveDirection = Main.rand.NextBool() ? -1f : 1f;
			float curveStrength = MathHelper.ToRadians(Main.rand.NextFloat(0.75f, 1.45f));
			int straightTime = Main.rand.Next(12, 22);
			int curveDuration = Main.rand.Next(42, 74);
			int homingDelay = straightTime + Main.rand.Next(24, 42);
			float homingStrength = Main.rand.NextFloat(0.018f, 0.032f);
			float maxSpeed = Main.rand.NextFloat(5.1f, 6.6f);
			float homingRange = Main.rand.NextFloat(440f, 660f);

			Projectile projectile = Projectile.NewProjectileDirect(Player.GetSource_ItemUse(Player.HeldItem), spawnPosition, velocity, ProjectileID.Skull, burstDamage, burstKnockback, Player.whoAmI);
			projectile.GetGlobalProjectile<SkeletronSkullSpellGlobalProjectile>().MarkAsPlayerSkullSpell(projectile, curveDirection, curveStrength, straightTime, curveDuration, homingDelay, homingStrength, maxSpeed, homingRange);
		}
	}
}
