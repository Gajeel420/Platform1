using Platform1;
using Platform1.ProceduralWeapons;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.AI;
using UnityEngine.SceneManagement;

namespace Platform1.Editor
{
	/// <summary>
	/// Builds 20 levels with increasing difficulty.
	/// Each level has more enemies, larger rooms, and different themes.
	/// Access via menu: Platform1 > Build All 20 Levels
	/// </summary>
	public static class MultiLevelBuilder
	{
		private const string ScenesFolder = "Assets/Scenes";

		[MenuItem("Platform1/Build All 20 Levels", priority = 2)]
		public static void BuildAllLevels()
		{
			System.IO.Directory.CreateDirectory(ScenesFolder);

			// First generate HD textures if they don't exist
			if (!System.IO.File.Exists("Assets/Art/Textures/FloorHD.png"))
			{
				Debug.Log("[MultiLevelBuilder] Generating HD textures first...");
				TextureGenerator.GenerateAllTextures();
			}

			int totalLevels = 20;
			for (int i = 0; i < totalLevels; i++)
			{
				EditorUtility.DisplayProgressBar("Building Levels", $"Building Level {i + 1}/{totalLevels}...", (float)i / totalLevels);
				BuildLevel(i + 1);
			}

			EditorUtility.ClearProgressBar();

			// Update Build Settings to include all scenes
			UpdateBuildSettings();

			Debug.Log($"[MultiLevelBuilder] All {totalLevels} levels built successfully!");
			EditorUtility.DisplayDialog("Levels Built", $"All {totalLevels} levels have been built and saved to:\n{ScenesFolder}/\n\nAll scenes added to Build Settings.", "OK");
		}

		[MenuItem("Platform1/Build Single Level (Selected)", priority = 3)]
		public static void BuildSingleLevel()
		{
			// Generate textures if needed
			if (!System.IO.File.Exists("Assets/Art/Textures/FloorHD.png"))
			{
				TextureGenerator.GenerateAllTextures();
			}

			BuildLevel(1);
		}

		// ---------- Level Definition ----------
		private struct LevelDef
		{
			public string name;
			public int roomCount;
			public int enemyCount;
			public float enemyHealth;
			public float enemyDamage;
			public float enemySpeed;
			public int weaponPickups;
			public float roomSize;
			public float corridorLength;
			public string theme;
			public Color floorTint;
			public Color wallTint;
			public Color ambientColor;
		}

		private static LevelDef GetLevelDefinition(int levelNum)
		{
			// Difficulty scales linearly with some variation
			float difficulty = (levelNum - 1) / 19f; // 0 to 1

			// Theme cycles through different visual styles
			string[] themes = { "Industrial", "Brick", "Tech", "Stone", "Hellish", "Ice", "Desert", "Jungle" };
			string theme = themes[(levelNum - 1) % themes.Length];

			// Color palettes per theme
			Color floorTint, wallTint, ambientColor;
			GetThemeColors(theme, out floorTint, out wallTint, out ambientColor);

			return new LevelDef
			{
				name = $"Level_{levelNum:D2}",
				roomCount = Mathf.Min(3 + levelNum / 3, 8),     // 3 to 8 rooms
				enemyCount = Mathf.Min(3 + levelNum, 25),        // 3 to 23 enemies
				enemyHealth = 40f + difficulty * 80f,             // 40 to 120 HP
				enemyDamage = 8f + difficulty * 22f,              // 8 to 30 damage
				enemySpeed = 3f + difficulty * 2.5f,              // 3 to 5.5 speed
				weaponPickups = Mathf.Max(1, 3 - levelNum / 8),   // 3 to 1 pickups
				roomSize = 10f + difficulty * 8f,                 // 10 to 18 units
				corridorLength = 8f + difficulty * 4f,            // 8 to 12 units
				theme = theme,
				floorTint = floorTint,
				wallTint = wallTint,
				ambientColor = ambientColor,
			};
		}

