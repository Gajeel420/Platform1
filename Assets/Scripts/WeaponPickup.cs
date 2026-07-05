using Platform1.ProceduralWeapons;
using UnityEngine;

namespace Platform1
{
	/// <summary>
	/// Allows a weapon to be picked up by the player.
	/// The weapon floats and rotates until collected.
	/// </summary>
	[RequireComponent(typeof(Collider))]
	public class WeaponPickup : MonoBehaviour
	{
		[SerializeField] private float floatHeight = 0.2f;
		[SerializeField] private float rotateSpeed = 90f;
		[SerializeField] private float pickupRange = 1.5f;

		private Weapon weapon;
		private Vector3 startPos;
		private bool pickedUp;

		private void Awake()
		{
			// Ensure the collider is a trigger
			Collider col = GetComponent<Collider>();
			if (col != null) col.isTrigger = true;
			startPos = transform.position;

			// Auto-find weapon if not set via Setup()
			if (weapon == null)
				weapon = GetComponent<Weapon>();
		}

		public void Setup(Weapon w)
		{
			weapon = w;
		}

		private void Update()
		{
			if (pickedUp) return;

			// Float up and down
			float yOffset = Mathf.Sin(Time.time * 2f) * floatHeight;
			transform.position = startPos + Vector3.up * yOffset;

			// Rotate
			transform.Rotate(Vector3.up, rotateSpeed * Time.deltaTime);
		}

		private void OnTriggerEnter(Collider other)
		{
			if (pickedUp) return;
			if (!other.CompareTag("Player")) return;

			PlayerController player = other.GetComponent<PlayerController>();
			if (player == null) return;

			pickedUp = true;

			// Equip the weapon on the player
			player.EquipWeapon(weapon);

			// Disable pickup visuals (light, this component)
			Light light = GetComponent<Light>();
			if (light != null) light.enabled = false;
			enabled = false;

			Debug.Log($"[WeaponPickup] Player picked up {weapon.Definition?.weaponName}");
		}
	}
}