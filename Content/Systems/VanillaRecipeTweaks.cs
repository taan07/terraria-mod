using Terraria;
using Terraria.ID;
using Terraria.ModLoader;

namespace placeholder.Content.Systems
{
	public class VanillaRecipeTweaks : ModSystem
	{
		public override void AddRecipes()
		{
			Recipe.Create(ItemID.ManaCrystal)
				.AddIngredient(ItemID.FallenStar, 10)
				.Register();
		}

		public override void PostAddRecipes()
		{
			for (int i = 0; i < Main.recipe.Length; i++)
			{
				Recipe recipe = Main.recipe[i];

				if (recipe.HasResult(ItemID.ManaCrystal) && !UsesTenFallenStars(recipe))
				{
					recipe.DisableRecipe();
				}

				if (recipe.HasResult(ItemID.NightsEdge) || recipe.HasResult(ItemID.ManaFlower))
				{
					recipe.DisableRecipe();
				}
			}
		}

		private static bool UsesTenFallenStars(Recipe recipe)
		{
			foreach (Item ingredient in recipe.requiredItem)
			{
				if (ingredient.type == ItemID.FallenStar && ingredient.stack == 10)
				{
					return true;
				}
			}

			return false;
		}
	}
}
