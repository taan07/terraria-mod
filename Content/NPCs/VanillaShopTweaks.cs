using Terraria.ID;
using Terraria.ModLoader;

namespace placeholder.Content.NPCs
{
	public class VanillaShopTweaks : GlobalNPC
	{
		public override void ModifyShop(NPCShop shop)
		{
			if (shop.NpcType == NPCID.ArmsDealer)
			{
				shop.Add(ItemID.RedRyder);
			}
		}
	}
}
