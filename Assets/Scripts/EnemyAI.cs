using UnityEngine;

namespace Platform1
{
	/// <summary>
	/// Enemy AI with a simple state machine: Idle → Chase → Attack → Die.
	/// Uses NavMeshAgent for pathfinding.
	/// </summary>
	[RequireComponent(typeof(UnityEngine.AI.NavMeshAgent))]
	public class EnemyAI : MonoBehaviour
	{
		public enum State { Idle, Chase, Attack, Dead }

		[Header("Health")]
		[SerializeField] private float maxHealth = 50f;
		[SerializeField] private float currentHealth;

		[Header("Combat")]
		[SerializeField] private float damage = 10f;
		[SerializeField] private float attackRange = 2f;
		[SerializeField] private float attackCooldown = 1.5f;
		[SerializeField] private float detectRange = 15f;
		[SerializeField] private float detectAngle = 120f;

		[Header("Movement")]
		[SerializeField] private float moveSpeed = 3.5f;

		[Header("Effects")]
		[SerializeField] private GameObject deathEffect;
		[SerializeField] private GameObject hitEffect;
		[SerializeField] private Color hitColor = Color.red;
		[SerializeField] private float hitFlashDuration = 0.1f;

		[Header("Audio")]
		[SerializeField] private AudioClip alertSound;
		[SerializeField] private AudioClip attackSound;
		[SerializeField] private AudioClip deathSound;

		private State currentState = State.Idle;
		private Transform player;
		private PlayerController playerController;
		private UnityEngine.AI.NavMeshAgent agent;
		private AudioSource audioSource;
		private Renderer enemyRenderer;
		private Color originalColor;
		private float lastAttackTime;
		private float hitFlashTimer;

		public State CurrentState => currentState;
		public float CurrentHealth => currentHealth;
		public float MaxHealth => maxHealth;

		private void Awake()
		{
			agent = GetComponent<UnityEngine.AI.NavMeshAgent>();
			audioSource = GetComponent<AudioSource>();
			if (audioSource == null)
				audioSource = gameObject.AddComponent<AudioSource>();
			enemyRenderer = GetComponentInChildren<Renderer>();
			if (enemyRenderer != null)
				originalColor = enemyRenderer.material.color;
			currentHealth = maxHealth;
			agent.speed = moveSpeed;
		}

		private void Start()
		{
			GameObject playerObj = GameObject.FindGameObjectWithTag("Player");
			if (playerObj != null)
			{
				player = playerObj.transform;
				playerController = playerObj.GetComponent<PlayerController>();
			}
		}

		private void Update()
		{
			if (hitFlashTimer > 0f)
			{
				hitFlashTimer -= Time.deltaTime;
				if (hitFlashTimer <= 0f && enemyRenderer != null)
					enemyRenderer.material.color = originalColor;
			}

			if (currentState == State.Dead) return;

			switch (currentState)
			{
				case State.Idle:
					UpdateIdle();
					break;
				case State.Chase:
					UpdateChase();
					break;
				case State.Attack:
					UpdateAttack();
					break;
			}
		}

		private void UpdateIdle()
		{
			if (player == null) return;

			float dist = Vector3.Distance(transform.position, player.position);
			if (dist <= detectRange)
			{
				Vector3 dirToPlayer = (player.position - transform.position).normalized;
				float angle = Vector3.Angle(transform.forward, dirToPlayer);
				if (angle < detectAngle * 0.5f || dist < detectRange * 0.3f)
				{
					ChangeState(State.Chase);
				}
			}
		}

		private void UpdateChase()
		{
			if (player == null) return;

			float dist = Vector3.Distance(transform.position, player.position);
			if (dist <= attackRange)
			{
				ChangeState(State.Attack);
				return;
			}

			if (dist > detectRange * 1.5f)
			{
				ChangeState(State.Idle);
				return;
			}

			agent.isStopped = false;
			agent.SetDestination(player.position);
		}

		private void UpdateAttack()
		{
			if (player == null) return;

			float dist = Vector3.Distance(transform.position, player.position);
			if (dist > attackRange * 1.2f)
			{
				ChangeState(State.Chase);
				return;
			}

			agent.isStopped = true;
			transform.LookAt(new Vector3(player.position.x, transform.position.y, player.position.z));

			if (Time.time - lastAttackTime >= attackCooldown)
			{
				lastAttackTime = Time.time;
				PerformAttack();
			}
		}

		private void PerformAttack()
		{
			if (attackSound != null)
				audioSource.PlayOneShot(attackSound);

			if (playerController != null)
				playerController.TakeDamage(damage);
		}

		private void ChangeState(State newState)
		{
			if (currentState == newState) return;
			currentState = newState;

			switch (newState)
			{
				case State.Chase:
					if (alertSound != null)
						audioSource.PlayOneShot(alertSound);
					agent.isStopped = false;
					break;
				case State.Attack:
					agent.isStopped = true;
					break;
			}
		}

		public void TakeDamage(float dmg, Vector3 hitPoint)
		{
			if (currentState == State.Dead) return;

			currentHealth -= dmg;

			// Hit flash
			if (enemyRenderer != null)
			{
				enemyRenderer.material.color = hitColor;
				hitFlashTimer = hitFlashDuration;
			}

			// Hit effect
			if (hitEffect != null)
			{
				GameObject fx = Instantiate(hitEffect, hitPoint, Quaternion.identity);
				Destroy(fx, 1f);
			}

			// Aggro on damage
			if (currentState == State.Idle)
				ChangeState(State.Chase);

			if (currentHealth <= 0f)
				Die();
		}

		private void Die()
		{
			ChangeState(State.Dead);
			agent.isStopped = true;
			agent.enabled = false;

			if (deathSound != null)
				audioSource.PlayOneShot(deathSound);

			if (deathEffect != null)
			{
				GameObject fx = Instantiate(deathEffect, transform.position, transform.rotation);
				Destroy(fx, 3f);
			}
			else
			{
				EffectFactory.CreateDeathEffect(transform.position);
			}

			// Notify level manager
			LevelManager.Instance?.OnEnemyKilled(this);

			Destroy(gameObject, 0.5f);
		}
	}
}