		private static void GetThemeColors(string theme, out Color floor, out Color wall, out Color ambient)
		{
			switch (theme)
			{
				case "Industrial":
					floor = new Color(0.5f, 0.5f, 0.55f);
					wall = new Color(0.4f, 0.35f, 0.3f);
					ambient = new Color(0.4f, 0.4f, 0.5f);
					break;
				case "Brick":
					floor = new Color(0.45f, 0.35f, 0.3f);
					wall = new Color(0.6f, 0.3f, 0.2f);
					ambient = new Color(0.5f, 0.35f, 0.25f);
					break;
				case "Tech":
					floor = new Color(0.2f, 0.25f, 0.35f);
					wall = new Color(0.15f, 0.2f, 0.3f);
					ambient = new Color(0.2f, 0.3f, 0.5f);
					break;
				case "Stone":
					floor = new Color(0.5f, 0.48f, 0.45f);
					wall = new Color(0.45f, 0.42f, 0.4f);
					ambient = new Color(0.35f, 0.35f, 0.4f);
					break;
				case "Hellish":
					floor = new Color(0.4f, 0.2f, 0.15f);
					wall = new Color(0.5f, 0.15f, 0.1f);
					ambient = new Color(0.5f, 0.2f, 0.1f);
					break;
				case "Ice":
					floor = new Color(0.6f, 0.7f, 0.8f);
					wall = new Color(0.5f, 0.6f, 0.75f);
					ambient = new Color(0.4f, 0.5f, 0.7f);
					break;
				case "Desert":
					floor = new Color(0.7f, 0.6f, 0.4f);
					wall = new Color(0.65f, 0.5f, 0.3f);
					ambient = new Color(0.6f, 0.5f, 0.3f);
					break;
				case "Jungle":
					floor = new Color(0.3f, 0.4f, 0.2f);
					wall = new Color(0.2f, 0.35f, 0.15f);
					ambient = new Color(0.25f, 0.4f, 0.2f);
					break;
				default:
					floor = Color.gray;
					wall = Color.gray;
					ambient = Color.gray;
					break;
			}
		}

		// ---------- Build Single Level ----------
		private static void BuildLevel(int levelNum)
		{
			LevelDef def = GetLevelDefinition(levelNum);
			Scene scene = EditorSceneManager.NewScene(NewSceneSetup.EmptyScene, NewSceneMode.Single);

			Debug.Log($"[MultiLevelBuilder] Building {def.name} ({def.theme}) - {def.roomCount} rooms, {def.enemyCount} enemies");

			// Create HD materials
			Material floorMat = TextureGenerator.CreateHDTextureMaterial("Floor", def.floorTint);
			Material wallMat = TextureGenerator.CreateHDTextureMaterial("Wall", def.wallTint);
			Material ceilingMat = TextureGenerator.CreateHDTextureMaterial("Ceiling", new Color(0.2f, 0.2f, 0.25f));
			Material crateMat = TextureGenerator.CreateHDTextureMaterial("Crate", new Color(0.8f, 0.6f, 0.3f));
			Material pillarMat = TextureGenerator.CreateHDTextureMaterial("Pillar", new Color(0.6f, 0.6f, 0.6f));

			// Build level geometry
			GameObject levelRoot = new GameObject("LevelGeometry");
			Vector3 currentPos = Vector3.zero;
			float roomHeight = 5f;

			for (int r = 0; r < def.roomCount; r++)
			{
				// Room
				float roomW = def.roomSize + (r % 2) * 2f;
				float roomD = def.roomSize + ((r + 1) % 2) * 2f;
				CreateRoom(levelRoot.transform, currentPos, roomW, roomD, roomHeight, floorMat, wallMat, ceilingMat, $"Room_{r}");

				// Add cover in larger rooms
				if (roomW > 12f)
				{
					int crateCount = Mathf.Min(r + 2, 6);
					for (int c = 0; c < crateCount; c++)
					{
						float cx = currentPos.x + Random.Range(-roomW * 0.35f, roomW * 0.35f);
						float cz = currentPos.z + Random.Range(-roomD * 0.35f, roomD * 0.35f);
						CreateCrate(levelRoot.transform, new Vector3(cx, 0.5f, cz), crateMat);
					}

					// Pillars
					CreatePillar(levelRoot.transform, currentPos + new Vector3(-roomW * 0.3f, 0, -roomD * 0.3f), pillarMat);
					CreatePillar(levelRoot.transform, currentPos + new Vector3(roomW * 0.3f, 0, roomD * 0.3f), pillarMat);
				}

				// Corridor to next room (except after last room)
				if (r < def.roomCount - 1)
				{
					Vector3 corridorStart = currentPos + new Vector3(roomW * 0.5f, 0, 0);
					Vector3 corridorEnd = corridorStart + new Vector3(def.corridorLength, 0, 0);
					CreateCorridor(levelRoot.transform, corridorStart, corridorEnd, 3f, roomHeight, floorMat, wallMat, ceilingMat, $"Corridor_{r}");
					currentPos = corridorEnd + new Vector3(def.roomSize * 0.5f, 0, 0);
				}
			}

			// Create player at start
			CreatePlayer(Vector3.zero);

			// Create enemies distributed across rooms
			CreateEnemiesForLevel(def, levelRoot.transform, def.roomCount, def.roomSize, def.corridorLength);

			// Create weapon pickups
			CreateWeaponPickupsForLevel(def, def.roomCount, def.roomSize, def.corridorLength);

			// Create weapon generator system
			CreateWeaponGeneratorSystem();

			// Create level manager with level number
			CreateLevelManager(Vector3.zero, levelNum, def.enemyCount);

			// Create HUD
			CreateHUD();

			// Setup lighting based on theme
			SetupLighting(def);

			// Save scene
			string scenePath = $"{ScenesFolder}/{def.name}.unity";
			EditorSceneManager.SaveScene(scene, scenePath);
			Debug.Log($"[MultiLevelBuilder] Saved: {scenePath}");
		}

