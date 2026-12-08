# Undead Survivor — Game Design & Technical Notes

[中文版文档](design-document.zh-CN.md) · [Back to English README](../README.en.md)

| Project Info | Details |
| --- | --- |
| Role & Timeline | Solo Developer (Feb 2026 – Jun 2026) |
| Engine & Language | Unity 6.3 (`6000.3.10f1`) · C# · 2D Physics |
| Genre & Pacing | Vampire Survivors-like (2D Top-Down Roguelike Survival) · 5-minute run (10 wave stages) |
| Scope | Gameplay design, C# systems, combat balancing, AI-assisted sprite animation, playtesting & macOS build |

Inspired by the auto-attack and in-run build-crafting loop of *Vampire Survivors*, this project sets out to pack simple controls, punchy upgrade feedback, and intense late-game crowd pressure into a compact 5-minute survival run that feels good to replay.

![Late-game combat](images/gameplay-late.png)

---

## 1. Design Goals & Core Loop

Pacing makes or breaks a survival roguelike. To keep the player's attention on positioning, kiting, and build decisions, controls are stripped down to `WASD` / Arrow keys for movement while all attacks and targeting run automatically.

- **Instant pick-up-and-play**: No manual aiming or complex combos—players grasp the loop within seconds.
- **Meaningful build feel**: Character passives, weapon upgrades, and passive gear stack in noticeable ways from run to run.
- **Smooth 5-minute escalation**: Early levels deliver fast power spikes, while mid-to-late waves steadily ramp up enemy density and elites without jarring jumps.
- **Stable late-game performance**: Frame rate stays smooth even when large enemy hordes and projectiles fill the screen.

| Phase | Player Action | System Feedback |
| --- | --- | --- |
| Character Pick | Choose an archetype and start moving | Passive bonus modifies speed, fire rate, damage, or projectile count |
| Kiting & Farming | Weave through enemies and collect EXP | Auto-attacks clear crowds and fill the level bar |
| 3-Choice Draft | Pick one of three unique upgrades | Weapons, volleys, speed, or fire rate shift immediately |
| Wave Pressure | Handle denser waves and elite variants | Spawn cadence and stats scale smoothly and adapt to player HP |
| Match End | Survive 5 minutes or drop to 0 HP | Victory/defeat screen with quick retry, reselect, or quit |

---

## 2. Characters & Combat System

Four playable characters let players pick a rough playstyle before the run even begins. Two are unlocked by default, while the other two unlock via milestones (1,000 kills in a run or completing a 5-minute victory), saved via `PlayerPrefs` to give players cross-run goals.

![Character selection](images/character-select.png)

| Archetype | Passive Bonus | Playstyle Feel |
| --- | --- | --- |
| Speed | +10% move speed, +10% orbital spin speed | Forgiving positioning; great for close-range orbital builds |
| Rapid Fire | -10% ranged fire interval | Steadier bullet stream for early crowd control |
| Power | +20% global weapon damage | Straightforward damage boost that pairs well with any build |
| Multi-Shot | +1 base weapon/projectile count | Extra blade or projectile right out of the gate |

### Two Complementary Weapons

Both weapons share the `ItemData` `ScriptableObject` schema and `Weapon` controller, keeping base stats and per-level tables editable directly in the Unity Inspector without touching code.

| Weapon | Behavior | Scaling |
| --- | --- | --- |
| Orbital Melee | Continuously spins around the player with infinite pierce | More blades and higher damage; +25% overflow damage after max level |
| Auto Ranged | Locks onto the nearest enemy and fires up to 5 piercing fan projectiles | Higher damage, volley count, and pierce depth |

---

## 3. Progression & Build Details

The experience curve spans 20 levels (from 3 EXP up to 880 EXP). During playtesting, relying purely on random drafts meant an unlucky streak of cards could abruptly end a run mid-game. To smooth that out, `GameManager` grants steady passive growth on every level-up: +8% global damage, +5 max HP, +0.15 HP/s natural regeneration, plus an immediate 30% max HP heal.

![Level-up choices](images/level-up.png)

| Upgrade Type | Effect | Guardrails |
| --- | --- | --- |
| Weapons | Boost damage, count, pierce, or spin speed | Ranged volley capped at 5; 5-second projectile lifetime |
| Attack Gloves | Faster spin speed or shorter fire interval | Fire interval floored at 0.1s; bonus capped at 80% |
| Speed Shoes | Higher player movement speed | Tuned so kiting stays controllable |
| Instant Heal | Restores HP to current maximum | Emergency survival pick |
| Overflow Upgrades | +25% weapon damage or +10% gear effect past max level | Prevents dead cards in late-game level-ups |

