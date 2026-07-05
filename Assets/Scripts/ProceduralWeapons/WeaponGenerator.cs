using System.Collections.Generic;
using UnityEngine;

namespace Platform1.ProceduralWeapons
{
	/// <summary>
	/// Main procedural weapon generation system.
	/// Guarantees 100% unique weapons by checking generated hashes against a history.
	/// Integrates stats generation, visual assembly, audio assembly, and rarity.
	/// </summary>
	public class WeaponGenerator : MonoBehaviour
	{
		public static WeaponGenerator Instance { get; private set; }

		[Header("Database")]
		[SerializeField] private WeaponPartDatabase partDatabase;

		[Header("Generation Settings")]
		[SerializeField] private int maxUniqueRetries = 100;
		[SerializeField] private bool saveToPresets = true;

		[Header("Weapon Prefab")]
		[Tooltip("The base Weapon component to attach to generated weapons")]
		[SerializeField] private Weapon weaponComponentPrefab;

		/// <summary>
		/// History of generated weapon IDs to guarantee uniqueness.
		/// </summary>
		private readonly HashSet<string> _generatedIds = new HashSet<string>();

		/// <summary>
		/// History of generated weapon definitions for debugging/stats.
		/// </summary>
		private readonly List<WeaponDefinition> _generationHistory = new List<WeaponDefinition>();

		public int TotalGenerated => _generationHistory.Count;
		public WeaponPartDatabase Database => partDatabase;

		private void Awake()
		{
			if (Instance != null && Instance != this)
			{
				Destroy(gameObject);
				return;
			}
			Instance = this;
		}

		/// <summary>
		/// Generates a unique WeaponDefinition. Retries until a unique hash is found.
		/// </summary>
		public WeaponDefinition GenerateDefinition()
		{
			if (partDatabase == null)
			{
				Debug.LogError("[WeaponGenerator] No WeaponPartDatabase assigned!");
				return null;
			}

			WeaponDefinition def = ScriptableObject.CreateInstance<WeaponDefinition>();

			for (int attempt = 0; attempt < maxUniqueRetries; attempt++)
			{
				// Roll rarity
				WeaponRarity rarity = WeaponStatsGenerator.RollRarity();
				WeaponRaritySystem.ApplyRarity(def, rarity);

				// Pick random part indices
				def.barrelIndex = Random.Range(0, Mathf.Max(1, partDatabase.barrels.Count));
				def.receiverIndex = Random.Range(0, Mathf.Max(1, partDatabase.receivers.Count));
				def.magazineIndex = Random.Range(0, Mathf.Max(1, partDatabase.magazines.Count));
				def.stockIndex = Random.Range(0, Mathf.Max(1, partDatabase.stocks.Count));
				def.sightIndex = Random.Range(0, Mathf.Max(1, partDatabase.sights.Count));
				def.gripIndex = Random.Range(0, Mathf.Max(1, partDatabase.grips.Count));
				def.muzzleAttachmentIndex = Random.value > 0.5f ? Random.Range(0, Mathf.Max(1, partDatabase.muzzleAttachments.Count)) : -1;

				// Generate name
				def.weaponName = partDatabase.GenerateName();

				// Generate stats
				WeaponStatsGenerator.GenerateStats(def, partDatabase);

				// Compute unique ID
				def.weaponId = def.ComputeHash();

				// Check uniqueness
				if (!_generatedIds.Contains(def.weaponId))
				{
					_generatedIds.Add(def.weaponId);
					_generationHistory.Add(def);

					if (saveToPresets)
						WeaponPresetSystem.SavePreset(def);

					Debug.Log($"[WeaponGenerator] Generated unique weapon: {WeaponRaritySystem.GetRarityDisplayName(def)} (ID: {def.weaponId}) | {def.GetStatsDisplay()}");
					return def;
				}
			}

			// If we couldn't generate a unique weapon after max retries,
			// append a random suffix to force uniqueness
			def.weaponName = partDatabase.GenerateName() + " " + Random.Range(1000, 9999);
			def.weaponId = def.ComputeHash() + Random.Range(0, 99999).ToString("X4");
			_generatedIds.Add(def.weaponId);
			_generationHistory.Add(def);

			Debug.LogWarning($"[WeaponGenerator] Could not generate unique weapon after {maxUniqueRetries} attempts. Forced uniqueness with suffix. ID: {def.weaponId}");
			return def;
		}

		/// <summary>
		/// Generates a complete weapon GameObject with visual model and Weapon component.
		/// </summary>
		public GameObject GenerateWeaponObject(WeaponDefinition def = null)
		{
			if (def == null)
				def = GenerateDefinition();

			if (def == null) return null;

			// Assemble visual model
			GameObject weaponObj = WeaponVisualAssembler.AssembleWeapon(def, partDatabase, def.weaponName);

			// Add Weapon component
			Weapon weapon = weaponObj.AddComponent<Weapon>();
			weapon.ApplyDefinition(def);

			// Add an AudioSource for procedural audio
			AudioSource audioSource = weaponObj.GetComponent<AudioSource>();
			if (audioSource == null)
				audioSource = weaponObj.AddComponent<AudioSource>();

			// Find or create a muzzle point (end of barrel)
			Transform barrel = weaponObj.transform.Find("Barrel");
			if (barrel != null)
			{
				GameObject muzzle = new GameObject("MuzzlePoint");
				muzzle.transform.SetParent(barrel, false);
				muzzle.transform.localPosition = new Vector3(0, 0.3f, 0);
				// Set the muzzle point on the weapon via reflection (since it's protected)
				var muzzleField = typeof(Weapon).GetField("muzzlePoint", System.Reflection.BindingFlags.NonPublic | System.Reflection.BindingFlags.Instance);
				muzzleField?.SetValue(weapon, muzzle.transform);
			}

			return weaponObj;
		}

		/// <summary>
		/// Spawns a procedural weapon as a pickup drop at a given position.
		/// The weapon floats and rotates, and can be picked up by the player.
		/// </summary>
		public void SpawnProceduralWeaponDrop(Vector3 position)
		{
			GameObject weaponObj = GenerateWeaponObject();
			if (weaponObj == null) return;

			weaponObj.transform.position = position;
			weaponObj.transform.localScale *= 1.5f; // Make drops bigger for visibility

			// Add pickup component
			WeaponPickup pickup = weaponObj.AddComponent<WeaponPickup>();
			pickup.Setup(weaponObj.GetComponent<Weapon>());

			// Add a light to make it visible
			Light pickupLight = weaponObj.AddComponent<Light>();
			pickupLight.type = LightType.Point;
			pickupLight.range = 3f;
			pickupLight.intensity = 1.5f;
			WeaponDefinition def = weaponObj.GetComponent<Weapon>()?.Definition;
			if (def != null)
				pickupLight.color = WeaponVisualAssembler.GetRarityColor(def.rarity);

			Debug.Log($"[WeaponGenerator] Spawned weapon drop at {position}");
		}

		/// <summary>
		/// Clears the generation history (useful when starting a new game session).
		/// </summary>
		public void ClearHistory()
		{
			_generatedIds.Clear();
			_generationHistory.Clear();
		}

		/// <summary>
		/// Returns a read-only list of all generated definitions this session.
		/// </summary>
		public IReadOnlyList<WeaponDefinition> GetGenerationHistory()
		{
			return _generationHistory.AsReadOnly();
		}
	}
}