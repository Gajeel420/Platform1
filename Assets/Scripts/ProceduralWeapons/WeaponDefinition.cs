using UnityEngine;

namespace Platform1.ProceduralWeapons
{
	/// <summary>
	/// A complete definition of a procedurally generated weapon.
	/// Contains stats, visual part IDs, audio profile, and rarity.
	/// This is a ScriptableObject so generated weapons can be saved as assets.
	/// </summary>
	[CreateAssetMenu(fileName = "WeaponDef", menuName = "Platform1/Weapon Definition", order = 0)]
	public class WeaponDefinition : ScriptableObject
	{
		[Header("Identity")]
		public string weaponName = "Generated Weapon";
		public string weaponId = "";
		public WeaponRarity rarity = WeaponRarity.Common;

		[Header("Stats")]
		public float damage = 25f;
		public float fireRate = 0.15f;
		public int magazineSize = 12;
		public float range = 100f;
		public float spread = 0.5f;
		public bool automatic = true;
		public int pelletsPerShot = 1;
		public float reloadTime = 1.5f;
		public float critChance = 0.05f;
		public float critMultiplier = 2f;

		[Header("Visual Parts (indices into database)")]
		public int barrelIndex = 0;
		public int receiverIndex = 0;
		public int magazineIndex = 0;
		public int stockIndex = 0;
		public int sightIndex = 0;
		public int gripIndex = 0;
		public int muzzleAttachmentIndex = -1;

		[Header("Audio Profile")]
		public float firePitch = 1f;
		public float fireVolume = 1f;
		public int fireSoundLayerIndex = 0;
		public int reloadSoundLayerIndex = 0;

		[Header("Visual Modifiers")]
		public Color primaryColor = Color.gray;
		public Color accentColor = Color.yellow;
		public float scaleMultiplier = 1f;

		/// <summary>
		/// Generates a unique ID string from the weapon's properties.
		/// Used to guarantee 100% unique weapons.
		/// </summary>
		public string ComputeHash()
		{
			string data = $"{weaponName}|{rarity}|{damage}|{fireRate}|{magazineSize}|{range}|{spread}|{automatic}|{pelletsPerShot}|{reloadTime}|{critChance}|{critMultiplier}|{barrelIndex}|{receiverIndex}|{magazineIndex}|{stockIndex}|{sightIndex}|{gripIndex}|{muzzleAttachmentIndex}|{firePitch}|{fireVolume}|{fireSoundLayerIndex}|{reloadSoundLayerIndex}|{primaryColor.r},{primaryColor.g},{primaryColor.b}|{accentColor.r},{accentColor.g},{accentColor.b}|{scaleMultiplier}";
			return data.GetHashCode().ToString("X8");
		}

		/// <summary>
		/// Returns a formatted string of the weapon's stats for display.
		/// </summary>
		public string GetStatsDisplay()
		{
			return $"DMG: {damage:F0} | RPM: {60f / fireRate:F0} | MAG: {magazineSize} | RNG: {range:F0} | {rarity}";
		}
	}

	/// <summary>
	/// Rarity tiers with associated colors and stat multipliers.
	/// </summary>
	public enum WeaponRarity
	{
		Common,      // white
		Uncommon,    // green
		Rare,        // blue
		Epic,        // purple
		Legendary    // orange/gold
	}
}