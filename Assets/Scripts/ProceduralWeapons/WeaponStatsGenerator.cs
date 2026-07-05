using UnityEngine;

namespace Platform1.ProceduralWeapons
{
	/// <summary>
	/// Procedurally generates unique weapon stats based on rarity and part modifiers.
	/// </summary>
	public static class WeaponStatsGenerator
	{
		// Base stat ranges
		private static readonly float[] BaseDamage = { 15f, 40f };
		private static readonly float[] BaseFireRate = { 0.08f, 0.4f };
		private static readonly int[] BaseMagazine = { 6, 30 };
		private static readonly float[] BaseRange = { 60f, 120f };
		private static readonly float[] BaseSpread = { 0.1f, 1.5f };
		private static readonly float[] BaseReload = { 1f, 2.5f };
		private static readonly float[] BaseCritChance = { 0f, 0.1f };

		/// <summary>
		/// Rarity stat multipliers: damage, fireRate (lower=faster), magazine, range, critChance
		/// </summary>
		private static readonly float[][] RarityMultipliers = new float[][]
		{
			new float[] { 1.0f, 1.0f, 1.0f, 1.0f, 1.0f },  // Common
			new float[] { 1.15f, 0.95f, 1.1f, 1.05f, 1.2f },  // Uncommon
			new float[] { 1.3f, 0.9f, 1.2f, 1.1f, 1.5f },  // Rare
			new float[] { 1.5f, 0.85f, 1.35f, 1.2f, 2f },  // Epic
			new float[] { 1.8f, 0.8f, 1.5f, 1.3f, 3f },  // Legendary
		};

		/// <summary>
		/// Rarity drop weights (higher = more common).
		/// </summary>
		private static readonly float[] RarityWeights = { 50f, 25f, 15f, 7f, 3f };

		/// <summary>
		/// Rolls a rarity based on weighted random selection.
		/// </summary>
		public static WeaponRarity RollRarity()
		{
			float total = 0f;
			foreach (float w in RarityWeights) total += w;

			float roll = Random.Range(0f, total);
			float cumulative = 0f;

			for (int i = 0; i < RarityWeights.Length; i++)
			{
				cumulative += RarityWeights[i];
				if (roll <= cumulative)
					return (WeaponRarity)i;
			}

			return WeaponRarity.Common;
		}

		/// <summary>
		/// Generates stats and applies them to a WeaponDefinition.
		/// Also applies stat modifiers from all selected weapon parts.
		/// </summary>
		public static void GenerateStats(WeaponDefinition def, WeaponPartDatabase db)
		{
			int rarityIdx = (int)def.rarity;
			float[] rm = RarityMultipliers[rarityIdx];

			// Base stats with random roll
			float damage = Random.Range(BaseDamage[0], BaseDamage[1]) * rm[0];
			float fireRate = Random.Range(BaseFireRate[0], BaseFireRate[1]) * rm[1];
			int magazine = Mathf.RoundToInt(Random.Range(BaseMagazine[0], BaseMagazine[1]) * rm[2]);
			float range = Random.Range(BaseRange[0], BaseRange[1]) * rm[3];
			float spread = Random.Range(BaseSpread[0], BaseSpread[1]);
			float reloadTime = Random.Range(BaseReload[0], BaseReload[1]);
			float critChance = Random.Range(BaseCritChance[0], BaseCritChance[1]) * rm[4];
			float critMultiplier = Random.Range(1.5f, 3f);

			// Determine weapon archetype
			bool automatic = Random.value > 0.4f;
			int pelletsPerShot = 1;
			if (Random.value < 0.2f) // 20% chance shotgun-style
			{
				pelletsPerShot = Random.Range(4, 8);
				damage *= 0.4f; // per-pellet
				spread *= 2.5f;
				automatic = false;
				magazine = Mathf.Max(2, magazine / 3);
			}

			// Apply part stat modifiers
			WeaponPart barrel = db.GetPart(db.barrels, def.barrelIndex);
			WeaponPart receiver = db.GetPart(db.receivers, def.receiverIndex);
			WeaponPart magazinePart = db.GetPart(db.magazines, def.magazineIndex);
			WeaponPart stock = db.GetPart(db.stocks, def.stockIndex);
			WeaponPart sight = db.GetPart(db.sights, def.sightIndex);
			WeaponPart grip = db.GetPart(db.grips, def.gripIndex);
			WeaponPart muzzle = db.GetPart(db.muzzleAttachments, def.muzzleAttachmentIndex);

			ApplyPartModifier(ref damage, ref fireRate, ref range, ref spread, ref magazine, ref reloadTime, ref critChance, barrel);
			ApplyPartModifier(ref damage, ref fireRate, ref range, ref spread, ref magazine, ref reloadTime, ref critChance, receiver);
			ApplyPartModifier(ref damage, ref fireRate, ref range, ref spread, ref magazine, ref reloadTime, ref critChance, magazinePart);
			ApplyPartModifier(ref damage, ref fireRate, ref range, ref spread, ref magazine, ref reloadTime, ref critChance, stock);
			ApplyPartModifier(ref damage, ref fireRate, ref range, ref spread, ref magazine, ref reloadTime, ref critChance, sight);
			ApplyPartModifier(ref damage, ref fireRate, ref range, ref spread, ref magazine, ref reloadTime, ref critChance, grip);
			ApplyPartModifier(ref damage, ref fireRate, ref range, ref spread, ref magazine, ref reloadTime, ref critChance, muzzle);

			// Clamp to sane values
			def.damage = Mathf.Max(1f, Mathf.Round(damage));
			def.fireRate = Mathf.Max(0.03f, fireRate);
			def.magazineSize = Mathf.Max(1, magazine);
			def.range = Mathf.Max(10f, Mathf.Round(range));
			def.spread = Mathf.Max(0f, spread);
			def.reloadTime = Mathf.Max(0.3f, reloadTime);
			def.critChance = Mathf.Clamp01(critChance);
			def.critMultiplier = critMultiplier;
			def.automatic = automatic;
			def.pelletsPerShot = pelletsPerShot;

			// Audio profile
			def.firePitch = Random.Range(0.8f, 1.3f);
			def.fireVolume = Random.Range(0.7f, 1f);
			def.fireSoundLayerIndex = db.fireSoundLayers.Count > 0 ? Random.Range(0, db.fireSoundLayers.Count) : 0;
			def.reloadSoundLayerIndex = db.reloadSoundLayers.Count > 0 ? Random.Range(0, db.reloadSoundLayers.Count) : 0;

			// Visual modifiers
			def.scaleMultiplier = Random.Range(0.9f, 1.15f);
		}

		private static void ApplyPartModifier(
			ref float damage, ref float fireRate, ref float range, ref float spread,
			ref int magazine, ref float reloadTime, ref float critChance,
			WeaponPart part)
		{
			if (part == null) return;
			var m = part.statModifiers;
			damage *= m.damageMultiplier;
			fireRate *= m.fireRateMultiplier;
			range *= m.rangeMultiplier;
			spread *= m.spreadMultiplier;
			magazine += m.magazineSizeBonus;
			reloadTime *= m.reloadTimeMultiplier;
			critChance += m.critChanceBonus;
		}
	}
}