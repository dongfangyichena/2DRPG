# 🎮 像素冒险 (2D Pixel RPG)

> 从零独立开发的 2D 像素风动作 RPG，涵盖完整的 **战斗、背包、任务、对话、商店、存档、热更新** 链路。

---

## 🖼️ 预览

<!-- TODO: 替换为实际截图/GIF -->
<!-- ![战斗](Screenshots/combat.gif) -->
<!-- ![背包](Screenshots/bag.png) -->
<!-- ![对话](Screenshots/dialogue.png) -->

---

## 🛠 技术栈

| 分类 | 技术 |
|------|------|
| 引擎 | Unity 2022.3.62f3c1 + URP 2D |
| 语言 | C# + Lua (XLua) |
| 资源管理 | Addressables 1.22.3 |
| 热更新 | XLua + Addressables 双通道 |
| 输入 | Unity Input System 1.14.2 |
| 摄像机 | Cinemachine 2.10.7 |
| 动画 | DOTween + Animator |
| UI | UGUI + TextMeshPro |
| 数据 | ScriptableObject + JSON (LitJson) |

---

## ✨ 核心功能

- **热更新系统** -- XLua 逻辑热更 + Addressables 资源热更，支持不重新发版更新活动剧情与美术资源
- **敌人 AI** -- 基于有限状态机（FSM），实现野猪、蜜蜂、蜗牛三种差异化行为模式
- **背包系统** -- 12 格背包 + 4 格快捷栏，支持堆叠叠加、拖拽交换、丢弃数量选择
- **任务系统** -- 击杀/收集/交付/对话四种类型，可配置任务链
- **对话系统** -- 节点式对话 + 打字机效果 + 分支选项
- **商店系统** -- 数量输入购买、金币校验
- **存档系统** -- JSON 持久化，完整恢复背包/任务/位置/世界状态
- **自定义键位** -- 运行时改键，PlayerPrefs 持久化存储
- **2D 动作** -- 移动、跳跃、蹬墙跳、滑铲、三段攻击、受伤无敌帧
- **场景系统** -- DOTween 淡入淡出过渡，传送门跨场景切换

---

## 📁 项目结构

```
Assets/
├── Scripts/
│   ├── Base/                 # 单例基类 (BaseManager / SingleAutoMono / BaseCharacter)
│   ├── Utils/
│   │   ├── EventCenter/      # 事件中心（泛型 + 非泛型双模式）
│   │   ├── ObjectPool/       # 对象池
│   │   └── Json/             # JSON 序列化（LitJson）
│   ├── GameScene/
│   │   ├── Player/           # 玩家控制、输入、攻击
│   │   ├── Enemy/            # 怪物实体（野猪/蜜蜂/蜗牛）
│   │   ├── FSM/              # 状态机（巡逻/追击/技能）
│   │   ├── BagSystem/        # 背包管理器 + 拖拽交换
│   │   ├── ShopSystem/       # 商店系统
│   │   ├── Data/SaveData/    # 存档数据类
│   │   └── ScrpitableObject/ # SO 配置（角色/道具/任务/对话/商店）
│   ├── QuestSystem/          # 任务管理 + 任务面板
│   ├── DialogueSystem/       # 对话数据 + 对话面板
│   ├── LuaSystem/            # XLua 环境 + 热更桥接 + 下载器
│   ├── UI/                   # UI 框架 (UIManager / BasePanel)
│   ├── MusicSystem/          # BGM + SFX（Addressables 异步加载 + 缓存）
│   └── Scene/                # 场景加载器（DOTween 过渡 + Cinemachine 重绑）
├── Scenes/
│   ├── UpdateScene.unity     # 启动场景（热更新下载）
│   ├── BeginScene.unity      # 主菜单
│   ├── GameScene.unity       # 主游戏场景
│   └── Scene2.unity          # 副场景（传送门互通）
└── Resources/                # 内置资源
```

---

## 🚀 运行方式

1. **环境要求**：Unity 2022.3.62f3c1+、Windows
2. 克隆仓库后用 Unity Hub 打开项目目录
3. 等待 Unity 导入依赖（首次约 5-10 分钟）
4. 打开 `Assets/Scenes/UpdateScene.unity`，点击 Play 运行

> ⚠️ 热更新功能依赖远程服务器，如服务器不可用会自动跳过热更，不影响基础游戏体验

---

## 📝 热更新架构

```
UpdateScene 启动
  ├── 1. UnityWebRequest 下载 manifest.txt → 逐个下载 .lua 到 persistentDataPath
  ├── 2. Addressables.CheckForCatalogUpdates → DownloadDependenciesAsync
  └── 3. 完成 → BeginScene（主菜单）

Main.cs (GameScene)
  └── LuaEnvMgr.Init() → 自定义 Loader: 热更目录优先 → Resources 兜底
       └── DoLuaFile("spring_festival") → HotfixBridge → 动态注册任务 / 生成 NPC
```

---

## 👤 关于

**宋子程** -- 独立开发

武汉工程大学 · 数字媒体技术 · 2023-2027

📧 2992324551@qq.com