using UnityEngine;

namespace Platform1.ProceduralWeapons
{
	/// <summary>
	/// Generates unique weapon sound profiles by combining and pitch-shifting audio layers.
	/// </summary>
	public static class WeaponAudioAssembler
	{
		/// <summary>
		/// Plays a procedurally generated fire sound using the weapon's audio profile.
		/// Combines the selected fire sound layer with pitch and volume modifiers.
		/// </summary>
		public static void PlayFireSound(WeaponDefinition def, WeaponPartDatabase db, AudioSource source)
		{
			if (db == null || db.fireSoundLayers == null || db.fireSoundLayers.Count == 0) return;
			if (source == null) return;

			int idx = Mathf.Clamp(def.fireSoundLayerIndex, 0, db.fireSoundLayers.Count - 1);
			AudioLayer layer = db.fireSoundLayers[idx];

			if (layer.clip == null) return;

			source.pitch = def.firePitch * Random.Range(layer.pitchMin, layer.pitchMax);
			source.volume = def.fireVolume * layer.volume;
			source.PlayOneShot(layer.clip);
		}

		/// <summary>
		/// Plays a procedurally generated reload sound.
		/// </summary>
		public static void PlayReloadSound(WeaponDefinition def, WeaponPartDatabase db, AudioSource source)
		{
			if (db == null || db.reloadSoundLayers == null || db.reloadSoundLayers.Count == 0) return;
			if (source == null) return;

			int idx = Mathf.Clamp(def.reloadSoundLayerIndex, 0, db.reloadSoundLayers.Count - 1);
			AudioLayer layer = db.reloadSoundLayers[idx];

			if (layer.clip == null) return;

			source.pitch = Random.Range(layer.pitchMin, layer.pitchMax);
			source.volume = layer.volume;
			source.PlayOneShot(layer.clip);
		}

		/// <summary>
		/// Creates a runtime AudioClip by combining multiple audio layers.
		/// This is a simplified version that picks one layer and modifies pitch at runtime.
		/// A full implementation would mix multiple clips into a new AudioClip.
		/// </summary>
		public static AudioClip GenerateCombinedFireClip(WeaponDefinition def, WeaponPartDatabase db)
		{
			if (db == null || db.fireSoundLayers == null || db.fireSoundLayers.Count == 0) return null;

			int idx = Mathf.Clamp(def.fireSoundLayerIndex, 0, db.fireSoundLayers.Count - 1);
			AudioLayer layer = db.fireSoundLayers[idx];
			return layer.clip;
		}
	}
}