		// ---------- Geometry Helpers (reused from LevelBuilder) ----------
		private static void CreateRoom(Transform parent, Vector3 center, float width, float depth, float height,
			Material floorMat, Material wallMat, Material ceilingMat, string name)
		{
			GameObject room = new GameObject(name);
			room.transform.SetParent(parent, false);
			room.transform.position = center;

			GameObject floor = CreateBox("Floor", room.transform, new Vector3(width, 0.1f, depth),
				center + new Vector3(0, -0.05f, 0), floorMat, true);
			floor.isStatic = true;

			GameObject ceiling = CreateBox("Ceiling", room.transform, new Vector3(width, 0.1f, depth),
				center + new Vector3(0, height, 0), ceilingMat, false);
			ceiling.isStatic = true;

			float wt = 0.3f;
			CreateBox("Wall_N", room.transform, new Vector3(width, height, wt),
				center + new Vector3(0, height * 0.5f, depth * 0.5f), wallMat, true).isStatic = true;
			CreateBox("Wall_S", room.transform, new Vector3(width, height, wt),
				center + new Vector3(0, height * 0.5f, -depth * 0.5f), wallMat, true).isStatic = true;
			CreateBox("Wall_E", room.transform, new Vector3(wt, height, depth),
				center + new Vector3(width * 0.5f, height * 0.5f, 0), wallMat, true).isStatic = true;
			CreateBox("Wall_W", room.transform, new Vector3(wt, height, depth),
				center + new Vector3(-width * 0.5f, height * 0.5f, 0), wallMat, true).isStatic = true;
		}

		private static void CreateCorridor(Transform parent, Vector3 start, Vector3 end, float width, float height,
			Material floorMat, Material wallMat, Material ceilingMat, string name)
		{
			GameObject corridor = new GameObject(name);
			corridor.transform.SetParent(parent, false);
			corridor.transform.position = (start + end) * 0.5f;

			Vector3 dir = end - start;
			float length = dir.magnitude;
			Quaternion rot = Quaternion.LookRotation(dir);

			GameObject floor = CreateBox("Floor", corridor.transform, new Vector3(width, 0.1f, length),
				(start + end) * 0.5f + new Vector3(0, -0.05f, 0), floorMat, true, rot);
			floor.isStatic = true;

			GameObject ceiling = CreateBox("Ceiling", corridor.transform, new Vector3(width, 0.1f, length),
				(start + end) * 0.5f + new Vector3(0, height, 0), ceilingMat, false, rot);
			ceiling.isStatic = true;

			float wt = 0.3f;
			CreateBox("Wall_L", corridor.transform, new Vector3(wt, height, length),
				(start + end) * 0.5f + rot * new Vector3(-width * 0.5f, height * 0.5f, 0), wallMat, true, rot).isStatic = true;
			CreateBox("Wall_R", corridor.transform, new Vector3(wt, height, length),
				(start + end) * 0.5f + rot * new Vector3(width * 0.5f, height * 0.5f, 0), wallMat, true, rot).isStatic = true;
		}

