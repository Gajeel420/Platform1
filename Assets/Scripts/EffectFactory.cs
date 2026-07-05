using UnityEngine;

namespace Platform1
{
	/// <summary>
	/// Creates simple particle-based visual effects at runtime without requiring prefabs.
	/// Used for muzzle flashes, impact sparks, and blood splatters.
	/// </summary>
	public static class EffectFactory
	{
		/// <summary>
		/// Creates a quick muzzle flash effect at the given position and rotation.
		/// </summary>
		public static GameObject CreateMuzzleFlash(Vector3 position, Quaternion rotation)
		{
			GameObject flash = new GameObject("MuzzleFlash");
			flash.transform.position = position;
			flash.transform.rotation = rotation;

			// Light flash
			Light light = flash.AddComponent<Light>();
			light.type = LightType.Point;
			light.range = 5f;
			light.intensity = 3f;
			light.color = new Color(1f, 0.8f, 0.3f);

			// Particle system for sparks
			ParticleSystem ps = flash.AddComponent<ParticleSystem>();
			var main = ps.main;
			main.duration = 0.1f;
			main.startLifetime = 0.1f;
			main.startSpeed = 3f;
			main.startSize = 0.1f;
			main.startColor = new Color(1f, 0.7f, 0.2f);
			main.maxParticles = 10;
			main.simulationSpace = ParticleSystemSimulationSpace.World;

			var emission = ps.emission;
			emission.rateOverTime = 0;
			emission.burstCount = 1;
			emission.SetBurst(0, new ParticleSystem.Burst(0f, 10));

			var shape = ps.shape;
			shape.angle = 30f;
			shape.radius = 0.1f;

			ps.Play();
			Object.Destroy(flash, 0.15f);
			return flash;
		}

		/// <summary>
		/// Creates an impact spark effect at the given position (on hitting a surface).
		/// </summary>
		public static GameObject CreateImpactEffect(Vector3 position, Vector3 normal)
		{
			GameObject impact = new GameObject("ImpactEffect");
			impact.transform.position = position;
			impact.transform.rotation = Quaternion.LookRotation(normal);

			// Particle system for sparks
			ParticleSystem ps = impact.AddComponent<ParticleSystem>();
			var main = ps.main;
			main.startLifetime = 0.3f;
			main.startSpeed = 2f;
			main.startSize = 0.05f;
			main.startColor = new Color(1f, 0.5f, 0.1f);
			main.maxParticles = 15;
			main.simulationSpace = ParticleSystemSimulationSpace.World;

			var emission = ps.emission;
			emission.rateOverTime = 0;
			emission.burstCount = 1;
			emission.SetBurst(0, new ParticleSystem.Burst(0f, 15));

			var shape = ps.shape;
			shape.angle = 45f;
			shape.radius = 0.05f;

			ps.Play();
			Object.Destroy(impact, 0.5f);
			return impact;
		}

		/// <summary>
		/// Creates a blood splatter effect (red particles) at the given position.
		/// </summary>
		public static GameObject CreateBloodSplatter(Vector3 position)
		{
			GameObject blood = new GameObject("BloodSplatter");
			blood.transform.position = position;

			// Particle system for blood
			ParticleSystem ps = blood.AddComponent<ParticleSystem>();
			var main = ps.main;
			main.startLifetime = 0.5f;
			main.startSpeed = 3f;
			main.startSize = 0.1f;
			main.startColor = new Color(0.7f, 0.1f, 0.1f);
			main.maxParticles = 20;
			main.simulationSpace = ParticleSystemSimulationSpace.World;
			main.gravityModifier = 0.5f;

			var emission = ps.emission;
			emission.rateOverTime = 0;
			emission.burstCount = 1;
			emission.SetBurst(0, new ParticleSystem.Burst(0f, 20));

			var shape = ps.shape;
			shape.angle = 60f;
			shape.radius = 0.1f;

			ps.Play();
			Object.Destroy(blood, 1f);
			return blood;
		}

		/// <summary>
		/// Creates a death explosion effect for enemies.
		/// </summary>
		public static GameObject CreateDeathEffect(Vector3 position)
		{
			GameObject death = new GameObject("DeathEffect");
			death.transform.position = position;

			// Light flash
			Light light = death.AddComponent<Light>();
			light.type = LightType.Point;
			light.range = 8f;
			light.intensity = 5f;
			light.color = new Color(1f, 0.3f, 0.1f);

			// Particle system for explosion
			ParticleSystem ps = death.AddComponent<ParticleSystem>();
			var main = ps.main;
			main.startLifetime = 0.8f;
			main.startSpeed = 5f;
			main.startSize = 0.2f;
			main.startColor = new Color(1f, 0.3f, 0.1f);
			main.maxParticles = 30;
			main.simulationSpace = ParticleSystemSimulationSpace.World;
			main.gravityModifier = 0.3f;

			var emission = ps.emission;
			emission.rateOverTime = 0;
			emission.burstCount = 1;
			emission.SetBurst(0, new ParticleSystem.Burst(0f, 30));

			var shape = ps.shape;
			shape.angle = 90f;
			shape.radius = 0.2f;

			ps.Play();

			// Fade out the light
			Object.Destroy(light, 0.2f);
			Object.Destroy(death, 1.5f);
			return death;
		}
	}
}