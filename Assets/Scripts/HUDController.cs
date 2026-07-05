using Platform1.ProceduralWeapons;
using UnityEngine;
using UnityEngine.UI;

namespace Platform1
{
	/// <summary>
	/// Retro-style HUD controller. Updates health bar, ammo counter, and weapon info.
	/// Uses Unity UI (uGUI) with programmatically created elements so no prefab is required.
	/// </summary>
	public class HUDController : MonoBehaviour
	{
		[SerializeField] private PlayerController player;

		private Text healthText;
		private Image healthBarFill;
		private Text ammoText;
		private Text weaponNameText;
		private Text enemyCounterText;
		private Canvas canvas;

		private void Awake()
		{
			CreateHUD();
		}

		private void Start()
		{
			if (player == null)
			{
				GameObject playerObj = GameObject.FindGameObjectWithTag("Player");
				if (playerObj != null)
					player = playerObj.GetComponent<PlayerController>();
			}
		}

		private void Update()
		{
			if (player == null) return;

			// Health
			float healthPct = player.CurrentHealth / player.MaxHealth;
			if (healthBarFill != null)
			{
				healthBarFill.fillAmount = healthPct;
				healthBarFill.color = healthPct > 0.5f ? Color.green : healthPct > 0.25f ? Color.yellow : Color.red;
			}
			if (healthText != null)
				healthText.text = $"HP: {Mathf.CeilToInt(player.CurrentHealth)}/{Mathf.CeilToInt(player.MaxHealth)}";

			// Ammo
			Weapon weapon = player.CurrentWeapon;
			if (ammoText != null)
			{
				if (weapon != null)
					ammoText.text = $"AMMO: {weapon.CurrentAmmo}/{weapon.MagazineSize}";
				else
					ammoText.text = "AMMO: --";
			}

			// Weapon name
			if (weaponNameText != null)
			{
				if (weapon != null && weapon.Definition != null)
				{
					Color rarityColor = WeaponVisualAssembler.GetRarityColor(weapon.Definition.rarity);
					weaponNameText.color = rarityColor;
					weaponNameText.text = WeaponRaritySystem.GetRarityDisplayName(weapon.Definition);
				}
				else
				{
					weaponNameText.color = Color.white;
					weaponNameText.text = weapon != null ? weapon.gameObject.name : "No Weapon";
				}
			}

			// Enemy counter + level number
			if (enemyCounterText != null && LevelManager.Instance != null)
			{
				enemyCounterText.text = $"LEVEL {LevelManager.Instance.CurrentLevelNumber} | ENEMIES: {LevelManager.Instance.EnemiesKilled}/{LevelManager.Instance.TotalEnemies}";
			}
		}