		private static void CreateCrate(Transform parent, Vector3 pos, Material mat)
		{
			GameObject crate = CreateBox("Crate", parent, new Vector3(1, 1, 1), pos, mat, true);
			crate.isStatic = true;
		}

		private static void CreatePillar(Transform parent, Vector3 pos, Material mat)
		{
			GameObject pillar = CreateBox("Pillar", parent, new Vector3(0.8f, 5f, 0.8f),
				pos + new Vector3(0, 2.5f, 0), mat, true);
			pillar.isStatic = true;
		}

		private static GameObject CreateBox(string name, Transform parent, Vector3 size, Vector3 pos, Material mat, bool hasCollider, Quaternion rot = default)
		{
			GameObject obj = GameObject.CreatePrimitive(PrimitiveType.Cube);
			obj.name = name;
			obj.transform.SetParent(parent, false);
			obj.transform.localScale = size;
			obj.transform.position = pos;
			if (rot != new Quaternion(0, 0, 0, 0)) obj.transform.rotation = rot;

			Renderer r = obj.GetComponent<Renderer>();
			if (r != null) r.sharedMaterial = mat;

			if (!hasCollider) Object.DestroyImmediate(obj.GetComponent<Collider>());

			return obj;
		}

		// ---------- Player ----------
		private static void CreatePlayer(Vector3 spawnPos)
		{
			GameObject player = new GameObject("Player");
			player.tag = "Player";
			player.transform.position = spawnPos + Vector3.up * 1f;

			CharacterController cc = player.AddComponent<CharacterController>();
			cc.height = 2f;
			cc.radius = 0.4f;
			cc.center = new Vector3(0, 1f, 0);

			PlayerController pc = player.AddComponent<PlayerController>();

			GameObject camObj = new GameObject("MainCamera");
			camObj.tag = "MainCamera";
			camObj.transform.SetParent(player.transform, false);
			camObj.transform.localPosition = new Vector3(0, 1.6f, 0);
			Camera cam = camObj.AddComponent<Camera>();
			cam.fieldOfView = 75f;
			camObj.AddComponent<AudioListener>();

			SerializedObject so = new SerializedObject(pc);
			so.FindProperty("cameraTransform").objectReferenceValue = camObj.transform;
			so.ApplyModifiedProperties();

			// Starting weapon
			GameObject weapon = CreateSimpleWeapon("StartingPistol", camObj.transform);
			so = new SerializedObject(pc);
			so.FindProperty("currentWeapon").objectReferenceValue = weapon.GetComponent<Weapon>();
			so.ApplyModifiedProperties();
		}

