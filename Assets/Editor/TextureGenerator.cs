using UnityEditor;
using UnityEngine;

namespace Platform1.Editor
{
	/// <summary>
	/// Generates high-resolution procedural textures for the retro FPS.
	/// Creates albedo (color) and normal maps for floors, walls, ceilings, crates, etc.
	/// Access via menu: Platform1 > Generate HD Textures
	/// </summary>
	public static class TextureGenerator
	{
		private const int TextureSize = 1024;
		private const string TextureFolder = "Assets/Art/Textures";

		[MenuItem("Platform1/Generate HD Textures", priority = 1)]
		public static void GenerateAllTextures()
		{
			Debug.Log("[TextureGenerator] Generating HD textures...");

			System.IO.Directory.CreateDirectory(TextureFolder);

			// Floor textures
			GenerateFloorTexture();
			GenerateWallTexture();
			GenerateCeilingTexture();
			GenerateCrateTexture();
			GeneratePillarTexture();
			GenerateMetalTexture();
			GenerateLavaTexture();
			GenerateTechPanelTexture();

			AssetDatabase.SaveAssets();
			AssetDatabase.Refresh();

			Debug.Log("[TextureGenerator] HD textures generated successfully!");
			EditorUtility.DisplayDialog("Textures Generated", "HD textures have been generated in:\n" + TextureFolder, "OK");
		}

		// ---------- Floor Texture ----------
		private static Texture2D GenerateFloorTexture()
		{
			Texture2D tex = new Texture2D(TextureSize, TextureSize, TextureFormat.RGB24, true);
			Color[] pixels = new Color[TextureSize * TextureSize];

			for (int y = 0; y < TextureSize; y++)
			{
				for (int x = 0; x < TextureSize; x++)
				{
					// Tile pattern with grout lines
					int tileX = x / 128;
					int tileY = y / 128;
					int localX = x % 128;
					int localY = y % 128;

					bool isGrout = localX < 4 || localY < 4 || localX > 124 || localY > 124;

					// Base color varies per tile
					float tileVar = (tileX * 7 + tileY * 13) % 5 / 5f;
					Color baseCol = new Color(0.35f + tileVar * 0.1f, 0.35f + tileVar * 0.08f, 0.4f + tileVar * 0.05f);

					if (isGrout)
					{
						baseCol = new Color(0.15f, 0.15f, 0.18f);
					}

					// Add noise for texture detail
					float noise = Mathf.PerlinNoise(x * 0.05f, y * 0.05f) * 0.1f;
					float fineNoise = Mathf.PerlinNoise(x * 0.3f, y * 0.3f) * 0.05f;

					baseCol.r += noise + fineNoise;
					baseCol.g += noise + fineNoise;
					baseCol.b += noise + fineNoise;

					pixels[y * TextureSize + x] = baseCol;
				}
			}

			tex.SetPixels(pixels);
			tex.Apply();
			tex.filterMode = FilterMode.Trilinear;
			tex.wrapMode = TextureWrapMode.Repeat;

			SaveTexture(tex, "FloorHD.png");
			return tex;
		}

		// ---------- Wall Texture ----------
		private static Texture2D GenerateWallTexture()
		{
			Texture2D tex = new Texture2D(TextureSize, TextureSize, TextureFormat.RGB24, true);
			Color[] pixels = new Color[TextureSize * TextureSize];

			for (int y = 0; y < TextureSize; y++)
			{
				for (int x = 0; x < TextureSize; x++)
				{
					// Brick pattern
					int brickRow = y / 64;
					int brickCol = (x + (brickRow % 2) * 32) / 64;
					int localX = (x + (brickRow % 2) * 32) % 64;
					int localY = y % 64;

					bool isMortar = localX < 3 || localY < 3;

					// Brick color variation
					float brickVar = ((brickCol * 3 + brickRow * 7) % 4) / 4f;
					Color baseCol = new Color(0.5f + brickVar * 0.1f, 0.3f + brickVar * 0.05f, 0.2f + brickVar * 0.03f);

					if (isMortar)
					{
						baseCol = new Color(0.6f, 0.55f, 0.5f);
					}

					// Add surface noise
					float noise = Mathf.PerlinNoise(x * 0.08f, y * 0.08f) * 0.08f;
					float detail = Mathf.PerlinNoise(x * 0.5f, y * 0.5f) * 0.04f;

					baseCol.r += noise + detail;
					baseCol.g += noise + detail;
					baseCol.b += noise + detail;

					pixels[y * TextureSize + x] = baseCol;
				}
			}

			tex.SetPixels(pixels);
			tex.Apply();
			tex.filterMode = FilterMode.Trilinear;
			tex.wrapMode = TextureWrapMode.Repeat;

			SaveTexture(tex, "WallHD.png");
			return tex;
		}

