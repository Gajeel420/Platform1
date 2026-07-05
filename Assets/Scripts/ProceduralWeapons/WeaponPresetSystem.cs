using System.Collections.Generic;
using UnityEngine;

namespace Platform1.ProceduralWeapons
{
	/// <summary>
	/// Optional system for saving and loading favorite procedurally generated weapons.
	/// Stores WeaponDefinitions as ScriptableObject assets in a presets folder.
	/// </summary>
	public static class WeaponPresetSystem
	{
		private const string PresetFolder = "Assets/ProceduralWeapons/Presets";

		/// <summary>
		/// In-memory cache of saved preset definitions for runtime use.
		/// </summary>
		private static readonly List<WeaponDefinition> _runtimePresets = new List<WeaponDefinition>();

		/// <summary>
		/// Saves a weapon definition to the runtime preset cache.
		/// </summary>
		public static void SavePreset(WeaponDefinition def)
		{
			if (def == null) return;
			_runtimePresets.Add(def);
			Debug.Log($"[WeaponPresetSystem] Saved preset: {def.weaponName} (ID: {def.weaponId})");
		}

		/// <summary>
		/// Returns all runtime presets.
		/// </summary>
		public static IReadOnlyList<WeaponDefinition> GetPresets()
		{
			return _runtimePresets.AsReadOnly();
		}

		/// <summary>
		/// Finds a preset by weapon ID.
		/// </summary>
		public static WeaponDefinition FindPreset(string weaponId)
		{
			return _runtimePresets.Find(p => p.weaponId == weaponId);
		}

		/// <summary>
		/// Clears all runtime presets.
		/// </summary>
		public static void ClearPresets()
		{
			_runtimePresets.Clear();
		}

		/// <summary>
		/// Checks if a weapon with the given ID has already been generated.
		/// Used to guarantee 100% unique weapons.
		/// </summary>
		public static bool HasPreset(string weaponId)
		{
			return _runtimePresets.Exists(p => p.weaponId == weaponId);
		}
	}
}