		private static GameObject CreateSimpleWeapon(string name, Transform parent)
		{
			GameObject weapon = new GameObject(name);
			weapon.transform.SetParent(parent, false);
			weapon.transform.localPosition = new Vector3(0.3f, -0.3f, 0.5f);

			GameObject body = GameObject.CreatePrimitive(PrimitiveType.Cube);
			body.name = "Body";
			body.transform.SetParent(weapon.transform, false);
			body.transform.localScale = new Vector3(0.08f, 0.08f, 0.25f);
			Object.DestroyImmediate(body.GetComponent<Collider>());
			body.GetComponent<Renderer>().sharedMaterial = new Material(Shader.Find("Standard")) { color = new Color(0.2f, 0.2f, 0.25f) };

			GameObject barrel = GameObject.CreatePrimitive(PrimitiveType.Cylinder);
			barrel.name = "Barrel";
			barrel.transform.SetParent(weapon.transform, false);
			barrel.transform.localScale = new Vector3(0.03f, 0.15f, 0.03f);
			barrel.transform.localPosition = new Vector3(0, 0, 0.2f);
			barrel.transform.localRotation = Quaternion.Euler(90, 0, 0);
			Object.DestroyImmediate(barrel.GetComponent<Collider>());
			barrel.GetComponent<Renderer>().sharedMaterial = new Material(Shader.Find("Standard")) { color = new Color(0.15f, 0.15f, 0.18f) };

			GameObject muzzle = new GameObject("MuzzlePoint");
			muzzle.transform.SetParent(weapon.transform, false);
			muzzle.transform.localPosition = new Vector3(0, 0, 0.35f);

			Weapon weaponComp = weapon.AddComponent<Weapon>();
			SerializedObject so = new SerializedObject(weaponComp);
			so.FindProperty("damage").floatValue = 25f;
			so.FindProperty("fireRate").floatValue = 0.15f;
			so.FindProperty("magazineSize").intValue = 12;
			so.FindProperty("range").floatValue = 100f;
			so.FindProperty("spread").floatValue = 0.5f;
			so.FindProperty("automatic").boolValue = true;
			so.FindProperty("muzzlePoint").objectReferenceValue = muzzle.transform;
			so.ApplyModifiedProperties();

			return weapon;
		}

		// ---------- Enemies ----------
		private static void CreateEnemiesForLevel(LevelDef def, Transform levelRoot, int roomCount, float roomSize, float corridorLen)
		{
			Material enemyMat = new Material(Shader.Find("Standard"));
			enemyMat.color = new Color(0.8f, 0.2f, 0.2f);

			int enemiesPerRoom = def.enemyCount / Mathf.Max(1, roomCount - 1);
			int remaining = def.enemyCount;

			for (int r = 1; r < roomCount && remaining > 0; r++)
			{
				// Calculate room center position
				float roomX = 0;
				for (int i = 0; i < r; i++)
				{
					roomX += (roomSize + (i % 2) * 2f) * 0.5f + corridorLen + roomSize * 0.5f;
				}

				int count = Mathf.Min(enemiesPerRoom, remaining);
				for (int e = 0; e < count; e++)
				{
					float ex = roomX + Random.Range(-roomSize * 0.3f, roomSize * 0.3f);
					float ez = Random.Range(-roomSize * 0.3f, roomSize * 0.3f);
					CreateEnemy($"Enemy_{r}_{e}", new Vector3(ex, 0, ez), enemyMat, def.enemyHealth, def.enemyDamage, def.enemySpeed);
					remaining--;
				}
			}

			// Place any remaining enemies in the last room
			while (remaining > 0)
			{
				float ex = Random.Range(-roomSize * 0.3f, roomSize * 0.3f);
				float ez = Random.Range(-roomSize * 0.3f, roomSize * 0.3f);
				CreateEnemy($"Enemy_extra_{remaining}", new Vector3(ex, 0, ez), enemyMat, def.enemyHealth, def.enemyDamage, def.enemySpeed);
				remaining--;
			}
		}

