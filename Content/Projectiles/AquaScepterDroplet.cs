using Microsoft.Xna.Framework;
using Terraria;
using Terraria.ID;
using Terraria.ModLoader;

namespace placeholder.Content.Projectiles
{
	public class AquaScepterDroplet : ModProjectile
	{
		public override string Texture => "Terraria/Images/Projectile_" + ProjectileID.WaterBolt;

		public override void SetDefaults()
		{
			Projectile.width = 8;
			Projectile.height = 8;
			Projectile.friendly = false;
			Projectile.hostile = false;
			Projectile.penetrate = -1;
			Projectile.timeLeft = 55;
			Projectile.tileCollide = true;
			Projectile.ignoreWater = true;
			Projectile.alpha = 65;
			Projectile.scale = 0.35f;
		}

		public override bool? CanDamage()
		{
			return false;
		}

		public override void AI()
		{
			if (Projectile.ai[0] == 0f)
			{
				Projectile.velocity.Y += 0.28f;
				Projectile.rotation += Projectile.velocity.X * 0.08f;
			}
			else
			{
				Projectile.velocity = Vector2.Zero;
				Projectile.rotation = 0f;
				Projectile.alpha = 95;
			}

			Lighting.AddLight(Projectile.Center, 0.02f, 0.08f, 0.12f);
		}

		public override bool OnTileCollide(Vector2 oldVelocity)
		{
			Projectile.ai[0] = 1f;
			Projectile.tileCollide = false;
			Projectile.velocity = Vector2.Zero;
			Projectile.timeLeft = 22;
			Projectile.netUpdate = true;
			return false;
		}
	}
}
