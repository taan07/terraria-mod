using Microsoft.Xna.Framework;
using Terraria;
using Terraria.ID;
using Terraria.ModLoader;

namespace placeholder.Content.Projectiles
{
	public class BulletCasingVisual : ModProjectile
	{
		public override void SetDefaults()
		{
			Projectile.width = 8;
			Projectile.height = 8;
			Projectile.friendly = false;
			Projectile.hostile = false;
			Projectile.damage = 0;
			Projectile.penetrate = -1;
			Projectile.timeLeft = 180;
			Projectile.tileCollide = true;
			Projectile.ignoreWater = false;
			Projectile.netImportant = false;
		}

		public override void AI()
		{
			Projectile.velocity.Y += 0.22f;
			Projectile.velocity.X *= 0.992f;
			Projectile.rotation += Projectile.velocity.X * 0.22f;

			if (Projectile.timeLeft < 45)
			{
				Projectile.alpha = 255 - Projectile.timeLeft * 255 / 45;
			}
		}

		public override bool OnTileCollide(Vector2 oldVelocity)
		{
			if (Projectile.velocity.X != oldVelocity.X)
			{
				Projectile.velocity.X = -oldVelocity.X * 0.35f;
			}

			if (Projectile.velocity.Y != oldVelocity.Y)
			{
				Projectile.velocity.Y = -oldVelocity.Y * 0.28f;
			}

			if (Projectile.velocity.LengthSquared() < 0.45f)
			{
				Projectile.velocity = Vector2.Zero;
				Projectile.tileCollide = false;
				Projectile.timeLeft = System.Math.Min(Projectile.timeLeft, 70);
			}

			return false;
		}

		public override bool? CanDamage()
		{
			return false;
		}
	}
}
