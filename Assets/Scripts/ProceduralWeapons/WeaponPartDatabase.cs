using System.Collections.Generic;
using UnityEngine;

namespace Platform1.ProceduralWeapons
{
	/// <summary>
	/// Database of modular weapon parts used for procedural generation.
	/// Each part category contains a list of part definitions (prefab + metadata).
	/// </summary>
	[CreateAssetMenu(fileName = "WeaponPartDB", menuName = "Platform1/Weapon Part Database", order = 1)]
	public class WeaponPartDatabase : ScriptableObject
	{
		[Header("Barrels")]
		public List<WeaponPart> barrels = new List<WeaponPart>();

		[Header("Receivers (body)")]
		public List<WeaponPart> receivers = new List<WeaponPart>();

		[Header("Magazines")]
		public List<WeaponPart> magazines = new List<WeaponPart>();

		[Header("Stocks")]
		public List<WeaponPart> stocks = new List<WeaponPart>();

		[Header("Sights")]
		public List<WeaponPart> sights = new List<WeaponPart>();

		[Header("Grips")]
		public List<WeaponPart> grips = new List<WeaponPart>();

		[Header("Muzzle Attachments")]
		public List<WeaponPart> muzzleAttachments = new List<WeaponPart>();

		[Header("Audio Layers")]
		public List<AudioLayer> fireSoundLayers = new List<AudioLayer>();
		public List<AudioLayer> reloadSoundLayers = new List<AudioLayer>();

		[Header("Name Components")]
		public List<string> namePrefixes = new List<string>();
		public List<string> nameCores = new List<string>();
		public List<string> nameSuffixes = new List<string>();

		/// <summary>
		/// Get a random part from a specific category list.
		/// </summary>
		public WeaponPart GetRandomPart(List<WeaponPart> list)
		{
			if (list == null || list.Count == 0) return null;
			return list[Random.Range(0, list.Count)];
		}

		/// <summary>
		/// Get a part by index from a specific category list, clamped to valid range.
		/// </summary>
		public WeaponPart GetPart(List<WeaponPart> list, int index)
		{
			if (list == null || list.Count == 0) return null;
			if (index < 0 || index >= list.Count) return null;
			return list[index];
		}

		/// <summary>
		/// Generate a random weapon name from prefix + core + suffix.
		/// </summary>
		public string GenerateName()
		{
			string prefix = namePrefixes.Count > 0 ? namePrefixes[Random.Range(0, namePrefixes.Count)] : "";
			string core = nameCores.Count > 0 ? nameCores[Random.Range(0, nameCores.Count)] : "Weapon";
			string suffix = nameSuffixes.Count > 0 ? nameSuffixes[Random.Range(0, nameSuffixes.Count)] : "";
			return $"{prefix} {core} {suffix}".Trim();
		}

		/// <summary>
		/// Ensure the database has at least minimal default entries.
		/// Called by the editor when creating or validating the database.
		/// </summary>
		public void EnsureDefaults()
		{
			if (barrels.Count == 0) barrels.Add(new WeaponPart { name = "Default Barrel", statModifiers = new StatModifiers() });
			if (receivers.Count == 0) receivers.Add(new WeaponPart { name = "Default Receiver", statModifiers = new StatModifiers() });
			if (magazines.Count == 0) magazines.Add(new WeaponPart { name = "Default Magazine", statModifiers = new StatModifiers() });
			if (stocks.Count == 0) stocks.Add(new WeaponPart { name = "Default Stock", statModifiers = new StatModifiers() });
			if (sights.Count == 0) sights.Add(new WeaponPart { name = "Default Sight", statModifiers = new StatModifiers() });
			if (grips.Count == 0) grips.Add(new WeaponPart { name = "Default Grip", statModifiers = new StatModifiers() });

			if (namePrefixes.Count == 0) namePrefixes.AddRange(new[] { "Heavy", "Tactical", "Rapid", "Silent", "Brutal", "Quantum", "Plasma", "Void" });
			if (nameCores.Count == 0) nameCores.AddRange(new[] { "Annihilator", "Reaper", "Vindicator", "Thunder", "Fury", "Striker", "Punisher", "Eradicator" });
			if (nameSuffixes.Count == 0) nameSuffixes.AddRange(new[] { "Mk.I", "Mk.II", "Mk.III", "Prime", "X", "Alpha", "Omega" });
		}
	}

	/// <summary>
	/// A single weapon part definition with prefab and stat modifiers.
	/// </summary>
	[System.Serializable]
	public class WeaponPart
	{
		public string name = "Part";
		[Tooltip("The visual prefab for this part")]
		public GameObject prefab;
		[Tooltip("Local position offset when assembled")]
		public Vector3 positionOffset = Vector3.zero;
		[Tooltip("Local rotation offset when assembled")]
		public Vector3 rotationOffset = Vector3.zero;
		[Tooltip("Local scale multiplier")]
		public Vector3 scaleOffset = Vector3.one;
		public StatModifiers statModifiers = new StatModifiers();
	}

	/// <summary>
	/// Stat modifiers applied when a part is used in a weapon.
	/// </summary>
	[System.Serializable]
	public class StatModifiers
	{
		public float damageMultiplier = 1f;
		public float fireRateMultiplier = 1f;
		public float rangeMultiplier = 1f;
		public float spreadMultiplier = 1f;
		public int magazineSizeBonus = 0;
		public float reloadTimeMultiplier = 1f;
		public float critChanceBonus = 0f;
	}

	/// <summary>
	/// An audio layer used for procedural sound generation.
	/// </summary>
	[System.Serializable]
	public class AudioLayer
	{
		public string name = "Layer";
		public AudioClip clip;
		[Range(0f, 1f)] public float volume = 1f;
		[Range(0.5f, 2f)] public float pitchMin = 0.9f;
		[Range(0.5f, 2f)] public float pitchMax = 1.1f;
	}
}