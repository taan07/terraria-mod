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
	public class GunEffectsGlobalItem : GlobalItem
	{
		private const int MusketCasingEjectTick = 45;

		private static readonly SoundStyle HandgunFireSound = new SoundStyle("placeholder/Assets/Sounds/Items/Guns/Handgun/HandgunFire")
		{
			Volume = 0.2f,
			PitchVariance = 0.2f,
			MaxInstances = 6
		};

		private static readonly SoundStyle AssaultRifleFireSound = new SoundStyle("placeholder/Assets/Sounds/Items/Guns/AssaultRifle/AssaultRifleFire", 3)
		{
			Volume = 0.18f,
			PitchVariance = 0.2f,
			MaxInstances = 8
		};

		private static readonly SoundStyle MusketFireSound = new SoundStyle("placeholder/Assets/Sounds/Items/Guns/Musket/MusketFire")
		{
			Volume = 0.45f,
			PitchVariance = 0.06f,
			MaxInstances = 3
		};

		private static readonly SoundStyle ShotgunFireSound = new SoundStyle("placeholder/Assets/Sounds/Items/Guns/Shotgun/ShotgunFire", 4)
		{
			Volume = 0.24f,
			PitchVariance = 0.16f,
			MaxInstances = 5
		};

		private static readonly SoundStyle MinigunFireSound = new SoundStyle("placeholder/Assets/Sounds/Items/Guns/Minigun/MinigunFire")
		{
			Volume = 0.18f,
			PitchVariance = 0.12f,
			MaxInstances = 8
		};

		public override void SetDefaults(Item entity)
		{
			if (IsBulletGun(entity))
			{
				entity.UseSound = GetGunFireSound(entity);
			}
		}

		public override bool Shoot(Item item, Player player, EntitySource_ItemUse_WithAmmo source, Vector2 position, Vector2 velocity, int type, int damage, float knockback)
		{
			if (IsBulletGun(item) && !Main.dedServ)
			{
				SpawnFiringEffects(item, player, source, position, velocity);
			}

			return true;
		}

		public override void UseStyle(Item item, Player player, Rectangle heldItemFrame)
		{
			if (!IsBulletGun(item))
			{
				return;
			}

			GunEffectsPlayer gunEffects = player.GetModPlayer<GunEffectsPlayer>();
			Vector2 shotDirection = gunEffects.LastShotDirection;

			if (item.type == ItemID.Musket)
			{
				ApplyMusketRechamberAnimation(item, player, shotDirection, gunEffects);
			}

			if (gunEffects.WeaponKickTime <= 0 || gunEffects.WeaponKickMaxTime <= 0)
			{
				return;
			}

			float progress = gunEffects.WeaponKickTime / (float)gunEffects.WeaponKickMaxTime;
			float kick = gunEffects.WeaponKickStrength * progress * progress;

			player.itemLocation -= shotDirection * kick;
			player.itemRotation -= MathHelper.ToRadians(2.2f) * progress * player.direction;
		}

		private static bool IsBulletGun(Item item)
		{
			return item.useStyle == ItemUseStyleID.Shoot
				&& item.useAmmo == AmmoID.Bullet
				&& item.damage > 0
				&& item.shoot > ProjectileID.None
				&& !item.channel;
		}

		private static SoundStyle GetGunFireSound(Item item)
		{
			if (item.type == ItemID.Musket)
			{
				return MusketFireSound;
			}

			if (IsShotgun(item))
			{
				return ShotgunFireSound;
			}

			if (IsRapidFireGun(item))
			{
				return MinigunFireSound;
			}

			if (IsRifle(item))
			{
				return AssaultRifleFireSound;
			}

			return HandgunFireSound;
		}

		private static bool IsShotgun(Item item)
		{
			return item.type == ItemID.Boomstick
				|| item.type == ItemID.Shotgun
				|| item.type == ItemID.QuadBarrelShotgun
				|| item.type == ItemID.TacticalShotgun
				|| item.type == ItemID.OnyxBlaster;
		}

		private static bool IsRapidFireGun(Item item)
		{
			return item.type == ItemID.Minishark
				|| item.type == ItemID.Megashark
				|| item.type == ItemID.Gatligator
				|| item.type == ItemID.ChainGun
				|| item.type == ItemID.SDMG
				|| item.useTime <= 8;
		}

		private static bool IsRifle(Item item)
		{
			return item.type == ItemID.PhoenixBlaster
				|| item.type == ItemID.ClockworkAssaultRifle
				|| item.type == ItemID.SniperRifle
				|| item.type == ItemID.VenusMagnum
				|| item.type == ItemID.VortexBeater;
		}

		private static void ApplyMusketRechamberAnimation(Item item, Player player, Vector2 shotDirection, GunEffectsPlayer gunEffects)
		{
			if (player.itemAnimation <= 0 || item.useAnimation <= 0)
			{
				return;
			}

			int elapsedUseTime = item.useAnimation - player.itemAnimation;

			if (gunEffects.MusketCasingPending && elapsedUseTime >= MusketCasingEjectTick)
			{
				SpawnMusketCasing(player.GetSource_ItemUse(item), player);
				gunEffects.MusketCasingPending = false;
			}

			float rechamberProgress = GetWindowProgress(elapsedUseTime, 34f, 56f);

			if (rechamberProgress <= 0f || rechamberProgress >= 1f)
			{
				return;
			}

			float boltProgress = RechamberCurve(rechamberProgress);
			Vector2 handLift = new Vector2(0f, -1f);

			player.itemLocation -= shotDirection * (boltProgress * 0.85f);
			player.itemLocation += handLift * (boltProgress * 1.55f);
			player.itemRotation -= MathHelper.ToRadians(0.25f) * boltProgress * player.direction;

			float armLift = MathHelper.ToRadians(10f) * boltProgress * player.direction;
			float armRotation = shotDirection.ToRotation() - MathHelper.PiOver2 - armLift;
			player.SetCompositeArmFront(true, Player.CompositeArmStretchAmount.Full, armRotation);
		}

		private static float GetWindowProgress(float value, float start, float end)
		{
			return MathHelper.Clamp((value - start) / (end - start), 0f, 1f);
		}

		private static float SmoothProgress(float progress)
		{
			return progress * progress * (3f - 2f * progress);
		}

		private static float RechamberCurve(float progress)
		{
			if (progress <= 0f || progress >= 1f)
			{
				return 0f;
			}

			return (float)System.Math.Sin(progress * System.Math.PI);
		}

		private static void SpawnFiringEffects(Item item, Player player, IEntitySource source, Vector2 position, Vector2 velocity)
		{
			if (velocity.LengthSquared() <= 0.001f)
			{
				return;
			}

			Vector2 shotDirection = Vector2.Normalize(velocity);
			Vector2 muzzlePosition = position;
			float power = MathHelper.Clamp(item.damage / 38f, 0.75f, 2.4f);
			GunEffectsPlayer gunEffects = player.GetModPlayer<GunEffectsPlayer>();

			SpawnSmokeAndSparks(muzzlePosition, shotDirection, power);

			if (item.type == ItemID.Musket)
			{
				gunEffects.ScheduleMusketCasing();
			}
			else
			{
				SpawnCasing(source, player);
			}

			gunEffects.StartMuzzleFlash(power, 6);

			if (player.whoAmI == Main.myPlayer)
			{
				gunEffects.ApplyGunKick(velocity, 3.6f * power, 8);
			}
		}

		private static void SpawnSmokeAndSparks(Vector2 muzzlePosition, Vector2 shotDirection, float power)
		{
			for (int i = 0; i < 7; i++)
			{
				Vector2 velocity = shotDirection.RotatedByRandom(0.34f) * Main.rand.NextFloat(1.3f, 4.1f);
				int dustIndex = Dust.NewDust(muzzlePosition - new Vector2(4f), 8, 8, DustID.Smoke, velocity.X, velocity.Y, 120, default, Main.rand.NextFloat(0.75f, 1.35f));

				Main.dust[dustIndex].noGravity = Main.rand.NextBool(3);
			}

			for (int i = 0; i < 5; i++)
			{
				Vector2 velocity = shotDirection.RotatedByRandom(0.22f) * Main.rand.NextFloat(3.5f, 7.5f) * power;
				int dustIndex = Dust.NewDust(muzzlePosition - new Vector2(3f), 6, 6, DustID.Torch, velocity.X, velocity.Y, 80, default, Main.rand.NextFloat(0.65f, 1.05f));

				Main.dust[dustIndex].noGravity = true;
			}
		}

		private static void SpawnCasing(IEntitySource source, Player player)
		{
			Vector2 casingPosition = player.Center + new Vector2(player.direction > 0 ? -4f : 4f, -10f);
			Vector2 casingVelocity = new Vector2(
				-player.direction * Main.rand.NextFloat(1.2f, 2.5f),
				Main.rand.NextFloat(-2.7f, -1.4f)
			) + player.velocity * 0.35f;

			Projectile.NewProjectile(
				source,
				casingPosition,
				casingVelocity,
				ModContent.ProjectileType<BulletCasingVisual>(),
				0,
				0f,
				player.whoAmI
			);
		}

		private static void SpawnMusketCasing(IEntitySource source, Player player)
		{
			Vector2 casingPosition = player.Center + new Vector2(
				player.direction * Main.rand.NextFloat(-2f, 8f),
				Main.rand.NextFloat(-18f, -10f)
			);
			Vector2 casingVelocity = new Vector2(
				-player.direction * Main.rand.NextFloat(2.4f, 5.8f),
				Main.rand.NextFloat(-6.2f, -3.2f)
			) + player.velocity * 0.35f;

			Projectile.NewProjectile(
				source,
				casingPosition,
				casingVelocity,
				ModContent.ProjectileType<BulletCasingVisual>(),
				0,
				0f,
				player.whoAmI
			);
		}
	}
}
