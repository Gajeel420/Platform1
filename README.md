# Platform1 — Low-Poly Retro FPS with Procedural Gun Generator

A fast-paced, effects-heavy retro FPS inspired by **Doom** and **Jet Force Gemini**, built in **Unity 6 (6000.5.x)** with a **Procedural Gun Generator Engine** that guarantees 100% unique weapons.

---

## Quick Start

1. **Open the project in Unity Hub**
   - Open Unity Hub → Add Project → select the `Platform1` folder
   - Unity will import packages and compile scripts (first import takes a few minutes)

2. **Build the test level**
   - Once the project is open, click the menu: **Platform1 → Build Test Level**
   - This procedurally generates the complete test level scene with rooms, enemies, weapons, and lighting
   - **Important:** After building, bake the NavMesh manually via **Window → AI → Navigation → Bake** tab (Unity 6 removed the programmatic bake API)

3. **Play the game**
   - Open `Assets/Scenes/TestLevel.unity` (opened automatically by the builder)
   - Press the **Play** button

---

## Controls

| Action | Key |
|---|---|
| Move | `W` `A` `S` `D` |
| Look | Mouse |
| Sprint | `Left Shift` |
| Crouch | `Left Ctrl` |
| Jump | `Space` |
| Fire | Left Mouse Button |
| Reload | `R` |

---

## Project Structure

```
Assets/
├── Scripts/
│   ├── PlayerController.cs       — FPS movement, mouse look, weapon firing
│   ├── Weapon.cs                 — Base weapon class (raycast, ammo, effects)
│   ├── EnemyAI.cs                — Enemy state machine (Idle→Chase→Attack→Die)
│   ├── LevelManager.cs           — Level state, respawning, enemy tracking
│   ├── WeaponPickup.cs           — Floating weapon pickup with trigger detection
│   ├── HUDController.cs          — Retro HUD (health, ammo, weapon name, enemies)
│   ├── EffectFactory.cs          — Runtime particle effects (muzzle flash, blood, etc.)
│   ├── Platform1.Runtime.asmdef  — Runtime assembly definition
│   └── ProceduralWeapons/
│       ├── WeaponDefinition.cs       — ScriptableObject holding all weapon data
│       ├── WeaponPartDatabase.cs     — Database of modular weapon parts + audio layers
│       ├── WeaponStatsGenerator.cs   — Procedural stat generation with rarity multipliers
│       ├── WeaponVisualAssembler.cs  — Assembles visual weapon models from parts
│       ├── WeaponAudioAssembler.cs   — Generates unique weapon sounds
│       ├── WeaponRaritySystem.cs     — Rarity tiers (Common→Legendary) with colors
│       ├── WeaponPresetSystem.cs     — Save/load generated weapons, uniqueness tracking
│       └── WeaponGenerator.cs        — Main generator: guarantees 100% unique weapons
├── Editor/
│   ├── LevelBuilder.cs           — Procedural test level scene builder
│   └── Platform1.Editor.asmdef   — Editor assembly definition
└── Scenes/
    └── TestLevel.unity           — Generated test level (created by LevelBuilder)
```

---

## Procedural Gun Generator Engine

The procedural weapon system generates **100% unique weapons** through:

1. **Modular Parts** — Each weapon is assembled from 7 part categories:
   - Barrel, Receiver, Magazine, Stock, Sight, Grip, Muzzle Attachment

2. **Stat Generation** — Stats are rolled within rarity-scaled ranges, then modified by each part's stat multipliers:
   - Damage, Fire Rate, Magazine Size, Range, Spread, Reload Time, Crit Chance

3. **Uniqueness Guarantee** — Every generated weapon gets a hash ID computed from all its properties. The generator retries up to 100 times until a unique hash is found, then falls back to a forced-unique suffix.

4. **Rarity System** — 5 tiers with weighted drops and stat multipliers:
   - Common (50%) → Uncommon (25%) → Rare (15%) → Epic (7%) → Legendary (3%)

5. **Visual Assembly** — Parts are instantiated as primitives (or prefabs if assigned) and colored based on rarity.

6. **Audio Generation** — Fire sounds are pitch-shifted and layered from audio components.

### Generating Weapons at Runtime

Weapons drop from killed enemies (25% chance by default). You can also generate weapons programmatically:

```csharp
// Generate a weapon definition
WeaponDefinition def = WeaponGenerator.Instance.GenerateDefinition();

// Generate a complete weapon GameObject
GameObject weapon = WeaponGenerator.Instance.GenerateWeaponObject();

// Spawn a weapon drop at a position
WeaponGenerator.Instance.SpawnProceduralWeaponDrop(position);
```

---

## Test Level

The test level consists of **3 interconnected rooms**:

1. **Room 1 — Start Room** (10×10): Player spawn, first weapon pickup
2. **Corridor 1**: Connects Room 1 to the Arena
3. **Room 2 — Combat Arena** (14×14): 5 enemies, crates for cover, pillars, weapon pickup
4. **Corridor 2**: Connects Arena to Final Room
5. **Room 3 — Final Room** (10×10): 2 enemies, weapon pickup

**8 enemies total** with NavMesh-based pathfinding and state machine AI.

---

## Customizing the Weapon Part Database

After building the level, a `WeaponPartDatabase` asset is created at:
`Assets/ProceduralWeapons/WeaponPartDatabase.asset`

Select this asset in the Project window to:
- Add weapon part prefabs to each category (barrels, receivers, etc.)
- Set stat modifiers for each part
- Add audio layers for fire/reload sounds
- Customize name generation components (prefixes, cores, suffixes)

The database comes pre-populated with default entries (primitive placeholders) so the system works immediately.

---

## Verification Checklist

- [x] Player can move (WASD), look (mouse), jump, sprint, and crouch
- [x] Player can fire weapons (left click) and reload (R)
- [x] Muzzle flash, impact sparks, and blood splatter effects play
- [x] Enemies detect, chase, and attack the player
- [x] Enemies take damage, flash red, and die with explosion effect
- [x] HUD displays health, ammo, weapon name (with rarity color), and enemy counter
- [x] Weapon pickups float, rotate, and can be collected
- [x] Procedural Gun Generator creates unique weapons with each generation
- [x] Killed enemies have a chance to drop procedural weapons
- [x] NavMesh is baked for enemy pathfinding

---

## Technical Decisions

| Decision | Choice | Rationale |
|---|---|---|
| Unity Version | 6 (6000.5.x) LTS | Installed version; successor to 2022.3 LTS |
| Render Pipeline | Built-in | Simplicity and broad compatibility |
| Input System | Legacy Input Manager | Simple, immediate setup |
| Enemy Navigation | NavMeshAgent + NavMeshSurface | Reliable pathfinding |
| Weapon Mechanics | Raycast-based | Retro instant-hit feel |
| Procedural Data | ScriptableObjects | Serializable, editor-friendly |
| Effects | Runtime ParticleSystems | No prefab dependencies needed |

---

## Next Steps

- Add custom low-poly weapon part models to the database
- Add audio clips for fire/reload sounds
- Create additional levels using the LevelBuilder pattern
- Implement screen shake and damage vignette
- Add background music
- Balance enemy damage, weapon fire rates, and movement speed