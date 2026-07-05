using UnityEngine;

namespace Platform1
{
	/// <summary>
	/// Classic FPS player controller using CharacterController.
	/// Handles WASD movement, mouse look, jumping, and weapon firing.
	/// </summary>
	[RequireComponent(typeof(CharacterController))]
	public class PlayerController : MonoBehaviour
	{
		[Header("Movement")]
		[SerializeField] private float walkSpeed = 5f;
		[SerializeField] private float runSpeed = 8f;
		[SerializeField] private float jumpHeight = 1.5f;
		[SerializeField] private float gravity = -20f;
		[SerializeField] private float crouchHeight = 1.2f;
		[SerializeField] private float standHeight = 2f;

		[Header("Mouse Look")]
		[SerializeField] private float mouseSensitivity = 2f;
		[SerializeField] private float maxPitch = 85f;

		[Header("References")]
		[SerializeField] private Transform cameraTransform;
		[SerializeField] private Weapon currentWeapon;

		private CharacterController _controller;
		private float _verticalVelocity;
		private float _pitch;
		private float _yaw;
		private float _currentHeight;

		// Public access for HUD / other systems
		public Weapon CurrentWeapon => currentWeapon;
		public float CurrentHealth { get; private set; } = 100f;
		public float MaxHealth { get; private set; } = 100f;

		private void Awake()
		{
			_controller = GetComponent<CharacterController>();
			if (cameraTransform == null && Camera.main != null)
				cameraTransform = Camera.main.transform;
			_currentHeight = standHeight;
			_yaw = transform.eulerAngles.y;
		}

		private void Start()
		{
			// Lock cursor for FPS controls
			Cursor.lockState = CursorLockMode.Locked;
			Cursor.visible = false;
		}

		private void Update()
		{
			HandleMouseLook();
			HandleMovement();
			HandleWeaponInput();
		}

		private void HandleMouseLook()
		{
			float mouseX = Input.GetAxis("Mouse X") * mouseSensitivity;
			float mouseY = Input.GetAxis("Mouse Y") * mouseSensitivity;

			_yaw += mouseX;
			_pitch -= mouseY;
			_pitch = Mathf.Clamp(_pitch, -maxPitch, maxPitch);

			transform.rotation = Quaternion.Euler(0f, _yaw, 0f);
			if (cameraTransform != null)
				cameraTransform.localRotation = Quaternion.Euler(_pitch, 0f, 0f);
		}

		private void HandleMovement()
		{
			bool running = Input.GetKey(KeyCode.LeftShift);
			float speed = running ? runSpeed : walkSpeed;

			float h = Input.GetAxis("Horizontal");
			float v = Input.GetAxis("Vertical");

			Vector3 move = transform.right * h + transform.forward * v;
			move = Vector3.ClampMagnitude(move, 1f) * speed;

			// Crouch
			bool crouching = Input.GetKey(KeyCode.LeftControl);
			float targetHeight = crouching ? crouchHeight : standHeight;
			_currentHeight = Mathf.Lerp(_currentHeight, targetHeight, Time.deltaTime * 10f);
			_controller.height = _currentHeight;
			_controller.center = new Vector3(0f, _currentHeight * 0.5f, 0f);

			// Gravity & jump
			if (_controller.isGrounded && _verticalVelocity < 0f)
				_verticalVelocity = -2f;

			if (Input.GetButtonDown("Jump") && _controller.isGrounded)
				_verticalVelocity = Mathf.Sqrt(jumpHeight * -2f * gravity);

			_verticalVelocity += gravity * Time.deltaTime;

			Vector3 velocity = move + Vector3.up * _verticalVelocity;
			_controller.Move(velocity * Time.deltaTime);
		}

		private void HandleWeaponInput()
		{
			if (currentWeapon == null) return;

			if (Input.GetButton("Fire1"))
				currentWeapon.TryFire();

			if (Input.GetKeyDown(KeyCode.R))
				currentWeapon.Reload();
		}

		public void TakeDamage(float damage)
		{
			CurrentHealth -= damage;
			if (CurrentHealth <= 0f)
			{
				CurrentHealth = 0f;
				Die();
			}
		}

		public void Heal(float amount)
		{
			CurrentHealth = Mathf.Min(MaxHealth, CurrentHealth + amount);
		}

		/// <summary>
		/// Resets health to full and restores the player to the spawn position.
		/// Called by LevelManager on respawn.
		/// </summary>
		public void ResetState(Vector3 spawnPosition)
		{
			CurrentHealth = MaxHealth;
			transform.position = spawnPosition;
			_verticalVelocity = 0f;
		}

		public void EquipWeapon(Weapon newWeapon)
		{
			if (currentWeapon != null)
				currentWeapon.OnUnequip();

			currentWeapon = newWeapon;
			if (currentWeapon != null)
			{
				currentWeapon.OnEquip();
				if (cameraTransform != null)
					currentWeapon.transform.SetParent(cameraTransform, false);
			}
		}

		private void Die()
		{
			// Simple respawn: reload the scene
			LevelManager.Instance?.RespawnPlayer();
		}
	}
}