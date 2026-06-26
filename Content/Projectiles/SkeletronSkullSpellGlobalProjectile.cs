using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using Terraria;
using Terraria.GameContent;
using Terraria.ID;
using Terraria.ModLoader;

namespace placeholder.Content.Projectiles
{
	public class SkeletronSkullSpellGlobalProjectile : GlobalProjectile
	{
		public override bool InstancePerEntity => true;

		private bool isPlayerSkullSpell;
		private bool isPlayerDemonScytheSpell;
		private int skullAge;
		private float skullCurveDirection = 1f;
		private float skullCurveStrength = MathHelper.ToRadians(0.45f);
		private int skullStraightTime = 16;
		private int skullCurveDuration = 34;
		private int skullHomingDelay = 16;
		private float skullHomingStrength = 0.035f;
		private float skullMaxSpeed = 5.4f;
		private float skullHomingRange = 480f;

		public override void SetStaticDefaults()
		{
			ProjectileID.Sets.TrailCacheLength[ProjectileID.Skull] = 8;
			ProjectileID.Sets.TrailingMode[ProjectileID.Skull] = 0;
		}

		public override void SetDefaults(Projectile entity)
		{
			if (entity.type == ProjectileID.Skull)
			{
				entity.usesLocalNPCImmunity = true;
				entity.localNPCHitCooldown = 18;
			}
		}

		public override void OnSpawn(Projectile projectile, Terraria.DataStructures.IEntitySource source)
		{
			if (projectile.owner < 0 || projectile.owner >= Main.maxPlayers)
			{
				return;
			}

			Player owner = Main.player[projectile.owner];

			if (projectile.type == ProjectileID.Skull && owner.HeldItem.type == ItemID.BookofSkulls)
			{
				MarkAsPlayerSkullSpell(projectile);
			}

			if (projectile.type == ProjectileID.DemonScythe && owner.HeldItem.type == ItemID.DemonScythe)
			{
				isPlayerDemonScytheSpell = true;
				projectile.netUpdate = true;
			}
		}

		public void MarkAsPlayerSkullSpell(Projectile projectile)
		{
			MarkAsPlayerSkullSpell(projectile, Main.rand.NextBool() ? -1f : 1f, MathHelper.ToRadians(0.45f), 16, 34, 28, 0.035f, 5.4f, 480f);
		}

		public void MarkAsPlayerSkullSpell(Projectile projectile, float curveDirection, float curveStrength, int straightTime, int curveDuration, int homingDelay, float homingStrength, float maxSpeed, float homingRange)
		{
			isPlayerSkullSpell = true;
			skullAge = 0;
			skullCurveDirection = curveDirection;
			skullCurveStrength = curveStrength;
			skullStraightTime = straightTime;
			skullCurveDuration = curveDuration;
			skullHomingDelay = homingDelay;
			skullHomingStrength = homingStrength;
			skullMaxSpeed = maxSpeed;
			skullHomingRange = homingRange;
			projectile.friendly = true;
			projectile.hostile = false;
			projectile.DamageType = DamageClass.Magic;
			projectile.penetrate = 1;
			projectile.timeLeft = Main.rand.Next(260, 360);
			projectile.netUpdate = true;
		}

		public override bool PreAI(Projectile projectile)
		{
			if (isPlayerDemonScytheSpell && projectile.ai[0] < 28f)
			{
				projectile.ai[0] += 1.15f;
			}

			if (!isPlayerSkullSpell)
			{
				return true;
			}

			projectile.friendly = true;
			projectile.hostile = false;
			projectile.DamageType = DamageClass.Magic;
			skullAge++;

			if (projectile.velocity.LengthSquared() > 0.01f)
			{
				if (skullAge > skullStraightTime && skullAge <= skullStraightTime + skullCurveDuration)
				{
					float curveProgress = (skullAge - skullStraightTime) / (float)skullCurveDuration;
					float curveFade = Utils.GetLerpValue(1f, 0f, curveProgress, true);
					projectile.velocity = projectile.velocity.RotatedBy(skullCurveDirection * skullCurveStrength * curveFade);
				}

				if (skullAge >= skullHomingDelay)
				{
					NPC target = FindTarget(projectile, skullHomingRange);

					if (target != null)
					{
						Vector2 desiredVelocity = projectile.DirectionTo(target.Center) * skullMaxSpeed;
						projectile.velocity = Vector2.Lerp(projectile.velocity, desiredVelocity, skullHomingStrength);
					}
				}

				if (projectile.velocity.Length() > skullMaxSpeed)
				{
					projectile.velocity = Vector2.Normalize(projectile.velocity) * skullMaxSpeed;
				}

				UpdateVisualDirection(projectile);
			}

			return false;
		}