---

## 4. Wave Scaling & Adaptive Pacing

The 5-minute match is divided into 10 wave stages, each configuring enemy sprite, spawn interval, HP, and movement speed. Early prototypes used hard stage switches every 30 seconds, which felt abrupt; adding a 5-second linear interpolation (`Mathf.Lerp`) at the end of each stage smoothed the difficulty ramp considerably.

- **Elite Enemies**: Elite spawn probability rises with wave index. Elites carry 3× HP, 0.8× speed, 1.4× scale with a red tint, and drop 3× EXP—creating clear priority targets in the middle of a swarm.
- **Restrained Adaptive Difficulty**: Every 5 seconds, the spawner checks player HP ratio. Below 30% HP, spawn intervals lengthen slightly (+5%); above 80% HP, they tighten (-5%); in between, the multiplier drifts back toward `1.0`, clamped strictly to `[0.7, 1.3]`.

> **Design Trade-off**: Adaptive pacing only nudges spawn intervals—it never secretly nerfs active enemy HP or alters player damage. That gives low-HP players a little breathing room without making the game feel rigged.

---

## 5. Architecture & Performance

The codebase consists of 23 focused C# scripts. `GameManager` coordinates match state, progression, pause/resume, and end screens; `Spawner` owns wave timing and adaptive pacing; `PoolManager` handles object reuse; and `HUD` plus UI menus only read state or dispatch button actions to keep coupling low.

| Script | Responsibility | Implementation Notes |
| --- | --- | --- |
| `GameManager` | Timer, HP, EXP, pause/resume, win/lose flow | Singleton managing `Time.timeScale` consistently |
| `Spawner` / `Enemy` | 10-stage spawning, elites, knockback & drops | 5s end-of-stage `Lerp` + 5s adaptive pacing check |
| `PoolManager` | Enemy and projectile reuse | Per-prefab lists toggled via `SetActive` |
| `Weapon` / `Bullet` | Orbital blades, fan volleys, pierce & recycling | Shared `ItemData`; 5s lifetime and boundary cleanup |
| `ItemData` | Weapon & gear stat tables | `ScriptableObject` separating data from behavior |
| `Reposition` | Infinite map & off-screen enemy wrapping | 4 ground tiles shift ahead of the player |
| `Scanner` | Nearest-enemy targeting | Throttled `CircleCastAll` every 0.1s |

Four practical safeguards keep late-game frame rates steady: object pooling to curb GC spikes, a 5-projectile volley cap with automatic lifetime cleanup, 10 Hz target scanning instead of every physics tick, and a 0.1s fire-rate floor.

---

## 6. AI-Assisted Character Animation & Animator Reuse

Art production is usually the biggest bottleneck for a solo developer. I used generative AI to prototype `Stand`, `Run`, and `Dead` animation sequences from a reference style, manually cleaned backgrounds and selected consistent frames into a transparent sprite sheet, then sliced 12 frames (`lupa_0`–`lupa_11`) in Unity (`Multiple` Sprite mode) into Animation Clips.

![AI-assisted character sprite sheet](images/ai-character-sprite-sheet.png)

Instead of duplicating Animator Controllers for each character, all playable characters share one `AcPlayer` state machine (`Stand`, `Run`, `Dead` states and transitions), with character-specific clips swapped through `AnimatorOverrideController`. Adding new characters only requires plugging in new clips—zero duplicated state logic.

| Shared `AcPlayer` State Machine | Per-Character Override Controller |
| --- | --- |
| ![Shared Animator State Machine](images/animator-state-machine.png) | ![Animator Override Controller](images/animator-override-controller.png) |

---

## 7. Retrospective & Next Steps

### What Worked Well
- **5-minute run length**: Long enough to experience a full weak-to-strong build arc while keeping restarts snappy.
- **Smooth wave transitions & overflow upgrades**: Eliminated awkward 30-second spikes and kept late-game level-ups rewarding.
- **Solid late-game performance**: Pooling, tile wrapping, and throttled scanning held up cleanly under heavy enemy density.
- **Reusable animation setup**: AI-drafted frames + manual cleanup + `AnimatorOverrideController` kept solo character production manageable.

### What I Want to Build Next
- **Crisper combat feedback**: Floating damage numbers, stronger hit flashes, and clearer elite spawn indicators.
- **Weapon evolutions**: Pairing specific maxed-out weapons and gear into evolved forms to deepen build variety.
- **Run telemetry**: Logging upgrade choices, damage spikes, and death timestamps to tune the 10-wave curve with real playtest data.
- **Onboarding & wider platform builds**: Brief opening control hints plus Windows and WebGL builds so anyone can play right in the browser.
