using Microsoft.Xna.Framework;
using Terraria;
using Terraria.Audio;
using Terraria.DataStructures;
using Terraria.ID;
using Terraria.ModLoader;

namespace placeholder.Content.Projectiles
{
	public class AquaScepterCharge : ModProjectile
	{
		public const int ChargeTime = 26;
		private const int RecoveryTime = 8;

		public override string Texture => "Terraria/Images/Projectile_1";

		public override void SetDefaults()
		{
			Projectile.width = 2;
			Projectile.height = 2;
			Projectile.friendly = false;
			Projectile.penetrate = -1;
			Projectile.tileCollide = false;
			Projectile.ignoreWater = true;
			Projectile.timeLeft = ChargeTime + RecoveryTime;
			Projectile.hide = true;
		}

		public override bool? CanDamage()
		{
			return false;
		}

		public override bool PreDraw(ref Color lightColor)
		{
			return false;
		}

		public override void OnSpawn(IEntitySource source)
		{
			if (Projectile.velocity.LengthSquared() < 0.01f)
			{
				Projectile.velocity = Vector2.UnitX;
			}

			Projectile.velocity = Vector2.Normalize(Projectile.velocity);
			SoundEngine.PlaySound(SoundID.Item13, Projectile.Center);
		}

		public override void AI()
		{
			Player player = Main.player[Projectile.owner];

			if (!player.active || player.dead)
			{
				Projectile.Kill();
				return;
			}

			Vector2 direction = Projectile.velocity.SafeNormalize(Vector2.UnitX * player.direction);
			player.ChangeDir(direction.X >= 0f ? 1 : -1);

			Vector2 muzzlePosition = player.RotatedRelativePoint(player.MountedCenter) + direction * 30f;
			float timer = Projectile.ai[0]++;
			bool charging = timer < ChargeTime;

			if (charging)
			{
				if (!player.channel || player.HeldItem.type != ItemID.AquaScepter)
				{
					Projectile.Kill();
					return;
				}

				if (timer % 6f == 0f)
				{
					Dust dust = Dust.NewDustPerfect(muzzlePosition, DustID.Water, -direction.RotatedByRandom(0.4f) * 1.5f, 80, default, 0.9f);
					dust.noGravity = true;
				}
			}
			else if (timer == ChargeTime)
			{
				FirePulse(player, direction);
			}

			Projectile.Center = muzzlePosition;
		}

		private void FirePulse(Player player, Vector2 direction)
		{
			Vector2 muzzle = player.RotatedRelativePoint(player.MountedCenter) + direction * 34f;
			Vector2 velocity = direction * 15.6f;

			SoundEngine.PlaySound(SoundID.Item21, muzzle);

			if (Main.myPlayer == Projectile.owner)
			{
				Projectile.NewProjectile(
					Projectile.GetSource_FromThis(),
					muzzle,
					velocity,
					ModContent.ProjectileType<AquaScepterPulse>(),
					Projectile.damage,
					Projectile.knockBack,
					Projectile.owner
				);
			}

			for (int i = 0; i < 18; i++)
			{
				Vector2 dustVelocity = direction.RotatedByRandom(0.5f) * Main.rand.NextFloat(2f, 7f);
				Dust dust = Dust.NewDustPerfect(muzzle, DustID.Water, dustVelocity, 70, default, Main.rand.NextFloat(1f, 1.6f));
				dust.noGravity = true;
			}
		}
	}
}
