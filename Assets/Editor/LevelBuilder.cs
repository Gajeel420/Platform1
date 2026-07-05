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
	/// Editor tool that procedurally builds the test level scene.
	/// Creates rooms, corridors, enemies, weapon pickups, player, HUD, and lighting.
	/// Access via menu: Platform1 > Build Test Level
	/// </summary>
	public static class LevelBuilder
	{
		private const string ScenePath = "Assets/Scenes/TestLevel.unity";

		[MenuItem("Platform1/Build Test Level", priority = 0)]
		public static void BuildTestLevel()
		{
			// Create a new scene
			Scene scene = EditorSceneManager.NewScene(NewSceneSetup.EmptyScene, NewSceneMode.Single);

			Debug.Log("[LevelBuilder] Building test level...");

			// Build the level geometry
			BuildLevelGeometry();

			// Create the player
			CreatePlayer();

			// Create enemies
			CreateEnemies();

			// Create weapon pickups
			CreateWeaponPickups();

			// Create the WeaponGenerator and database
			CreateWeaponGeneratorSystem();

			// Create the LevelManager
			CreateLevelManager();

			// Create the HUD
			CreateHUD();

			// Setup lighting
			SetupLighting();

			// Bake NavMesh
			BakeNavMesh();

			// Save the scene
			System.IO.Directory.CreateDirectory("Assets/Scenes");
			EditorSceneManager.SaveScene(scene, ScenePath);

			Debug.Log("[LevelBuilder] Test level built and saved to " + ScenePath);
			EditorUtility.DisplayDialog("Level Built", "Test level has been built and saved to:\n" + ScenePath + "\n\nPress Play to test!", "OK");
		}

		// ---------- Level Geometry ----------
		private static void BuildLevelGeometry()
		{
			GameObject levelRoot = new GameObject("LevelGeometry");

			// Materials
			Material floorMat = CreateMaterial(new Color(0.4f, 0.4f, 0.45f), 0f);
			Material wallMat = CreateMaterial(new Color(0.5f, 0.35f, 0.25f), 0f);
			Material ceilingMat = CreateMaterial(new Color(0.2f, 0.2f, 0.25f), 0f);
			Material accentMat = CreateMaterial(new Color(0.6f, 0.2f, 0.2f), 0f);

			// Room 1: Starting room (10x10)
			CreateRoom(levelRoot.transform, new Vector3(0, 0, 0), 10f, 10f, 5f, floorMat, wallMat, ceilingMat, "Room1_Start");

			// Corridor 1: connecting Room 1 to Room 2
			CreateCorridor(levelRoot.transform, new Vector3(5, 0, 5), new Vector3(15, 0, 5), 3f, 5f, floorMat, wallMat, ceilingMat, "Corridor1");

			// Room 2: Combat arena (14x14)
			CreateRoom(levelRoot.transform, new Vector3(20, 0, 5), 14f, 14f, 5f, floorMat, wallMat, ceilingMat, "Room2_Arena");

			// Corridor 2: connecting Room 2 to Room 3
			CreateCorridor(levelRoot.transform, new Vector3(27, 0, 12), new Vector3(37, 0, 12), 3f, 5f, floorMat, wallMat, ceilingMat, "Corridor2");

			// Room 3: Final room (10x10)
			CreateRoom(levelRoot.transform, new Vector3(42, 0, 12), 10f, 10f, 5f, floorMat, wallMat, ceilingMat, "Room3_Final");

			// Add some crates/cover in the arena
			CreateCrate(levelRoot.transform, new Vector3(18, 0.5f, 3), accentMat);
			CreateCrate(levelRoot.transform, new Vector3(22, 0.5f, 8), accentMat);
			CreateCrate(levelRoot.transform, new Vector3(18, 0.5f, 9), accentMat);
			CreateCrate(levelRoot.transform, new Vector3(24, 1.5f, 3), accentMat); // stacked
			CreateCrate(levelRoot.transform, new Vector3(24, 0.5f, 3), accentMat);
			CreateCrate(levelRoot.transform, new Vector3(20, 0.5f, 12), accentMat);

			// Add pillars in the arena
			CreatePillar(levelRoot.transform, new Vector3(15, 0, 0), accentMat);
			CreatePillar(levelRoot.transform, new Vector3(25, 0, 10), accentMat);

			Debug.Log("[LevelBuilder] Level geometry created.");
		}

		private static void CreateRoom(Transform parent, Vector3 center, float width, float depth, float height,
			Material floorMat, Material wallMat, Material ceilingMat, string name)
		{
			GameObject room = new GameObject(name);
			room.transform.SetParent(parent, false);
			room.transform.position = center;

			// Floor
			GameObject floor = CreateBox("Floor", room.transform, new Vector3(width, 0.1f, depth),
				center + new Vector3(0, -0.05f, 0), floorMat, true);
			// Make floor static for NavMesh
			floor.isStatic = true;

			// Ceiling
			GameObject ceiling = CreateBox("Ceiling", room.transform, new Vector3(width, 0.1f, depth),
				center + new Vector3(0, height, 0), ceilingMat, false);
			ceiling.isStatic = true;

			// Walls (4 sides)
			float wallThickness = 0.3f;
			// North wall
			CreateBox("Wall_N", room.transform, new Vector3(width, height, wallThickness),
				center + new Vector3(0, height * 0.5f, depth * 0.5f), wallMat, true).isStatic = true;
			// South wall
			CreateBox("Wall_S", room.transform, new Vector3(width, height, wallThickness),
				center + new Vector3(0, height * 0.5f, -depth * 0.5f), wallMat, true).isStatic = true;
			// East wall
			CreateBox("Wall_E", room.transform, new Vector3(wallThickness, height, depth),
				center + new Vector3(width * 0.5f, height * 0.5f, 0), wallMat, true).isStatic = true;
			// West wall
			CreateBox("Wall_W", room.transform, new Vector3(wallThickness, height, depth),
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

			// Floor
			GameObject floor = CreateBox("Floor", corridor.transform, new Vector3(width, 0.1f, length),
				(start + end) * 0.5f + new Vector3(0, -0.05f, 0), floorMat, true, rot);
			floor.isStatic = true;

			// Ceiling
			GameObject ceiling = CreateBox("Ceiling", corridor.transform, new Vector3(width, 0.1f, length),
				(start + end) * 0.5f + new Vector3(0, height, 0), ceilingMat, false, rot);
			ceiling.isStatic = true;

			// Walls
			float wallThickness = 0.3f;
			// Left wall
			CreateBox("Wall_L", corridor.transform, new Vector3(wallThickness, height, length),
				(start + end) * 0.5f + rot * new Vector3(-width * 0.5f, height * 0.5f, 0), wallMat, true, rot).isStatic = true;
			// Right wall
			CreateBox("Wall_R", corridor.transform, new Vector3(wallThickness, height, length),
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
			// Only apply rotation if it's not the default (0,0,0,0) which is invalid
			if (rot != new Quaternion(0, 0, 0, 0)) obj.transform.rotation = rot;

			Renderer r = obj.GetComponent<Renderer>();
			if (r != null) r.sharedMaterial = mat;

			if (!hasCollider)
			{
				Object.DestroyImmediate(obj.GetComponent<Collider>());
			}

			return obj;
		}

		private static Material CreateMaterial(Color color, float metallic)
		{
			Material mat = new Material(Shader.Find("Standard"));
			mat.color = color;
			mat.SetFloat("_Metallic", metallic);
			mat.SetFloat("_Glossiness", 0.3f);
			return mat;
		}

		// ---------- Player ----------
		private static void CreatePlayer()
		{
			GameObject player = new GameObject("Player");
			player.tag = "Player";
			player.transform.position = new Vector3(0, 1f, 0);

			// CharacterController
			CharacterController cc = player.AddComponent<CharacterController>();
			cc.height = 2f;
			cc.radius = 0.4f;
			cc.center = new Vector3(0, 1f, 0);
			cc.slopeLimit = 45f;
			cc.stepOffset = 0.3f;

			// PlayerController script
			PlayerController pc = player.AddComponent<PlayerController>();

			// Camera
			GameObject camObj = new GameObject("MainCamera");
			camObj.tag = "MainCamera";
			camObj.transform.SetParent(player.transform, false);
			camObj.transform.localPosition = new Vector3(0, 1.6f, 0);
			Camera cam = camObj.AddComponent<Camera>();
			cam.fieldOfView = 75f;
			camObj.AddComponent<AudioListener>();

			// Set camera reference on player controller via SerializedObject
			SerializedObject so = new SerializedObject(pc);
			so.FindProperty("cameraTransform").objectReferenceValue = camObj.transform;
			so.ApplyModifiedProperties();

			// Create a starting weapon (simple pistol)
			GameObject startingWeapon = CreateSimpleWeapon("StartingPistol", camObj.transform);
			so = new SerializedObject(pc);
			so.FindProperty("currentWeapon").objectReferenceValue = startingWeapon.GetComponent<Weapon>();
			so.ApplyModifiedProperties();

			Debug.Log("[LevelBuilder] Player created.");
		}

		private static GameObject CreateSimpleWeapon(string name, Transform parent)
		{
			GameObject weapon = new GameObject(name);
			weapon.transform.SetParent(parent, false);
			weapon.transform.localPosition = new Vector3(0.3f, -0.3f, 0.5f);
			weapon.transform.localRotation = Quaternion.identity;

			// Simple gun body
			GameObject body = GameObject.CreatePrimitive(PrimitiveType.Cube);
			body.name = "Body";
			body.transform.SetParent(weapon.transform, false);
			body.transform.localScale = new Vector3(0.08f, 0.08f, 0.25f);
			body.transform.localPosition = Vector3.zero;
			Object.DestroyImmediate(body.GetComponent<Collider>());
			Renderer bodyR = body.GetComponent<Renderer>();
			bodyR.sharedMaterial = CreateMaterial(new Color(0.2f, 0.2f, 0.25f), 0.5f);

			// Barrel
			GameObject barrel = GameObject.CreatePrimitive(PrimitiveType.Cylinder);
			barrel.name = "Barrel";
			barrel.transform.SetParent(weapon.transform, false);
			barrel.transform.localScale = new Vector3(0.03f, 0.15f, 0.03f);
			barrel.transform.localPosition = new Vector3(0, 0, 0.2f);
			barrel.transform.localRotation = Quaternion.Euler(90, 0, 0);
			Object.DestroyImmediate(barrel.GetComponent<Collider>());
			Renderer barrelR = barrel.GetComponent<Renderer>();
			barrelR.sharedMaterial = CreateMaterial(new Color(0.15f, 0.15f, 0.18f), 0.7f);

			// Muzzle point
			GameObject muzzle = new GameObject("MuzzlePoint");
			muzzle.transform.SetParent(weapon.transform, false);
			muzzle.transform.localPosition = new Vector3(0, 0, 0.35f);

			// Weapon component
			Weapon weaponComp = weapon.AddComponent<Weapon>();

			// Set weapon stats via SerializedObject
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
		private static void CreateEnemies()
		{
			// Enemy positions: some in the arena, some in corridors, some in final room
			Vector3[] enemyPositions = new Vector3[]
			{
				new Vector3(18, 0, 3),    // Arena
				new Vector3(22, 0, 8),    // Arena
				new Vector3(20, 0, 12),   // Arena
				new Vector3(25, 0, 10),   // Arena
				new Vector3(15, 0, 0),    // Arena corner
				new Vector3(30, 0, 5),    // Corridor 2 entrance
				new Vector3(42, 0, 12),   // Final room
				new Vector3(46, 0, 15),   // Final room
			};

			Material enemyMat = CreateMaterial(new Color(0.8f, 0.2f, 0.2f), 0f);

			for (int i = 0; i < enemyPositions.Length; i++)
			{
				CreateEnemy($"Enemy_{i}", enemyPositions[i], enemyMat);
			}

			Debug.Log($"[LevelBuilder] Created {enemyPositions.Length} enemies.");
		}

		private static void CreateEnemy(string name, Vector3 pos, Material mat)
		{
			GameObject enemy = new GameObject(name);
			enemy.transform.position = pos + Vector3.up * 0.75f;

			// Body (capsule)
			GameObject body = GameObject.CreatePrimitive(PrimitiveType.Capsule);
			body.name = "Body";
			body.transform.SetParent(enemy.transform, false);
			body.transform.localScale = new Vector3(0.8f, 0.75f, 0.8f);
			body.transform.localPosition = Vector3.zero;
			Renderer r = body.GetComponent<Renderer>();
			r.sharedMaterial = mat;

			// Head (sphere)
			GameObject head = GameObject.CreatePrimitive(PrimitiveType.Sphere);
			head.name = "Head";
			head.transform.SetParent(enemy.transform, false);
			head.transform.localScale = new Vector3(0.5f, 0.5f, 0.5f);
			head.transform.localPosition = new Vector3(0, 1.1f, 0);
			Object.DestroyImmediate(head.GetComponent<Collider>());
			Renderer headR = head.GetComponent<Renderer>();
			headR.sharedMaterial = CreateMaterial(new Color(0.9f, 0.5f, 0.3f), 0f);

			// Eyes (small red spheres)
			GameObject leftEye = GameObject.CreatePrimitive(PrimitiveType.Sphere);
			leftEye.name = "Eye_L";
			leftEye.transform.SetParent(head.transform, false);
			leftEye.transform.localScale = new Vector3(0.15f, 0.15f, 0.15f);
			leftEye.transform.localPosition = new Vector3(-0.15f, 0.1f, 0.4f);
			Object.DestroyImmediate(leftEye.GetComponent<Collider>());
			leftEye.GetComponent<Renderer>().sharedMaterial = CreateMaterial(Color.red, 0f);

			GameObject rightEye = GameObject.CreatePrimitive(PrimitiveType.Sphere);
			rightEye.name = "Eye_R";
			rightEye.transform.SetParent(head.transform, false);
			rightEye.transform.localScale = new Vector3(0.15f, 0.15f, 0.15f);
			rightEye.transform.localPosition = new Vector3(0.15f, 0.1f, 0.4f);
			Object.DestroyImmediate(rightEye.GetComponent<Collider>());
			rightEye.GetComponent<Renderer>().sharedMaterial = CreateMaterial(Color.red, 0f);

			// NavMeshAgent
			NavMeshAgent agent = enemy.AddComponent<NavMeshAgent>();
			agent.height = 1.8f;
			agent.radius = 0.4f;
			agent.speed = 3.5f;
			agent.stoppingDistance = 1.5f;

			// EnemyAI
			EnemyAI ai = enemy.AddComponent<EnemyAI>();

			// AudioSource
			enemy.AddComponent<AudioSource>();

			// Set enemy stats via SerializedObject
			SerializedObject so = new SerializedObject(ai);
			so.FindProperty("maxHealth").floatValue = 50f;
			so.FindProperty("damage").floatValue = 10f;
			so.FindProperty("detectRange").floatValue = 15f;
			so.FindProperty("attackRange").floatValue = 2f;
			so.ApplyModifiedProperties();
		}

		// ---------- Weapon Pickups ----------
		private static void CreateWeaponPickups()
		{
			// Place a few weapon pickups in the level
			Vector3[] pickupPositions = new Vector3[]
			{
				new Vector3(5, 0.5f, 0),     // Room 1
				new Vector3(20, 0.5f, 5),    // Arena center
				new Vector3(42, 0.5f, 12),   // Final room
			};

			foreach (Vector3 pos in pickupPositions)
			{
				CreateWeaponPickup(pos);
			}

			Debug.Log($"[LevelBuilder] Created {pickupPositions.Length} weapon pickups.");
		}

		private static void CreateWeaponPickup(Vector3 pos)
		{
			// Create a simple weapon pickup placeholder
			GameObject pickup = new GameObject("WeaponPickup");
			pickup.transform.position = pos;

			// Simple gun body
			GameObject body = GameObject.CreatePrimitive(PrimitiveType.Cube);
			body.name = "Body";
			body.transform.SetParent(pickup.transform, false);
			body.transform.localScale = new Vector3(0.3f, 0.3f, 0.8f);
			body.transform.localPosition = Vector3.zero;
			Renderer r = body.GetComponent<Renderer>();
			r.sharedMaterial = CreateMaterial(new Color(0.8f, 0.6f, 0.1f), 0.5f);

			// Box collider for pickup
			BoxCollider col = pickup.AddComponent<BoxCollider>();
			col.isTrigger = true;
			col.size = new Vector3(1f, 1f, 1.5f);

			// Weapon component
			Weapon weapon = pickup.AddComponent<Weapon>();
			SerializedObject so = new SerializedObject(weapon);
			so.FindProperty("damage").floatValue = 35f;
			so.FindProperty("fireRate").floatValue = 0.1f;
			so.FindProperty("magazineSize").intValue = 20;
			so.FindProperty("range").floatValue = 120f;
			so.FindProperty("spread").floatValue = 0.3f;
			so.FindProperty("automatic").boolValue = true;
			so.ApplyModifiedProperties();

			// WeaponPickup component
			WeaponPickup pickupComp = pickup.AddComponent<WeaponPickup>();
			SerializedObject so2 = new SerializedObject(pickupComp);
			so2.FindProperty("floatHeight").floatValue = 0.2f;
			so2.FindProperty("rotateSpeed").floatValue = 90f;
			so2.ApplyModifiedProperties();

			// Point light for visibility
			Light light = pickup.AddComponent<Light>();
			light.type = LightType.Point;
			light.range = 3f;
			light.intensity = 1.5f;
			light.color = new Color(1f, 0.8f, 0.2f);
		}

		// ---------- Weapon Generator System ----------
		private static void CreateWeaponGeneratorSystem()
		{
			GameObject genObj = new GameObject("WeaponGenerator");
			WeaponGenerator gen = genObj.AddComponent<WeaponGenerator>();

			// Create the part database
			WeaponPartDatabase db = ScriptableObject.CreateInstance<WeaponPartDatabase>();
			db.EnsureDefaults();

			// Save the database as an asset
			System.IO.Directory.CreateDirectory("Assets/ProceduralWeapons");
			AssetDatabase.CreateAsset(db, "Assets/ProceduralWeapons/WeaponPartDatabase.asset");
			EditorUtility.SetDirty(db);
			AssetDatabase.SaveAssets();

			// Assign database to generator
			SerializedObject so = new SerializedObject(gen);
			so.FindProperty("partDatabase").objectReferenceValue = db;
			so.ApplyModifiedProperties();

			Debug.Log("[LevelBuilder] Weapon generator system created.");
		}

		// ---------- Level Manager ----------
		private static void CreateLevelManager()
		{
			GameObject lmObj = new GameObject("LevelManager");
			LevelManager lm = lmObj.AddComponent<LevelManager>();

			// Create spawn point
			GameObject spawn = new GameObject("PlayerSpawnPoint");
			spawn.transform.position = new Vector3(0, 1f, 0);

			SerializedObject so = new SerializedObject(lm);
			so.FindProperty("playerSpawnPoint").objectReferenceValue = spawn.transform;
			so.ApplyModifiedProperties();

			Debug.Log("[LevelBuilder] Level manager created.");
		}

		// ---------- HUD ----------
		private static void CreateHUD()
		{
			GameObject hudObj = new GameObject("HUD");
			hudObj.AddComponent<HUDController>();
			Debug.Log("[LevelBuilder] HUD created.");
		}

		// ---------- Lighting ----------
		private static void SetupLighting()
		{
			// Ambient light
			RenderSettings.ambientMode = UnityEngine.Rendering.AmbientMode.Flat;
			RenderSettings.ambientLight = new Color(0.4f, 0.4f, 0.5f);

			// Directional light (sun)
			GameObject sunObj = new GameObject("DirectionalLight");
			sunObj.transform.rotation = Quaternion.Euler(50f, -30f, 0f);
			Light sun = sunObj.AddComponent<Light>();
			sun.type = LightType.Directional;
			sun.intensity = 0.8f;
			sun.color = new Color(1f, 0.95f, 0.8f);

			// Point lights in each room
			CreatePointLight(new Vector3(0, 4f, 0), 12f, new Color(1f, 0.9f, 0.7f), 0.8f);
			CreatePointLight(new Vector3(20, 4f, 5), 16f, new Color(1f, 0.85f, 0.6f), 1f);
			CreatePointLight(new Vector3(42, 4f, 12), 12f, new Color(0.8f, 0.9f, 1f), 0.8f);

			Debug.Log("[LevelBuilder] Lighting setup complete.");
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

		// ---------- NavMesh Baking ----------
		private static void BakeNavMesh()
		{
			Debug.Log("[LevelBuilder] NavMesh baking skipped. Please bake manually via: Window > AI > Navigation > Bake tab.");
			// Note: Unity 6 removed the programmatic NavMeshBuilder.BuildNavMesh() API.
			// After building the level, open Window > AI > Navigation and click Bake.
		}
	}
}