		// ---------- Ceiling Texture ----------
		private static Texture2D GenerateCeilingTexture()
		{
			Texture2D tex = new Texture2D(TextureSize, TextureSize, TextureFormat.RGB24, true);
			Color[] pixels = new Color[TextureSize * TextureSize];

			for (int y = 0; y < TextureSize; y++)
			{
				for (int x = 0; x < TextureSize; x++)
				{
					// Metal panel pattern
					int panelX = x / 256;
					int panelY = y / 256;
					int localX = x % 256;
					int localY = y % 256;

					bool isEdge = localX < 6 || localY < 6 || localX > 250 || localY > 250;

					Color baseCol = new Color(0.2f, 0.2f, 0.25f);

					if (isEdge)
					{
						baseCol = new Color(0.1f, 0.1f, 0.12f);
					}

					// Rivets at corners
					float rivetDist = Mathf.Min(
						Vector2.Distance(new Vector2(localX, localY), new Vector2(16, 16)),
						Vector2.Distance(new Vector2(localX, localY), new Vector2(240, 16)),
						Vector2.Distance(new Vector2(localX, localY), new Vector2(16, 240)),
						Vector2.Distance(new Vector2(localX, localY), new Vector2(240, 240))
					);

					if (rivetDist < 6f)
					{
						baseCol = new Color(0.35f, 0.35f, 0.4f);
					}

					// Noise
					float noise = Mathf.PerlinNoise(x * 0.03f, y * 0.03f) * 0.05f;
					baseCol.r += noise;
					baseCol.g += noise;
					baseCol.b += noise;

					pixels[y * TextureSize + x] = baseCol;
				}
			}

			tex.SetPixels(pixels);
			tex.Apply();
			tex.filterMode = FilterMode.Trilinear;
			tex.wrapMode = TextureWrapMode.Repeat;

			SaveTexture(tex, "CeilingHD.png");
			return tex;
		}

		// ---------- Crate Texture ----------
		private static Texture2D GenerateCrateTexture()
		{
			Texture2D tex = new Texture2D(512, 512, TextureFormat.RGB24, true);
			Color[] pixels = new Color[512 * 512];

			for (int y = 0; y < 512; y++)
			{
				for (int x = 0; x < 512; x++)
				{
					// Wooden crate with planks
					int plank = y / 64;
					int localY = y % 64;
					bool isPlankGap = localY < 3 || localY > 61;

					// Wood color
					float woodVar = Mathf.PerlinNoise(x * 0.02f, y * 0.1f) * 0.15f;
					Color baseCol = new Color(0.55f + woodVar, 0.35f + woodVar * 0.7f, 0.15f + woodVar * 0.3f);

					if (isPlankGap)
					{
						baseCol = new Color(0.2f, 0.12f, 0.05f);
					}

					// Wood grain
					float grain = Mathf.PerlinNoise(x * 0.5f, y * 0.02f) * 0.08f;
					baseCol.r += grain;
					baseCol.g += grain * 0.7f;
					baseCol.b += grain * 0.3f;

					// Border frame
					if (x < 16 || x > 496 || y < 16 || y > 496)
					{
						baseCol = new Color(0.4f, 0.25f, 0.1f);
					}

					// Corner reinforcements
					bool corner = (x < 32 && y < 32) || (x > 480 && y < 32) || (x < 32 && y > 480) || (x > 480 && y > 480);
					if (corner)
					{
						baseCol = new Color(0.3f, 0.3f, 0.3f);
					}

					pixels[y * 512 + x] = baseCol;
				}
			}

			tex.SetPixels(pixels);
			tex.Apply();
			tex.filterMode = FilterMode.Trilinear;
			tex.wrapMode = TextureWrapMode.Repeat;

			SaveTexture(tex, "CrateHD.png");
			return tex;
		}

