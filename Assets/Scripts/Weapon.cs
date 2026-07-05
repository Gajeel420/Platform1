using Platform1.ProceduralWeapons;
using UnityEngine;

namespace Platform1
{
	/// <summary>
	/// Base weapon class handling ammo, cooldown, muzzle flash, and sound.
	/// Raycast-based firing for retro instant-hit feel.
	/// </summary>
	public class Weapon : MonoBehaviour
	{
		[Header("Weapon Stats")]
		[SerializeField] protected float damage = 25f;
		[SerializeField] protected float fireRate = 0.15f; // seconds between shots
		[SerializeField] protected int magazineSize = 12;
		[SerializeField] protected float reloadTime = 1.5f;
		[SerializeField] protected float range = 100f;
		[SerializeField] protected float spread = 0.5f;
		[SerializeField] protected bool automatic = true;
		[SerializeField] protected int pelletsPerShot = 1; // >1 for shotgun-style

		[Header("Visuals & Audio")]
		[SerializeField] protected Transform muzzlePoint;
		[SerializeField] protected GameObject muzzleFlashPrefab;
		[SerializeField] protected GameObject impactPrefab;
		[SerializeField] protected AudioClip fireSound;
		[SerializeField] protected AudioClip reloadSound;
		[SerializeField] protected AudioClip emptySound;

		[Header("Procedural Data (optional)")]
		[SerializeField] protected WeaponDefinition proceduralDefinition;

		protected int currentAmmo;
		protected float lastFireTime;
		protected bool isReloading;
		protected AudioSource audioSource;

		public int CurrentAmmo => currentAmmo;
		public int MagazineSize => magazineSize;
		public bool IsReloading => isReloading;
		public WeaponDefinition Definition => proceduralDefinition;

		protected virtual void Awake()
		{
			currentAmmo = magazineSize;
			audioSource = GetComponent<AudioSource>();
			if (audioSource == null)
				audioSource = gameObject.AddComponent<AudioSource>();
		}

		public virtual void OnEquip()
		{
			gameObject.SetActive(true);
		}

		public virtual void OnUnequip()
		{
			gameObject.SetActive(false);
		}

		public virtual void TryFire()
		{
			if (isReloading) return;

			if (currentAmmo <= 0)
			{
				if (emptySound != null && Time.time - lastFireTime > 0.3f)
				{
					audioSource.PlayOneShot(emptySound);
					lastFireTime = Time.time;
				}
				return;
			}

			bool fireInput = automatic ? Input.GetButton("Fire1") : Input.GetButtonDown("Fire1");
			if (!fireInput) return;

			if (Time.time - lastFireTime < fireRate) return;

			lastFireTime = Time.time;
			currentAmmo--;

			Fire();

			if (currentAmmo <= 0)
				Reload();
		}

		protected virtual void Fire()
		{
			// Muzzle flash
			if (muzzlePoint != null)
			{
				if (muzzleFlashPrefab != null)
				{
					GameObject flash = Instantiate(muzzleFlashPrefab, muzzlePoint.position, muzzlePoint.rotation);
					Destroy(flash, 0.1f);
				}
				else
				{
					EffectFactory.CreateMuzzleFlash(muzzlePoint.position, muzzlePoint.rotation);
				}
			}

			// Sound
			if (fireSound != null)
				audioSource.PlayOneShot(fireSound);

			// Raycast shots (pellets for shotgun-style)
			for (int i = 0; i < pelletsPerShot; i++)
			{
				Vector3 dir = GetShotDirection();
				if (Physics.Raycast(muzzlePoint != null ? muzzlePoint.position : transform.position, dir, out RaycastHit hit, range))
				{
					OnHit(hit);
				}
			}
		}

		protected virtual Vector3 GetShotDirection()
		{
			Vector3 baseDir = muzzlePoint != null ? muzzlePoint.forward : transform.forward;
			if (spread <= 0f) return baseDir;

			float spreadX = Random.Range(-spread, spread);
			float spreadY = Random.Range(-spread, spread);
			return Quaternion.Euler(spreadX, spreadY, 0f) * baseDir;
		}

		protected virtual void OnHit(RaycastHit hit)
		{
			// Impact effect
			if (impactPrefab != null)
			{
				GameObject impact = Instantiate(impactPrefab, hit.point, Quaternion.LookRotation(hit.normal));
				Destroy(impact, 2f);
			}
			else
			{
				// Use runtime effect if no prefab assigned
				EnemyAI enemy = hit.collider.GetComponent<EnemyAI>();
				if (enemy != null)
					EffectFactory.CreateBloodSplatter(hit.point);
				else
					EffectFactory.CreateImpactEffect(hit.point, hit.normal);
			}

			// Damage
			EnemyAI hitEnemy = hit.collider.GetComponent<EnemyAI>();
			if (hitEnemy != null)
			{
				hitEnemy.TakeDamage(damage, hit.point);
			}
		}

		public virtual void Reload()
		{
			if (isReloading || currentAmmo >= magazineSize) return;
			isReloading = true;
			if (reloadSound != null)
				audioSource.PlayOneShot(reloadSound);
			Invoke(nameof(FinishReload), reloadTime);
		}

		protected virtual void FinishReload()
		{
			currentAmmo = magazineSize;
			isReloading = false;
		}

		/// <summary>
		/// Apply a procedurally generated WeaponDefinition to this weapon.
		/// </summary>
		public virtual void ApplyDefinition(WeaponDefinition def)
		{
			proceduralDefinition = def;
			damage = def.damage;
			fireRate = def.fireRate;
			magazineSize = def.magazineSize;
			range = def.range;
			spread = def.spread;
			automatic = def.automatic;
			pelletsPerShot = def.pelletsPerShot;
			currentAmmo = magazineSize;
		}
	}
}