		private static void CreateEnemy(string name, Vector3 pos, Material mat, float health, float damage, float speed)
		{
			GameObject enemy = new GameObject(name);
			enemy.transform.position = pos + Vector3.up * 0.75f;

			GameObject body = GameObject.CreatePrimitive(PrimitiveType.Capsule);
			body.name = "Body";
			body.transform.SetParent(enemy.transform, false);
			body.transform.localScale = new Vector3(0.8f, 0.75f, 0.8f);
			body.GetComponent<Renderer>().sharedMaterial = mat;

			GameObject head = GameObject.CreatePrimitive(PrimitiveType.Sphere);
			head.name = "Head";
			head.transform.SetParent(enemy.transform, false);
			head.transform.localScale = new Vector3(0.5f, 0.5f, 0.5f);
			head.transform.localPosition = new Vector3(0, 1.1f, 0);
			Object.DestroyImmediate(head.GetComponent<Collider>());
			head.GetComponent<Renderer>().sharedMaterial = new Material(Shader.Find("Standard")) { color = new Color(0.9f, 0.5f, 0.3f) };

			// Eyes
			for (int i = 0; i < 2; i++)
			{
				GameObject eye = GameObject.CreatePrimitive(PrimitiveType.Sphere);
				eye.name = i == 0 ? "Eye_L" : "Eye_R";
				eye.transform.SetParent(head.transform, false);
				eye.transform.localScale = new Vector3(0.15f, 0.15f, 0.15f);
				eye.transform.localPosition = new Vector3(i == 0 ? -0.15f : 0.15f, 0.1f, 0.4f);
				Object.DestroyImmediate(eye.GetComponent<Collider>());
				eye.GetComponent<Renderer>().sharedMaterial = new Material(Shader.Find("Standard")) { color = Color.red };
			}

			NavMeshAgent agent = enemy.AddComponent<NavMeshAgent>();
			agent.height = 1.8f;
			agent.radius = 0.4f;
			agent.speed = speed;
			agent.stoppingDistance = 1.5f;

			EnemyAI ai = enemy.AddComponent<EnemyAI>();
			enemy.AddComponent<AudioSource>();

			SerializedObject so = new SerializedObject(ai);
			so.FindProperty("maxHealth").floatValue = health;
			so.FindProperty("damage").floatValue = damage;
			so.FindProperty("detectRange").floatValue = 15f + speed;
			so.FindProperty("attackRange").floatValue = 2f;
			so.FindProperty("moveSpeed").floatValue = speed;
			so.ApplyModifiedProperties();
		}

		// ---------- Weapon Pickups ----------
		private static void CreateWeaponPickupsForLevel(LevelDef def, int roomCount, float roomSize, float corridorLen)
		{
			for (int i = 0; i < def.weaponPickups; i++)
			{
				// Place in different rooms
				int roomIdx = (i + 1) * Mathf.Max(1, roomCount / (def.weaponPickups + 1));
				float roomX = 0;
				for (int j = 0; j < roomIdx && j < roomCount; j++)
				{
					roomX += (roomSize + (j % 2) * 2f) * 0.5f + corridorLen + roomSize * 0.5f;
				}
				CreateWeaponPickup(new Vector3(roomX, 0.5f, 0));
			}
		}

		private static void CreateWeaponPickup(Vector3 pos)
		{
			GameObject pickup = new GameObject("WeaponPickup");
			pickup.transform.position = pos;

			GameObject body = GameObject.CreatePrimitive(PrimitiveType.Cube);
			body.name = "Body";
			body.transform.SetParent(pickup.transform, false);
			body.transform.localScale = new Vector3(0.3f, 0.3f, 0.8f);
			body.GetComponent<Renderer>().sharedMaterial = new Material(Shader.Find("Standard")) { color = new Color(0.8f, 0.6f, 0.1f) };

			BoxCollider col = pickup.AddComponent<BoxCollider>();
			col.isTrigger = true;
			col.size = new Vector3(1f, 1f, 1.5f);

			Weapon weapon = pickup.AddComponent<Weapon>();
			SerializedObject so = new SerializedObject(weapon);
			so.FindProperty("damage").floatValue = 35f;
			so.FindProperty("fireRate").floatValue = 0.1f;
			so.FindProperty("magazineSize").intValue = 20;
			so.FindProperty("range").floatValue = 120f;
			so.FindProperty("spread").floatValue = 0.3f;
			so.FindProperty("automatic").boolValue = true;
			so.ApplyModifiedProperties();

			WeaponPickup pickupComp = pickup.AddComponent<WeaponPickup>();
			SerializedObject so2 = new SerializedObject(pickupComp);
			so2.FindProperty("floatHeight").floatValue = 0.2f;
			so2.FindProperty("rotateSpeed").floatValue = 90f;
			so2.ApplyModifiedProperties();

			Light light = pickup.AddComponent<Light>();
			light.type = LightType.Point;
			light.range = 3f;
			light.intensity = 1.5f;
			light.color = new Color(1f, 0.8f, 0.2f);
		}