		public override void PostAI(Projectile projectile)
		{
			if (isPlayerSkullSpell)
			{
				projectile.friendly = true;
				projectile.hostile = false;
				projectile.DamageType = DamageClass.Magic;

				if (projectile.velocity.LengthSquared() > 0.01f)
				{
					UpdateVisualDirection(projectile);
				}
			}
		}

		public override bool PreDraw(Projectile projectile, ref Color lightColor)
		{
			if (!isPlayerSkullSpell)
			{
				return true;
			}

			Texture2D texture = TextureAssets.Projectile[projectile.type].Value;
			Rectangle frame = texture.Frame(1, Main.projFrames[projectile.type], 0, projectile.frame);
			Vector2 origin = frame.Size() * 0.5f;

			for (int i = projectile.oldPos.Length - 1; i > 0; i--)
			{
				if (projectile.oldPos[i] == Vector2.Zero)
				{
					continue;
				}

				float progress = 1f - i / (float)projectile.oldPos.Length;
				Color trailColor = new Color(170, 25, 35, 0) * (0.22f * progress);
				Vector2 drawPosition = projectile.oldPos[i] + projectile.Size * 0.5f - Main.screenPosition;
				float rotation = projectile.oldRot[i] == 0f ? projectile.rotation : projectile.oldRot[i];
				Vector2 oldVelocity = i == 1 ? projectile.position - projectile.oldPos[i] : projectile.oldPos[i - 1] - projectile.oldPos[i];
				SpriteEffects effects = GetSkullEffects(oldVelocity);

				Main.EntitySpriteDraw(texture, drawPosition, frame, trailColor, rotation, origin, projectile.scale, effects, 0);
			}

			SpriteEffects currentEffects = GetSkullEffects(projectile.velocity);
			Main.EntitySpriteDraw(texture, projectile.Center - Main.screenPosition, frame, lightColor, projectile.rotation, origin, projectile.scale, currentEffects, 0);

			return false;
		}

		private static void UpdateVisualDirection(Projectile projectile)
		{
			projectile.spriteDirection = projectile.velocity.X >= 0f ? 1 : -1;
			projectile.rotation = GetSkullVisualRotation(projectile.velocity);
		}

		private static float GetSkullVisualRotation(Vector2 velocity)
		{
			if (velocity.LengthSquared() < 0.01f)
			{
				return 0f;
			}

			float baseAngle = velocity.X >= 0f ? 0f : MathHelper.Pi;
			return MathHelper.Clamp(MathHelper.WrapAngle(velocity.ToRotation() - baseAngle), -0.65f, 0.65f);
		}

		private static SpriteEffects GetSkullEffects(Vector2 velocity)
		{
			return velocity.X >= 0f ? SpriteEffects.None : SpriteEffects.FlipHorizontally;
		}

		private static NPC FindTarget(Projectile projectile, float maxDistance)
		{
			NPC bestTarget = null;
			float bestDistanceSquared = maxDistance * maxDistance;

			for (int i = 0; i < Main.maxNPCs; i++)
			{
				NPC npc = Main.npc[i];

				if (!npc.CanBeChasedBy(projectile))
				{
					continue;
				}

				float distanceSquared = Vector2.DistanceSquared(projectile.Center, npc.Center);

				if (distanceSquared < bestDistanceSquared && Collision.CanHitLine(projectile.position, projectile.width, projectile.height, npc.position, npc.width, npc.height))
				{
					bestTarget = npc;
					bestDistanceSquared = distanceSquared;
				}
			}

			return bestTarget;
		}
	}
}
