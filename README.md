# Unity--MyPokemon

一个基于 Unity 的精灵冒险项目，融合了随机地牢探索、回合制卡牌战斗、精灵收集、奖励掉落、背包管理和商店恢复等玩法。玩家需要在地图中探索不同房间，积累金币、卡牌和精灵，逐步强化自己的队伍并完成战斗挑战。

项目主场景为 `Assets/Scenes/map.unity`，战斗场景为 `Assets/Scenes/Battle.unity`。整体结构清晰，适合作为 Unity 综合课程项目、玩法原型或卡牌战斗练习项目。

## 项目预览

### 开始界面与探索界面

| 开始界面 | 游戏界面 |
| --- | --- |
| ![开始界面](pic/start.png) | ![游戏界面](pic/game.png) |

### 功能界面

| 商店界面 | 背包界面 |
| --- | --- |
| ![商店界面](pic/shop.png) | ![背包界面](pic/bag.png) |

### 战斗与奖励

| 对战界面 | 奖励界面 |
| --- | --- |
| ![对战界面](pic/battle.png) | ![奖励界面](pic/reward.png) |

## 核心玩法

- 随机地牢探索：地图由脚本动态生成房间布局，不同房间通过门相互连接。
- 回合制战斗：进入战斗房间后切换到战斗场景，玩家与敌方精灵按速度进行回合对战。
- 卡牌机制：战斗中通过攻击牌和治疗牌消耗能量来释放效果。
- 精灵收集：玩家可在奖励流程中获得新精灵并扩充出战队伍。
- 背包管理：查看当前持有的精灵与卡牌资源。
- 商店恢复：使用金币购买生命值，提升持续探索能力。
- 奖励结算：战斗胜利后可获得金币、卡牌与精灵奖励。

## 系统组成

### 探索系统

- 场景：`Assets/Scenes/map.unity`
- 核心脚本：`Assets/Scripts/Map/DungeonCreate.cs`
- 主要功能：
  - 随机生成房间布局
  - 自动配置上下左右门的开闭
  - 烘焙导航网格
  - 生成玩家出生点

### 战斗系统

- 场景：`Assets/Scenes/Battle.unity`
- 核心脚本：`Assets/Scripts/Battle/BattleManager.cs`
- 主要功能：
  - 管理战斗状态流转
  - 根据速度决定先后手
  - 管理能量、回合数与当前出战精灵
  - 执行攻击牌、治疗牌效果
  - 战斗结束后返回地图

### 玩家成长系统

- 核心脚本：`Assets/Scripts/Player/Player.cs`
- 主要功能：
  - 管理生命值、金币与速度
  - 管理已拥有精灵
  - 管理已拥有卡牌
  - 处理生命和金币变化

### UI 系统

- 开始界面：`Assets/Scripts/UI/beginUI.cs`
- 主界面：`Assets/Scripts/UI/GameUi.cs`
- 背包界面：`Assets/Scripts/UI/BagUi.cs`
- 商店界面：`Assets/Scripts/UI/shopUi.cs`
- 战斗界面：`Assets/Scripts/UI/BattleUI.cs`
- 奖励界面：`Assets/Scripts/UI/AwardUi.cs`

## 项目结构

```text
Assets/
├─ Scenes/               主场景与战斗场景
├─ Scripts/
│  ├─ Battle/            战斗逻辑
│  ├─ DATA/              精灵与卡牌数据定义
│  ├─ Map/               随机地牢生成
│  ├─ Player/            玩家状态管理
│  ├─ Room/              房间与事件逻辑
│  └─ UI/                界面交互逻辑
├─ Data/                 ScriptableObject 数据资源
├─ Art/                  美术资源
├─ Audio/                音效资源
└─ asset/                第三方资源与素材
Packages/
ProjectSettings/
pic/                     README 展示截图
```

## 开发环境

- Unity 版本：`2022.3.62f2c1`
- 渲染管线：`Universal Render Pipeline (URP)`
- 主要依赖：
  - `com.unity.render-pipelines.universal`
  - `com.unity.ai.navigation`
  - `com.unity.textmeshpro`
  - `com.unity.ugui`

## 运行方式

1. 使用 Unity Hub 打开本项目。
2. 选择 `2022.3.62f2c1` 或兼容的 `2022.3 LTS` 编辑器版本。
3. 打开 `Assets/Scenes/map.unity`。
4. 点击 Unity 编辑器中的 `Play` 运行项目。

## 已实现内容

- 开始界面与主流程切换
- 地牢房间随机生成
- 地图探索与房间事件触发
- 精灵回合制对战
- 卡牌使用与能量消耗
- 背包查看
- 商店回血
- 战斗奖励结算

## 可继续扩展的方向

- 增加更多精灵、卡牌和技能特效
- 引入属性克制或状态效果系统
- 优化敌方 AI 的出牌策略
- 增加存档与读档机制
- 增加更多地图事件与房间类型
- 完善音效、动画与数值平衡
