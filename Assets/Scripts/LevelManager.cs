using Platform1.ProceduralWeapons;
using UnityEngine;
using UnityEngine.SceneManagement;

namespace Platform1
{
	/// <summary>
	/// Manages level state, enemy tracking, player respawning, weapon drops, and level progression.
	/// </summary>
	public class LevelManager : MonoBehaviour
	{
		public static LevelManager Instance { get; private set; }

		[Header("Player")]
		[SerializeField] private Transform playerSpawnPoint;

		[Header("Level Info")]
		[SerializeField] private int totalEnemies = 0;
		[SerializeField] private int enemiesKilled = 0;

		[Header("Procedural Weapons")]
		[SerializeField] private bool dropProceduralWeapons = true;
		[SerializeField] private float weaponDropChance = 0.25f;

		[Header("Level Progression")]
		[SerializeField] private int currentLevelNumber = 1;
		[SerializeField] private bool autoAdvanceToNextLevel = true;

		private PlayerController player;
		private float levelCompleteTimer = 0f;

		public int TotalEnemies => totalEnemies;
		public int EnemiesKilled => enemiesKilled;
		public bool AllEnemiesDead => enemiesKilled >= totalEnemies;
		public int CurrentLevelNumber { get => currentLevelNumber; set => currentLevelNumber = value; }

		private void Awake()
		{
			if (Instance != null && Instance != this)
			{
				Destroy(gameObject);
				return;
			}
			Instance = this;
		}

		private void Start()
		{
			GameObject playerObj = GameObject.FindGameObjectWithTag("Player");
			if (playerObj != null)
			{
				player = playerObj.GetComponent<PlayerController>();
			}

			// Count enemies in the scene
			EnemyAI[] enemies = FindObjectsByType<EnemyAI>(FindObjectsInactive.Include);
			totalEnemies = enemies.Length;

			RespawnPlayer();
		}

		private void Update()
		{
			if (levelCompleteTimer > 0f)
			{
				levelCompleteTimer -= Time.deltaTime;
				if (levelCompleteTimer <= 0f)
				{
					AdvanceToNextLevel();
				}
			}
		}

		public void RespawnPlayer()
		{
			if (player == null) return;

			Vector3 spawnPos = playerSpawnPoint != null ? playerSpawnPoint.position : Vector3.up * 1f;
			player.ResetState(spawnPos);
		}

		public void OnEnemyKilled(EnemyAI enemy)
		{
			enemiesKilled++;

			// Chance to drop a procedural weapon
			if (dropProceduralWeapons && Random.value < weaponDropChance)
			{
				WeaponGenerator.Instance?.SpawnProceduralWeaponDrop(enemy.transform.position + Vector3.up * 0.5f);
			}

			if (AllEnemiesDead)
			{
				Debug.Log($"[LevelManager] Level {currentLevelNumber} complete! All enemies defeated.");
				if (autoAdvanceToNextLevel)
				{
					levelCompleteTimer = 3f;
				}
			}
		}

		public void AdvanceToNextLevel()
		{
			int nextSceneIndex = SceneManager.GetActiveScene().buildIndex + 1;
			if (nextSceneIndex < SceneManager.sceneCountInBuildSettings)
			{
				Debug.Log($"[LevelManager] Advancing to level {currentLevelNumber + 1}");
				SceneManager.LoadScene(nextSceneIndex);
			}
			else
			{
				Debug.Log("[LevelManager] No more levels! Game complete!");
			}
		}

		public void RestartLevel()
		{
			SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex);
		}
	}
}