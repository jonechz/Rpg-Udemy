# Rpg Udemy Project

## 📖 项目简介

这是一个基于 Unity 引擎开发的 2D 横版动作 RPG 游戏。本项目旨在通过完整的游戏逻辑（状态机、战斗系统、技能树、任务系统等）构建一个可扩展的 RPG 框架。

![example2.gif](Misc/example2.gif)

![example1.png](Misc/example1.png)

## 🚀 功能特点

* **战斗系统 (Combat System)**：包含基础攻击、反击 (Counter Attack)、远程投掷 (Sword Throw) 等。
* **先进状态机 (Finite State Machine)**：基于解耦设计的 Entity 状态机，管理玩家和多种敌人（史莱姆、骷髅、魔法师、弓箭手等）的行为逻辑。
* **技能树系统 (Skill Tree)**：包含闪现、时间碎片、领域展开等多种技能升级逻辑。
* **物品与装备系统 (Inventory & Equipment)**：完整的物品掉落、拾取、穿戴及属性加成逻辑。
* **任务系统 (Quest System)**：支持任务追踪、奖励发放及进度管理。
* **保存系统 (Save System)**：基于 Json 的序列化存档，支持多档位保存。
* **视觉特效 (VFX)**：集成了各种魔法效果、打击反馈、雷电以及时间残影特效。

## 🛠️ 技术栈

* **引擎**: Unity 2022.3 (或更高)
* **语言**: C#
* **UI 方案**: TextMesh Pro, Unity UI
* **输入系统**: 新版 Input System
* **存储方案**: Json 序列化 (Newtonsoft.Json)

## 📦 环境要求与安装

1. **安装 Unity**: 建议使用 Unity Hub 安装 `2022.3.x` LTS 版本。
2. **克隆项目**:
```bash
git clone https://github.com/jonechz/Rpg-Udemy.git

```


3. **重要：Git LFS**:
   本项目包含大型资产文件（如 SDF 字体和高清贴图），请确保在打开项目前已安装并拉取 LFS 文件：
```bash
git lfs install
git lfs pull

```


4. **打开项目**: 使用 Unity Hub 添加此项目文件夹，等待 Library 文件夹自动生成。

## 📂 目录结构说明

* `Assets/脚本`: 所有的核心游戏逻辑代码。
* `/StatSystem`: 属性管理。
* `/SkillSystem`: 技能逻辑。
* `/InventorySystem`: 背包与仓库。


* `Assets/动画控制器`: 玩家、敌人、交互物的 Animator Controllers。
* `Assets/预制体`: 所有可重复使用的游戏对象。
* `Assets/TextMesh Pro`: 中文字体资产及 SDF 配置。

## 🎮 操作说明

* **移动**: A / D
* **跳跃**: Space
* **攻击**: 鼠标左键
* **技能**: Q / E / R
* **背包**: C
* **技能树**: L

## 🤝 贡献

如果您对本项目有改进建议，欢迎提交 Pull Request 或开 Issue 讨论。
