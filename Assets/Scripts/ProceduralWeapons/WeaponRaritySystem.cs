using UnityEngine;

namespace Platform1.ProceduralWeapons
{
	/// <summary>
	/// Handles rarity assignment and rarity-based visual/audio effects.
	/// </summary>
	public static class WeaponRaritySystem
	{
		/// <summary>
		/// Assigns a rarity to a weapon definition and applies rarity-based visual modifiers.
		/// </summary>
		public static void ApplyRarity(WeaponDefinition def, WeaponRarity rarity)
		{
			def.rarity = rarity;

			// Apply rarity-based color scheme
			Color rarityColor = WeaponVisualAssembler.GetRarityColor(rarity);
			def.primaryColor = Color.Lerp(Color.gray, rarityColor, 0.4f);
			def.accentColor = rarityColor;

			// Legendary weapons get a slight glow effect (scale boost)
			if (rarity == WeaponRarity.Legendary)
			{
				def.scaleMultiplier *= 1.1f;
			}
		}

		/// <summary>
		/// Returns a display name with rarity prefix.
		/// </summary>
		public static string GetRarityDisplayName(WeaponDefinition def)
		{
			return $"[{def.rarity}] {def.weaponName}";
		}

		/// <summary>
		/// Returns the rarity color for HUD/UI display.
		/// </summary>
		public static Color GetRarityColor(WeaponRarity rarity)
		{
			return WeaponVisualAssembler.GetRarityColor(rarity);
		}
	}
}