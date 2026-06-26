using System.Collections.Generic;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using ReLogic.Content;
using Terraria;
using Terraria.DataStructures;
using Terraria.GameContent;
using Terraria.ModLoader;
using placeholder.Content.Players;

namespace placeholder.Content.DrawLayers
{
	public class GunMuzzleFlashDrawLayer : PlayerDrawLayer
	{
		private const int FrameWidth = 30;
		private const int FrameHeight = 18;
		private static readonly Dictionary<int, Vector2> BarrelEndByItemType = new Dictionary<int, Vector2>();
		private static Asset<Texture2D> muzzleFlashTexture;

		public override Position GetDefaultPosition()
		{
			return new AfterParent(PlayerDrawLayers.HeldItem);
		}

		public override bool GetDefaultVisibility(PlayerDrawSet drawInfo)
		{
			return drawInfo.drawPlayer.GetModPlayer<GunEffectsPlayer>().MuzzleFlashTime > 0;
		}

		protected override void Draw(ref PlayerDrawSet drawInfo)
		{
			Player player = drawInfo.drawPlayer;
			Item item = player.HeldItem;
			GunEffectsPlayer gunEffects = player.GetModPlayer<GunEffectsPlayer>();

			if (item == null || item.IsAir || gunEffects.MuzzleFlashTime <= 0 || gunEffects.MuzzleFlashMaxTime <= 0)
			{
				return;
			}

			Main.instance.LoadItem(item.type);

			Texture2D itemTexture = TextureAssets.Item[item.type].Value;
			int itemDrawDataIndex = drawInfo.DrawDataCache.FindIndex(data => data.texture == itemTexture);

			if (itemDrawDataIndex < 0)
			{
				return;
			}

			muzzleFlashTexture ??= ModContent.Request<Texture2D>("placeholder/Assets/Textures/Effects/Muzzleflash");

			DrawData weaponData = drawInfo.DrawDataCache[itemDrawDataIndex];
			Vector2 barrelEnd = GetBarrelEndPosition(item.type, itemTexture);
			Vector2 fixedOrigin = player.direction > 0
				? weaponData.origin
				: new Vector2(itemTexture.Width - weaponData.origin.X, weaponData.origin.Y);
			Vector2 originOffset = new Vector2(
				(barrelEnd.X - fixedOrigin.X) * player.direction,
				barrelEnd.Y - fixedOrigin.Y
			) * weaponData.scale.X;
			Vector2 muzzlePosition = weaponData.position + originOffset.RotatedBy(weaponData.rotation);
			int style = gunEffects.MuzzleFlashStyle % 3;
			float fade = gunEffects.MuzzleFlashTime / (float)gunEffects.MuzzleFlashMaxTime;
			float progress = 1f - fade;
			int visibleSegments = progress < 0.34f ? 3 : progress < 0.67f ? 2 : 1;
			int insertionIndex = itemDrawDataIndex + 1;

			for (int segment = 0; segment < visibleSegments; segment++)
			{
				Rectangle sourceRectangle = new Rectangle(style * FrameWidth, segment * FrameHeight, FrameWidth, FrameHeight);
				Color color = segment switch
				{
					0 => new Color(255, 125, 45, 220),
					1 => new Color(255, 218, 120, 230),
					_ => new Color(255, 255, 255, 240)
				};
				Vector2 origin = new Vector2(player.direction < 0 ? FrameWidth : 0f, FrameHeight * 0.5f);
				SpriteEffects effects = player.direction < 0 ? SpriteEffects.FlipHorizontally : SpriteEffects.None;
				DrawData flashData = new DrawData(
					muzzleFlashTexture.Value,
					muzzlePosition,
					sourceRectangle,
					color * fade,
					weaponData.rotation,
					origin,
					gunEffects.MuzzleFlashScale * (1f + segment * 0.08f),
					effects,
					0
				);

				drawInfo.DrawDataCache.Insert(insertionIndex++, flashData);
			}

			Lighting.AddLight(muzzlePosition + Main.screenPosition, 0.9f, 0.55f, 0.2f);
		}

		private static Vector2 GetBarrelEndPosition(int itemType, Texture2D texture)
		{
			if (BarrelEndByItemType.TryGetValue(itemType, out Vector2 cachedPosition))
			{
				return cachedPosition;
			}

			Color[] pixels = new Color[texture.Width * texture.Height];
			texture.GetData(pixels);
			Vector2 total = Vector2.Zero;
			int count = 0;

			for (int x = texture.Width - 1; x >= 0; x--)
			{
				count = 0;
				total = Vector2.Zero;

				for (int y = 0; y < texture.Height; y++)
				{
					Color pixel = pixels[x + y * texture.Width];

					if (pixel.A <= 16)
					{
						continue;
					}

					total += new Vector2(x, y);
					count++;
				}

				if (count > 0)
				{
					Vector2 result = total / count;
					BarrelEndByItemType[itemType] = result;
					return result;
				}
			}

			Vector2 fallback = new Vector2(texture.Width, texture.Height * 0.5f);
			BarrelEndByItemType[itemType] = fallback;
			return fallback;
		}
	}
}
