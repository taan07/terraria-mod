using Microsoft.Xna.Framework;
using Terraria;
using Terraria.Audio;
using Terraria.Enums;
using Terraria.ID;
using Terraria.ModLoader;

namespace placeholder.Content.Projectiles
{
	public class AquaScepterPulse : ModProjectile
	{
		public override string Texture => "Terraria/Images/Projectile_" + ProjectileID.WaterBolt;

		public override void SetDefaults()
		{
			Projectile.width = 26;
			Projectile.height = 26;
			Projectile.friendly = true;
			Projectile.DamageType = DamageClass.Magic;
			Projectile.penetrate = -1;
			Projectile.timeLeft = 72;
			Projectile.alpha = 15;
			Projectile.ignoreWater = true;
			Projectile.tileCollide = true;
			Projectile.usesLocalNPCImmunity = true;
			Projectile.localNPCHitCooldown = 18;
			Projectile.extraUpdates = 1;
		}

		public override void AI()
		{
			Projectile.rotation = Projectile.velocity.ToRotation();
			Projectile.scale = 1.25f;
			Lighting.AddLight(Projectile.Center, 0.08f, 0.45f, 0.75f);

			for (int i = 0; i < 4; i++)
			{
				Vector2 offset = Main.rand.NextVector2Circular(Projectile.width * 0.4f, Projectile.height * 0.4f);
				Vector2 velocity = -Projectile.velocity * Main.rand.NextFloat(0.05f, 0.18f) + Main.rand.NextVector2Circular(1.4f, 1.4f);
				Dust dust = Dust.NewDustPerfect(Projectile.Center + offset, DustID.Water, velocity, 60, default, Main.rand.NextFloat(1.2f, 2f));
				dust.noGravity = true;
			}
		}

		public override bool? CanCutTiles()
		{
			return true;
		}

		public override void CutTiles()
		{
			DelegateMethods.tilecut_0 = TileCuttingContext.AttackProjectile;
			Vector2 start = Projectile.Center - Projectile.velocity.SafeNormalize(Vector2.Zero) * 24f;
			Vector2 end = Projectile.Center + Projectile.velocity.SafeNormalize(Vector2.Zero) * 24f;
			Utils.PlotTileLine(start, end, Projectile.width + 12, DelegateMethods.CutTiles);
		}

		public override void OnHitNPC(NPC target, NPC.HitInfo hit, int damageDone)
		{
			if (Projectile.ai[0] == 0f)
			{
				Projectile.Kill();
			}
		}

		public override void ModifyHitNPC(NPC target, ref NPC.HitModifiers modifiers)
		{
			if (Projectile.ai[0] != 1f)
			{
				return;
			}

			Vector2 closestPoint = new Vector2(
				MathHelper.Clamp(Projectile.Center.X, target.Hitbox.Left, target.Hitbox.Right),
				MathHelper.Clamp(Projectile.Center.Y, target.Hitbox.Top, target.Hitbox.Bottom)
			);
			float radius = Projectile.width * 0.5f;
			float distance = Vector2.Distance(Projectile.Center, closestPoint);
			float falloff = MathHelper.Clamp(1f - distance / radius, 0f, 1f);
			modifiers.FinalDamage *= falloff * falloff * falloff;
		}

		public override bool OnTileCollide(Vector2 oldVelocity)
		{
			Projectile.Kill();
			return false;
		}

		public override void OnKill(int timeLeft)
		{
			Vector2 impactCenter = Projectile.Center;
			Projectile.ai[0] = 1f;
			Projectile.Resize(152, 152);
			Projectile.Center = impactCenter;
			Projectile.Damage();

			SoundEngine.PlaySound(SoundID.Item21, Projectile.Center);

			for (int i = 0; i < 66; i++)
			{
				Vector2 velocity = Main.rand.NextVector2Circular(7f, 7f);
				Dust dust = Dust.NewDustPerfect(Projectile.Center, DustID.Water, velocity, 80, default, Main.rand.NextFloat(1f, 1.8f));
				dust.noGravity = i < 32;
			}

			if (Projectile.owner == Main.myPlayer)
			{
				for (int i = 0; i < 18; i++)
				{
					Vector2 velocity = Main.rand.NextVector2Circular(6f, 5f);
					velocity.Y -= Main.rand.NextFloat(1f, 4f);
					Projectile.NewProjectile(
						Projectile.GetSource_FromThis(),
						Projectile.Center,
						velocity,
						ModContent.ProjectileType<AquaScepterDroplet>(),
						0,
						0f,
						Projectile.owner
					);
				}
			}
		}
	}
}
