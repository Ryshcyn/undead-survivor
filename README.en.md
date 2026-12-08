# Undead Survivor

[![Unity](https://img.shields.io/badge/Unity-6000.3.10f1-1B365D?logo=unity&logoColor=white)](ProjectSettings/)
[![Language](https://img.shields.io/badge/Language-C%23-3B6E9C)](Assets/Undead%20Survivor/Codes/)
[![Platform](https://img.shields.io/badge/Release-macOS%20Universal-2A9D8F)](https://github.com/Ryshcyn/undead-survivor/releases/latest)
[![License: MIT](https://img.shields.io/badge/License-MIT-475569)](LICENSE)

[中文 README](README.md) · [Download macOS Build](https://github.com/Ryshcyn/undead-survivor/releases/latest) · [1-Minute Gameplay Demo](docs/video/Undead_Survivor_Demo.mp4) · [Design & Tech Notes](docs/design-document.en.md)

A *Vampire Survivors*-inspired 2D top-down roguelike survival game built independently in Unity 6 and C#. Dodge escalating waves of enemies, combine auto-firing weapons and passive gear during each run, and survive 10 progressive stages over 5 minutes to win.

![Late-game combat](docs/images/gameplay-late.png)

---

## Project Overview

| Item | Details |
| --- | --- |
| Role | Solo Developer |
| Timeline | Feb 2026 – Jun 2026 |
| Engine & Language | Unity 6.3 (`6000.3.10f1`) · C# |
| Genre | Vampire Survivors-like · 2D Top-Down Roguelike Survival |
| Match Duration | 5 minutes (10 escalating waves) |

Independently handled gameplay design, C# architecture, combat balancing, AI-assisted sprite sheet creation and Animator setup, playtesting, and macOS Universal builds.

> **Playable Build**: A standalone Universal macOS build (Apple Silicon & Intel) is available on the [Releases page](https://github.com/Ryshcyn/undead-survivor/releases/latest)—no Unity installation required. Unzip and launch `Undead Survivor.app`. Because the build is not Apple-notarized, right-click the app in Finder and choose **Open** on first launch if macOS blocks it.

---

## Core Gameplay Loop

1. **Pick a Character**: Start with one of four characters, each granting a distinct passive bonus.
2. **Move & Auto-Attack**: Steer with `WASD` or Arrow keys while weapons automatically target nearby enemies.
3. **Level-Up Draft**: Collect EXP from defeated enemies; each level-up pauses the run and offers three unique upgrade cards.
4. **Build Synergies**: Combine orbital melee blades, ranged fan volleys, fire-rate gloves, movement-speed shoes, and healing items.
5. **Survive the Clock**: Endure 10 waves of enemies and elites for 5 full minutes to achieve victory.

![Character selection](docs/images/character-select.png)

---

## Key Systems & Engineering Highlights

### 1. Character Archetypes & Unlock Persistence

- **Speed**: +10% movement speed and +10% orbital weapon rotation speed.
- **Rapid Fire**: -10% ranged fire interval.
- **Power**: +20% global weapon damage.
- **Multi-Shot**: +1 base weapon/projectile count.

Two characters start unlocked while the other two unlock via milestones (1,000 kills or completing a 5-minute run), persisted alongside audio/display settings in `PlayerPrefs`.

### 2. AI-Assisted Character Sprite & Animator Reuse Workflow

To iterate quickly on character visuals, I used generative AI to draft `Stand`, `Run`, and `Dead` animation sequences, cleaned them into a transparent sprite sheet, and sliced them manually in Unity (`Multiple` Sprite mode, 12 frames `lupa_0`–`lupa_11`) into Animation Clips.

![AI-assisted character sprite sheet](docs/images/ai-character-sprite-sheet.png)

Rather than duplicating state machines per character, all playable characters share one base `AcPlayer` Animator Controller (`Stand`, `Run`, `Dead` states and transitions), with per-character clips swapped cleanly via `AnimatorOverrideController`.

| Shared Animator State Machine | Per-Character Override Controller |
| --- | --- |
| ![Stand, Run and Dead states](docs/images/animator-state-machine.png) | ![Animator Override Controller](docs/images/animator-override-controller.png) |

### 3. Combat & Overflow Progression

- **Dual Weapon Archetypes**: Orbital melee blades spin continuously with infinite pierce; ranged weapons lock onto the nearest enemy and fire piercing fan volleys (up to 5 projectiles).
- **20-Level Global Scaling**: Every level grants passive damage, max HP, and natural HP regeneration, plus an instant 30% max HP heal on level-up.
- **Overflow Upgrades**: Maxed-out weapons and gear stay selectable (+25% damage per weapon overflow; +10% effect per gear overflow up to 80%), keeping late-game level-ups rewarding.

![Level-up choices](docs/images/level-up.png)

### 4. Smooth Wave Interpolation & Adaptive Difficulty

- **10 Interpolated Waves**: The 5-minute run is split into 10 stages with distinct spawn rates, enemy HP, and speed. During the final 5 seconds of each stage, parameters interpolate smoothly (`Mathf.Lerp`) into the next wave to prevent abrupt spikes.
- **Elite Enemies**: Elite spawn chance scales with wave index; elites feature 3× HP, a larger red-tinted sprite, and 3× EXP rewards.
- **Health-Based Adaptive Pacing**: Every 5 seconds, the spawner checks player HP ratio and nudges the spawn interval multiplier within `0.7`–`1.3` to keep tension balanced.

### 5. Architecture & Runtime Optimizations

- **Object Pooling (`PoolManager`)**: Reuses enemies and projectiles to avoid frequent `Instantiate`/`Destroy` GC spikes.
- **Data-Driven Items (`ItemData`)**: `ScriptableObject` assets decouple weapon/gear parameters from runtime behavior.
- **Infinite Tiled Map (`Reposition`)**: Four ground tiles continuously shift ahead of the player to create a seamless arena.
- **Throttled Target Scanning (`Scanner` & `Bullet`)**: Nearest-enemy physics queries run every 0.1 seconds instead of every physics frame; ranged projectiles auto-recycle after 5 seconds or upon exiting the active area.

```text
GameManager (match state, progression, pause/resume & victory/defeat)
├── Player & Character (movement, facing, passive multipliers)
├── Spawner & Enemy (wave interpolation, adaptive pacing, elites & knockback)
├── Weapon, Bullet & Scanner (orbital/fan weapons, throttled targeting)
├── Item, ItemData, Gear & LevelUp (ScriptableObject items & 3-choice draft)
├── PoolManager & Reposition (object pooling & infinite arena)
└── HUD, Result, PauseMenu, SettingsManager, AchiveManager & AudioManager
```

---

## Running in Unity

1. Install Unity Hub and Unity `6000.3.10f1` (or a compatible Unity 6 release).
2. Open the repository root in Unity and allow Package Manager to resolve packages.
3. Open `Assets/Scenes/SampleScene.unity` and press **Play**.

**Controls**: `WASD` or Arrow keys to move, `Esc` to pause or adjust settings; attacks and targeting run automatically.

---

## Repository Structure

```text
Assets/
  Scenes/                    Main playable scene
  Undead Survivor/
    Codes/                   23 C# gameplay & UI scripts (with XML doc comments)
    Data/                    ScriptableObject item & weapon data
    Prefabs/                 Player, enemy, weapon, and projectile prefabs
    Animations/              Shared Animator controller & character/enemy clips
    Sprites/                 Character, enemy, UI, and tile sprites
    Audio/                   BGM and SFX clips
Packages/                    Unity package manifest
ProjectSettings/             Unity project configuration
docs/                        Bilingual design notes, screenshots, and gameplay demo video
```

---

## Credits & License

- **Source Code**: All original C# scripts in this repository are released under the [MIT License](LICENSE).
- **Third-Party Assets**: Base sprites, SFX, BGM, and fonts include resources from GoldMetal's Undead Survivor course asset pack, the Retro Game Music Pack, and upstream pixel fonts under their respective original licenses. Character sprite sheets include generative-AI-assisted frames refined manually.