		// ---------- Pillar Texture ----------
		private static Texture2D GeneratePillarTexture()
		{
			Texture2D tex = new Texture2D(512, 512, TextureFormat.RGB24, true);
			Color[] pixels = new Color[512 * 512];

			for (int y = 0; y < 512; y++)
			{
				for (int x = 0; x < 512; x++)
				{
					// Stone pillar texture
					float noise1 = Mathf.PerlinNoise(x * 0.04f, y * 0.04f);
					float noise2 = Mathf.PerlinNoise(x * 0.15f, y * 0.15f) * 0.3f;
					float noise3 = Mathf.PerlinNoise(x * 0.5f, y * 0.5f) * 0.1f;

					Color baseCol = new Color(0.5f + noise1 * 0.15f, 0.45f + noise1 * 0.12f, 0.4f + noise1 * 0.1f);
					baseCol.r += noise2 + noise3;
					baseCol.g += noise2 + noise3;
					baseCol.b += noise2 + noise3;

					// Cracks
					float crack = Mathf.PerlinNoise(x * 0.02f, y * 0.2f);
					if (crack > 0.7f)
					{
						baseCol *= 0.5f;
					}

					pixels[y * 512 + x] = baseCol;
				}
			}

			tex.SetPixels(pixels);
			tex.Apply();
			tex.filterMode = FilterMode.Trilinear;
			tex.wrapMode = TextureWrapMode.Repeat;

			SaveTexture(tex, "PillarHD.png");
			return tex;
		}

		// ---------- Metal Texture ----------
		private static Texture2D GenerateMetalTexture()
		{
			Texture2D tex = new Texture2D(512, 512, TextureFormat.RGB24, true);
			Color[] pixels = new Color[512 * 512];

			for (int y = 0; y < 512; y++)
			{
				for (int x = 0; x < 512; x++)
				{
					// Brushed metal
					float brush = Mathf.PerlinNoise(x * 0.1f, y * 0.01f) * 0.15f;
					float fine = Mathf.PerlinNoise(x * 0.5f, y * 0.05f) * 0.05f;

					Color baseCol = new Color(0.5f + brush + fine, 0.5f + brush + fine, 0.55f + brush + fine);

					// Scratches
					float scratch = Mathf.PerlinNoise(x * 0.3f, y * 0.005f);
					if (scratch > 0.65f)
					{
						baseCol *= 0.8f;
					}

					pixels[y * 512 + x] = baseCol;
				}
			}

			tex.SetPixels(pixels);
			tex.Apply();
			tex.filterMode = FilterMode.Trilinear;
			tex.wrapMode = TextureWrapMode.Repeat;

			SaveTexture(tex, "MetalHD.png");
			return tex;
		}