		// ---------- Systems ----------
		private static void CreateWeaponGeneratorSystem()
		{
			GameObject genObj = new GameObject("WeaponGenerator");
			WeaponGenerator gen = genObj.AddComponent<WeaponGenerator>();

			// Load existing database or create new one
			WeaponPartDatabase db = AssetDatabase.LoadAssetAtPath<WeaponPartDatabase>("Assets/ProceduralWeapons/WeaponPartDatabase.asset");
			if (db == null)
			{
				db = ScriptableObject.CreateInstance<WeaponPartDatabase>();
				db.EnsureDefaults();
				System.IO.Directory.CreateDirectory("Assets/ProceduralWeapons");
				AssetDatabase.CreateAsset(db, "Assets/ProceduralWeapons/WeaponPartDatabase.asset");
				AssetDatabase.SaveAssets();
			}

			SerializedObject so = new SerializedObject(gen);
			so.FindProperty("partDatabase").objectReferenceValue = db;
			so.ApplyModifiedProperties();
		}

		private static void CreateLevelManager(Vector3 spawnPos, int levelNum, int enemyCount)
		{
			GameObject lmObj = new GameObject("LevelManager");
			LevelManager lm = lmObj.AddComponent<LevelManager>();

			GameObject spawn = new GameObject("PlayerSpawnPoint");
			spawn.transform.position = spawnPos + Vector3.up * 1f;

			SerializedObject so = new SerializedObject(lm);
			so.FindProperty("playerSpawnPoint").objectReferenceValue = spawn.transform;
			so.ApplyModifiedProperties();

			// Set the level number on the LevelManager
			lm.CurrentLevelNumber = levelNum;
		}

		private static void CreateHUD()
		{
			GameObject hudObj = new GameObject("HUD");
			hudObj.AddComponent<HUDController>();
		}

		// ---------- Lighting ----------
		private static void SetupLighting(LevelDef def)
		{
			RenderSettings.ambientMode = UnityEngine.Rendering.AmbientMode.Flat;
			RenderSettings.ambientLight = def.ambientColor;

			GameObject sunObj = new GameObject("DirectionalLight");
			sunObj.transform.rotation = Quaternion.Euler(50f, -30f, 0f);
			Light sun = sunObj.AddComponent<Light>();
			sun.type = LightType.Directional;
			sun.intensity = 0.8f;
			sun.color = new Color(1f, 0.95f, 0.8f);

			// Point lights - intensity increases with difficulty for "hotter" levels
			float lightIntensity = 0.6f + ((def.theme == "Hellish") ? 0.5f : 0f);
			Color lightColor = def.ambientColor * 2f;
			lightColor.a = 1f;

			for (int i = 0; i < def.roomCount; i++)
			{
				float roomX = 0;
				for (int j = 0; j < i; j++)
				{
					roomX += (def.roomSize + (j % 2) * 2f) * 0.5f + def.corridorLength + def.roomSize * 0.5f;
				}
				CreatePointLight(new Vector3(roomX, 4f, 0), def.roomSize + 4f, lightColor, lightIntensity);
			}
		}

		private static void CreatePointLight(Vector3 pos, float range, Color color, float intensity)
		{
			GameObject lightObj = new GameObject("PointLight");
			lightObj.transform.position = pos;
			Light light = lightObj.AddComponent<Light>();
			light.type = LightType.Point;
			light.range = range;
			light.color = color;
			light.intensity = intensity;
		}

		// ---------- Build Settings ----------
		private static void UpdateBuildSettings()
		{
			// Add all level scenes to Build Settings
			var scenes = new System.Collections.Generic.List<EditorBuildSettingsScene>();
			for (int i = 1; i <= 20; i++)
			{
				string path = $"{ScenesFolder}/Level_{i:D2}.unity";
				if (System.IO.File.Exists(path))
				{
					scenes.Add(new EditorBuildSettingsScene(path, true));
				}
			}
			EditorBuildSettings.scenes = scenes.ToArray();
			Debug.Log($"[MultiLevelBuilder] Added {scenes.Count} scenes to Build Settings.");
		}
	}
}