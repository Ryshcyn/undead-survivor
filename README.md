# Undead Survivor

[![Unity](https://img.shields.io/badge/Unity-6000.3.10f1-1B365D?logo=unity&logoColor=white)](ProjectSettings/)
[![Language](https://img.shields.io/badge/Language-C%23-3B6E9C)](Assets/Undead%20Survivor/Codes/)
[![Platform](https://img.shields.io/badge/Release-macOS%20Universal-2A9D8F)](https://github.com/Ryshcyn/undead-survivor/releases/latest)
[![License: MIT](https://img.shields.io/badge/License-MIT-475569)](LICENSE)

[English README](README.en.md) · [下载 macOS 试玩版](https://github.com/Ryshcyn/undead-survivor/releases/latest) · [1 分钟实机演示](docs/video/Undead_Survivor_Demo.mp4) · [游戏设计与技术说明](docs/design-document.zh-CN.md)

一款受《吸血鬼幸存者》（Vampire Survivors）玩法启发、使用 Unity 6 与 C# 独立开发的类吸血鬼幸存者 2D 俯视角 Roguelike 生存游戏。玩家需要操控角色走位、自动索敌作战并搭配局内升级构筑，在 5 分钟内顶住 10 个逐步增强的敌人波次即可通关。

![后期战斗实机画面](docs/images/gameplay-late.png)

---

## 项目概览

| 项目 | 说明 |
| --- | --- |
| 开发方式 | 个人独立开发 |
| 开发周期 | 2026 年 2 月 — 2026 年 6 月 |
| 引擎与语言 | Unity 6.3（`6000.3.10f1`）· C# |
| 游戏类型 | 类吸血鬼幸存者 · 2D 俯视角 Roguelike 生存 |
| 单局时长 | 5 分钟（共 10 个波次阶段） |

独立完成玩法设计、C# 程序架构、数值调优、AI 辅助角色序列帧制作与动画配置、测试打磨及 macOS 通用版打包。

> **试玩说明**：[Releases 页面](https://github.com/Ryshcyn/undead-survivor/releases/latest)提供同时支持 Apple Silicon 与 Intel Mac 的免安装版本，解压后运行 `Undead Survivor.app` 即可。由于未经过 Apple 公证，首次打开若被系统拦截，在访达中右键应用选择“打开”即可运行。

---

## 核心玩法循环

1. **选择角色**：从 4 名具备不同被动特性的角色中开局。
2. **走位与自动战斗**：`WASD` / 方向键移动，武器自动索敌并攻击附近敌人。
3. **局内构筑成长**：击杀敌人获取经验，升级时暂停战斗并从 3 个随机不重复选项中择一强化。
4. **组合装备与武器**：搭配旋转近战、扇形远程、攻速手套、移速鞋与回血道具形成不同流派。
5. **生存通关**：应对平滑递增的波次与精英怪，撑满 5 分钟即获胜。

![角色选择界面](docs/images/character-select.png)

---

## 系统设计与技术亮点

### 1. 角色差异与解锁机制

- **速度型**：移速与旋转武器转速提高 10%。
- **射速型**：远程武器射击间隔缩短 10%。
- **力量型**：全局武器伤害提高 20%。
- **多段型**：基础武器/弹体数量 +1。

其中两名角色需通过累计击杀（1,000 击杀）或完成单局通关解锁，解锁状态与音频/画面设置均通过 `PlayerPrefs` 持久化保存。

### 2. AI 辅助角色动画与多角色状态机复用

角色动画采用生成式 AI 辅助制作原型：整理参考图与动作需求后，生成 `Stand`、`Run`、`Dead` 序列帧并处理为透明底 Sprite Sheet；导入 Unity 后以 Multiple 模式手动切分为 12 帧（`lupa_0` 至 `lupa_11`），制作对应 Animation Clip。

![AI 辅助生成的角色序列帧](docs/images/ai-character-sprite-sheet.png)

在动画架构上，项目没有为每名角色重复搭建状态机，而是先构建一套共享的 `AcPlayer` Animator Controller（统一管理 `Stand` / `Run` / `Dead` 状态与切换条件），再通过 `AnimatorOverrideController` 为不同角色替换对应动画片段，兼顾逻辑复用与独立表现。

| 共享 Animator 状态机 | 角色动画覆盖配置 |
| --- | --- |
| ![Stand, Run and Dead states](docs/images/animator-state-machine.png) | ![Animator Override Controller](docs/images/animator-override-controller.png) |

### 3. 战斗与无上限构筑成长

- **双武器体系**：近战武器绕身持续旋转且无限穿透；远程武器自动锁定最近目标，随等级发射最多 5 发扇形穿透弹幕。
- **20 级全局成长**：每升一级稳定提升全局伤害倍率、最大生命与自然回血速度，升级瞬间回复 30% 最大生命。
- **满级溢出强化**：武器或装备升满后不会从卡池消失，继续选取可获得武器伤害 +25% 或装备效果 +10%（上限 80%），保证后期仍具正反馈。

![升级强化三选一界面](docs/images/level-up.png)

### 4. 波次插值与动态难度调节

- **平滑波次过渡**：5 分钟划分为 10 个阶段，每阶段独立配置刷新间隔、敌人血量与移速；阶段切换前 5 秒通过线性插值（`Mathf.Lerp`）平滑过渡，避免难度断层。
- **精英怪机制**：随波次提高精英怪出现概率，精英怪拥有 3 倍生命、红调缩放标识以及 3 倍经验掉落。
- **自适应难度**：每 5 秒检测玩家当前血量比例，动态微调刷怪间隔系数（`0.7` — `1.3`），在残血时略微喘息、满血时适当加压。

### 5. 核心代码结构与性能优化

- **对象池复用（`PoolManager`）**：统一复用敌人与弹体实例，减少高频 `Instantiate` / `Destroy` 带来的 GC 卡顿。
- **数据与逻辑分离（`ItemData`）**：使用 `ScriptableObject` 配置武器、装备与升级数值表，方便策划调参。
- **无限地图循环（`Reposition`）**：4 块地面瓦片随玩家移动自动平移复用，形成无缝大地图。
- **低频索敌与弹体回收（`Scanner` / `Bullet`）**：最近目标检测间隔为 0.1 秒，降低物理查询开销；远程弹体附带 5 秒生命周期与出界自动回收。

```text
GameManager（单局状态、成长、暂停与结算）
├── Player & Character（移动、朝向、被动加成）
├── Spawner & Enemy（波次插值、动态难度、精英与击退）
├── Weapon, Bullet & Scanner（旋转/扇形武器、定时索敌）
├── Item, ItemData, Gear & LevelUp（ScriptableObject 配置与三选一）
├── PoolManager & Reposition（对象池与无限地图）
└── HUD, Result, PauseMenu, SettingsManager, AchiveManager & AudioManager
```

---

## 在 Unity 中运行

1. 安装 Unity Hub 与 Unity `6000.3.10f1`（或兼容的 Unity 6 版本）。
2. 用 Unity 打开本仓库根目录，等待 Package Manager 自动恢复依赖。
3. 打开主场景 `Assets/Scenes/SampleScene.unity`，点击 **Play** 即可运行。

**操作说明**：`WASD` 或方向键移动，`Esc` 暂停或打开设置，攻击与索敌自动执行。

---

## 仓库目录

```text
Assets/
  Scenes/                    主游戏场景
  Undead Survivor/
    Codes/                   C# 游戏核心脚本（23 个脚本，含 XML 文档注释）
    Data/                    ScriptableObject 数值配置
    Prefabs/                 玩家、敌人、武器与弹体预制体
    Animations/              共享状态机与角色/敌人动画
    Sprites/                 角色、敌人、UI 与地图素材
    Audio/                   背景音乐与音效
Packages/                    Unity 包依赖配置
ProjectSettings/             Unity 项目设置
docs/                        中英文设计文档、截图与实机演示视频
```

---

## 素材声明与开源协议

- **程序代码**：本仓库全部原创 C# 代码采用 [MIT License](LICENSE) 开源。
- **第三方素材**：部分基础美术、音效与字体来自 GoldMetal 的 Undead Survivor 教程资源包、Retro Game Music Pack 及开源像素字体，遵循各自原始许可。角色序列帧包含使用生成式 AI 辅助制作并经手动修整的内容。