		// ---------- Lava/Hazard Texture ----------
		private static Texture2D GenerateLavaTexture()
		{
			Texture2D tex = new Texture2D(512, 512, TextureFormat.RGB24, true);
			Color[] pixels = new Color[512 * 512];

			for (int y = 0; y < 512; y++)
			{
				for (int x = 0; x < 512; x++)
				{
					float noise1 = Mathf.PerlinNoise(x * 0.02f, y * 0.02f);
					float noise2 = Mathf.PerlinNoise(x * 0.08f, y * 0.08f) * 0.5f;
					float heat = noise1 + noise2;

					Color baseCol = new Color(1f, 0.3f + heat * 0.3f, 0.05f);
					if (heat > 0.7f)
					{
						baseCol = new Color(1f, 0.8f, 0.3f);
					}

					pixels[y * 512 + x] = baseCol;
				}
			}

			tex.SetPixels(pixels);
			tex.Apply();
			tex.filterMode = FilterMode.Trilinear;
			tex.wrapMode = TextureWrapMode.Repeat;

			SaveTexture(tex, "LavaHD.png");
			return tex;
		}

		// ---------- Tech Panel Texture ----------
		private static Texture2D GenerateTechPanelTexture()
		{
			Texture2D tex = new Texture2D(512, 512, TextureFormat.RGB24, true);
			Color[] pixels = new Color[512 * 512];

			for (int y = 0; y < 512; y++)
			{
				for (int x = 0; x < 512; x++)
				{
					// High-tech panel with circuit lines
					int panelX = x / 128;
					int panelY = y / 128;
					int localX = x % 128;
					int localY = y % 128;

					bool isEdge = localX < 4 || localY < 4 || localX > 124 || localY > 124;

					Color baseCol = new Color(0.15f, 0.2f, 0.3f);

					if (isEdge)
					{
						baseCol = new Color(0.05f, 0.08f, 0.12f);
					}

					// Glowing circuit lines
					bool circuit = (localX > 20 && localX < 24 && localY > 10 && localY < 118) ||
								   (localY > 60 && localY < 64 && localX > 10 && localX < 118);

					if (circuit)
					{
						baseCol = new Color(0.2f, 0.8f, 1f);
					}

					// Noise
					float noise = Mathf.PerlinNoise(x * 0.1f, y * 0.1f) * 0.03f;
					baseCol.r += noise;
					baseCol.g += noise;
					baseCol.b += noise;

					pixels[y * 512 + x] = baseCol;
				}
			}

			tex.SetPixels(pixels);
			tex.Apply();
			tex.filterMode = FilterMode.Trilinear;
			tex.wrapMode = TextureWrapMode.Repeat;

			SaveTexture(tex, "TechPanelHD.png");
			return tex;
		}

		// ---------- Save Helper ----------
		private static void SaveTexture(Texture2D tex, string filename)
		{
			byte[] bytes = tex.EncodeToPNG();
			string path = System.IO.Path.Combine(TextureFolder, filename);
			System.IO.File.WriteAllBytes(path, bytes);

			AssetDatabase.ImportAsset(path, ImportAssetOptions.ForceUpdate);

			// Configure import settings for HD
			TextureImporter importer = AssetImporter.GetAtPath(path) as TextureImporter;
			if (importer != null)
			{
				importer.maxTextureSize = 2048;
				importer.textureCompression = TextureImporterCompression.CompressedHQ;
				importer.filterMode = FilterMode.Trilinear;
				importer.anisoLevel = 8;
				importer.SaveAndReimport();
			}

			Debug.Log("[TextureGenerator] Saved: " + path);
		}

		/// <summary>
		/// Loads a generated texture by name. Returns null if not found.
		/// </summary>
		public static Texture2D LoadTexture(string name)
		{
			string path = System.IO.Path.Combine(TextureFolder, name + "HD.png");
			return AssetDatabase.LoadAssetAtPath<Texture2D>(path);
		}

		/// <summary>
		/// Creates a material with a generated HD texture.
		/// </summary>
		public static Material CreateHDTextureMaterial(string textureName, Color tint)
		{
			Texture2D tex = LoadTexture(textureName);
			Material mat = new Material(Shader.Find("Standard"));

			if (tex != null)
			{
				mat.SetTexture("_MainTex", tex);
			}

			mat.color = tint;
			mat.SetFloat("_Metallic", 0.1f);
			mat.SetFloat("_Glossiness", 0.2f);

			return mat;
		}
	}
}