		/// <summary>
		/// Creates the HUD UI elements programmatically.
		/// </summary>
		private void CreateHUD()
		{
			// Canvas
			GameObject canvasObj = new GameObject("HUDCanvas");
			canvasObj.transform.SetParent(transform, false);
			canvas = canvasObj.AddComponent<Canvas>();
			canvas.renderMode = RenderMode.ScreenSpaceOverlay;
			canvasObj.AddComponent<CanvasScaler>().uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
			canvasObj.AddComponent<GraphicRaycaster>();

			Font font = Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf");

			// --- Health section (bottom-left) ---
			GameObject healthBarBg = CreateUIObject("HealthBarBg", canvasObj.transform);
			healthBarBg.AddComponent<Image>().color = new Color(0, 0, 0, 0.5f);
			RectTransform healthBarBgRt = healthBarBg.GetComponent<RectTransform>();
			healthBarBgRt.anchorMin = new Vector2(0, 0);
			healthBarBgRt.anchorMax = new Vector2(0, 0);
			healthBarBgRt.pivot = new Vector2(0, 0);
			healthBarBgRt.anchoredPosition = new Vector2(10, 10);
			healthBarBgRt.sizeDelta = new Vector2(200, 30);

			GameObject healthBarFillObj = CreateUIObject("HealthBarFill", healthBarBg.transform);
			healthBarFill = healthBarFillObj.AddComponent<Image>();
			healthBarFill.color = Color.green;
			healthBarFill.raycastTarget = false;
			RectTransform healthFillRt = healthBarFillObj.GetComponent<RectTransform>();
			healthFillRt.anchorMin = new Vector2(0, 0);
			healthFillRt.anchorMax = new Vector2(1, 1);
			healthFillRt.pivot = new Vector2(0, 0.5f);
			healthFillRt.offsetMin = new Vector2(2, 2);
			healthFillRt.offsetMax = new Vector2(-2, -2);
			healthBarFill.type = Image.Type.Filled;
			healthBarFill.fillMethod = Image.FillMethod.Horizontal;

			healthText = CreateText("HealthText", canvasObj.transform, font, 14, TextAnchor.UpperLeft);
			RectTransform healthTextRt = healthText.GetComponent<RectTransform>();
			healthTextRt.anchorMin = new Vector2(0, 0);
			healthTextRt.anchorMax = new Vector2(0, 0);
			healthTextRt.pivot = new Vector2(0, 1);
			healthTextRt.anchoredPosition = new Vector2(10, 45);
			healthTextRt.sizeDelta = new Vector2(200, 20);

			// --- Ammo section (bottom-right) ---
			ammoText = CreateText("AmmoText", canvasObj.transform, font, 22, TextAnchor.UpperRight);
			RectTransform ammoRt = ammoText.GetComponent<RectTransform>();
			ammoRt.anchorMin = new Vector2(1, 0);
			ammoRt.anchorMax = new Vector2(1, 0);
			ammoRt.pivot = new Vector2(1, 0);
			ammoRt.anchoredPosition = new Vector2(-10, 10);
			ammoRt.sizeDelta = new Vector2(200, 30);

			// --- Weapon name (top-center) ---
			weaponNameText = CreateText("WeaponNameText", canvasObj.transform, font, 16, TextAnchor.UpperCenter);
			RectTransform weaponNameRt = weaponNameText.GetComponent<RectTransform>();
			weaponNameRt.anchorMin = new Vector2(0.5f, 1);
			weaponNameRt.anchorMax = new Vector2(0.5f, 1);
			weaponNameRt.pivot = new Vector2(0.5f, 1);
			weaponNameRt.anchoredPosition = new Vector2(0, -10);
			weaponNameRt.sizeDelta = new Vector2(400, 24);

			// --- Enemy counter (top-right) ---
			enemyCounterText = CreateText("EnemyCounterText", canvasObj.transform, font, 14, TextAnchor.UpperRight);
			RectTransform enemyRt = enemyCounterText.GetComponent<RectTransform>();
			enemyRt.anchorMin = new Vector2(1, 1);
			enemyRt.anchorMax = new Vector2(1, 1);
			enemyRt.pivot = new Vector2(1, 1);
			enemyRt.anchoredPosition = new Vector2(-10, -10);
			enemyRt.sizeDelta = new Vector2(200, 20);
		}

		private GameObject CreateUIObject(string name, Transform parent)
		{
			GameObject obj = new GameObject(name, typeof(RectTransform));
			obj.transform.SetParent(parent, false);
			return obj;
		}

		private Text CreateText(string name, Transform parent, Font font, int fontSize, TextAnchor anchor)
		{
			GameObject obj = CreateUIObject(name, parent);
			Text text = obj.AddComponent<Text>();
			text.font = font;
			text.fontSize = fontSize;
			text.alignment = anchor;
			text.color = Color.white;
			text.raycastTarget = false;
			// Add outline for readability
			Outline outline = obj.AddComponent<Outline>();
			outline.effectColor = Color.black;
			outline.effectDistance = new Vector2(1, -1);
			return text;
		}
	}
}