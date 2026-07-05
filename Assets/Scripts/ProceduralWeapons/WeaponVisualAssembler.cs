using UnityEngine;

namespace Platform1.ProceduralWeapons
{
	/// <summary>
	/// Assembles visual weapon models from modular parts defined in a WeaponDefinition.
	/// Creates a GameObject hierarchy by instantiating part prefabs at their offsets.
	/// </summary>
	public static class WeaponVisualAssembler
	{
		/// <summary>
		/// Assembles a complete weapon model from a definition and database.
		/// Returns the root GameObject of the assembled weapon.
		/// </summary>
		public static GameObject AssembleWeapon(WeaponDefinition def, WeaponPartDatabase db, string name = null)
		{
			GameObject root = new GameObject(name ?? def.weaponName);
			root.transform.localScale = Vector3.one * def.scaleMultiplier;

			// Assemble each part category
			AssemblePart(db.GetPart(db.receivers, def.receiverIndex), root.transform, "Receiver", def.primaryColor);
			AssemblePart(db.GetPart(db.barrels, def.barrelIndex), root.transform, "Barrel", def.primaryColor);
			AssemblePart(db.GetPart(db.magazines, def.magazineIndex), root.transform, "Magazine", def.accentColor);
			AssemblePart(db.GetPart(db.stocks, def.stockIndex), root.transform, "Stock", def.primaryColor);
			AssemblePart(db.GetPart(db.sights, def.sightIndex), root.transform, "Sight", def.accentColor);
			AssemblePart(db.GetPart(db.grips, def.gripIndex), root.transform, "Grip", def.primaryColor);
			AssemblePart(db.GetPart(db.muzzleAttachments, def.muzzleAttachmentIndex), root.transform, "MuzzleAttachment", def.accentColor);

			return root;
		}

		/// <summary>
		/// Instantiates a single part prefab as a child of the root, applying offsets and color.
		/// If the part has no prefab, creates a primitive placeholder.
		/// </summary>
		private static void AssemblePart(WeaponPart part, Transform parent, string childName, Color color)
		{
			if (part == null) return;

			GameObject partObj;

			if (part.prefab != null)
			{
				partObj = Object.Instantiate(part.prefab, parent);
			}
			else
			{
				// Create a primitive placeholder for parts without prefabs
				partObj = CreatePrimitivePart(childName, color);
				partObj.transform.SetParent(parent, false);
			}

			partObj.name = childName;
			partObj.transform.localPosition = part.positionOffset;
			partObj.transform.localRotation = Quaternion.Euler(part.rotationOffset);
			partObj.transform.localScale = part.scaleOffset;

			// Apply color to renderers
			ApplyColorToRenderers(partObj, color);
		}

		/// <summary>
		/// Creates a simple primitive-based placeholder for a weapon part.
		/// </summary>
		private static GameObject CreatePrimitivePart(string partName, Color color)
		{
			PrimitiveType type = PrimitiveType.Cube;
			Vector3 scale = Vector3.one;

			switch (partName)
			{
				case "Barrel":
					type = PrimitiveType.Cylinder;
					scale = new Vector3(0.05f, 0.3f, 0.05f);
					break;
				case "Receiver":
					type = PrimitiveType.Cube;
					scale = new Vector3(0.12f, 0.1f, 0.25f);
					break;
				case "Magazine":
					type = PrimitiveType.Cube;
					scale = new Vector3(0.06f, 0.12f, 0.08f);
					break;
				case "Stock":
					type = PrimitiveType.Cube;
					scale = new Vector3(0.08f, 0.06f, 0.2f);
					break;
				case "Sight":
					type = PrimitiveType.Cube;
					scale = new Vector3(0.04f, 0.03f, 0.06f);
					break;
				case "Grip":
					type = PrimitiveType.Cube;
					scale = new Vector3(0.05f, 0.1f, 0.05f);
					break;
				case "MuzzleAttachment":
					type = PrimitiveType.Cylinder;
					scale = new Vector3(0.06f, 0.05f, 0.06f);
					break;
			}

			GameObject obj = GameObject.CreatePrimitive(type);
			obj.transform.localScale = scale;

			// Remove the default collider (weapons don't need physics colliders)
			Object.Destroy(obj.GetComponent<Collider>());

			return obj;
		}

		/// <summary>
		/// Applies a color to all renderers in a GameObject hierarchy.
		/// </summary>
		private static void ApplyColorToRenderers(GameObject obj, Color color)
		{
			Renderer[] renderers = obj.GetComponentsInChildren<Renderer>();
			foreach (Renderer r in renderers)
			{
				// Clone the material to avoid modifying shared assets
				r.material = new Material(r.material) { color = color };
			}
		}

		/// <summary>
		/// Returns the rarity color for a given rarity tier.
		/// </summary>
		public static Color GetRarityColor(WeaponRarity rarity)
		{
			return rarity switch
			{
				WeaponRarity.Common => new Color(0.8f, 0.8f, 0.8f),      // white-gray
				WeaponRarity.Uncommon => new Color(0.3f, 0.8f, 0.3f),    // green
				WeaponRarity.Rare => new Color(0.3f, 0.5f, 1f),          // blue
				WeaponRarity.Epic => new Color(0.7f, 0.3f, 1f),          // purple
				WeaponRarity.Legendary => new Color(1f, 0.6f, 0.1f),     // orange-gold
				_ => Color.white
			};
		}
	}
}