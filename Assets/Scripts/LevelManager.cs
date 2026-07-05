using Platform1.ProceduralWeapons;
using UnityEngine;
using UnityEngine.SceneManagement;

namespace Platform1
{
	/// <summary>
	/// Manages level state, enemy tracking, player respawning, and weapon drops.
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

		private PlayerController player;

		public int TotalEnemies => totalEnemies;
		public int EnemiesKilled => enemiesKilled;
		public bool AllEnemiesDead => enemiesKilled >= totalEnemies;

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
				Debug.Log("[LevelManager] All enemies defeated! Level complete.");
			}
		}

		public void RestartLevel()
		{
			SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex);
		}
	}
}