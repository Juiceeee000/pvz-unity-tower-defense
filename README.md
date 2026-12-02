# 🌻 植物大战僵尸（Unity 2D 复刻）

一个用 Unity 2D 从零实现的《植物大战僵尸》最小可玩 Demo，作为入门到进阶的学习项目。已实现完整的核心玩法闭环：**收集阳光 → 拖拽种植 → 植物攻击 → 僵尸波次 → 受击死亡 → 胜负结算 → 重新开始**。

## 🛠 技术栈

- **引擎**：Unity 6000.6.8f1（Unity 6），URP 2D 模板
- **语言**：C#（MonoBehaviour 生命周期、协程、枚举、泛型集合）
- **UI**：UGUI + TextMeshPro（含中文字体，避免方块乱码）
- **动画**：Animator 状态机 + Animation Clip（行走 / 啃食 / 受击闪红 / 死亡）
- **数据驱动**：ScriptableObject 配置植物属性
- **网格系统**：Unity Grid + Vector3Int 格子坐标
- **编辑器工具**：一键搭建结算 UI、命令行打包脚本

## ✅ 已完成功能

| 模块 | 内容 |
|------|------|
| 阳光经济 | 天空随机掉落阳光，点击收集，种植扣费 |
| 卡片种植 | 拖拽卡片预览 → 落到 9×5 格子 → 扣阳光 → 实例化植物 |
| 卡片冷却 | 种植后卡片变暗并显示倒计时，冷却中无法再拖 |
| 铲子 | 拖到已种植物上松开可移除植物并释放格子 |
| 豌豆射手 | 定时发射子弹，从炮口偏移位置生成 |
| 子弹命中 | 同行检测僵尸，扣血并销毁，带受击闪红反馈 |
| 僵尸 AI | 行走 → 遇植物停下啃食 → 血量归零播死亡动画后销毁 |
| 波次刷怪 | 开局延迟后按间隔从右侧随机行刷出，数量可配置 |
| 胜负判定 | 僵尸越过失败线判负；刷完波次且场上清空判胜 |
| 结算 UI | 半透明面板 + 中文结算文字 + 重新开始按钮 |

## ▶️ 运行方式

1. 用 Unity 6000.6.8f1 打开本项目（`D:\Unityy\pvz`）
2. 打开场景 `Assets/Scenes/SampleScene.unity`
3. 点击顶部 **Play** 即可游玩

### 操作说明

- **收集阳光**：点击从天上掉落的黄色阳光
- **种植植物**：按住顶部卡片 → 拖到草坪格子 → 松开
- **移除植物**：按住右侧铲子 → 拖到已种植物 → 松开（不退还阳光）
- **失败**：僵尸走到草坪最左边
- **胜利**：撑过全部波次并消灭场上所有僵尸
- **重新开始**：结算面板上的按钮，或改小 `ZombieSpawner.Total Spawns` 快速测试胜利

> 调试技巧：把 `ZombieSpawner` 的 `Total Spawns` 临时改成 `1`，打死一只僵尸就能验证胜利流程。

## 📁 目录结构

```
Assets/
├── Animation/          # 僵尸、豌豆、向日葵动画与 Animator 控制器
├── Editor/             # 编辑器脚本（结算 UI 搭建、打包）
├── Fonts/              # 中文字体（SimHei SDF）
├── Imported/           # 拆帧后的素材（僵尸、植物、阳光）
├── Prefab/             # 预制体（植物、子弹、僵尸）
├── Scenes/             # 主场景 SampleScene
├── ScriptableObjects/  # 植物数据资产（Sunflower / PeaShooter）
├── Spirits/            # 原始图片素材
├── script/             # 全部 C# 脚本
└── TextMesh Pro/       # TMP 字体与设置
```

## 🔑 核心脚本

| 脚本 | 职责 |
|------|------|
| `Zombie.cs` | 僵尸状态机（Walking / Eating / Dying）、受击闪红、死亡触发 |
| `GameManager.cs` | 单例、胜负判定、结算面板、重开 |
| `ZombieSpawner.cs` | 波次刷怪与胜利条件 |
| `CardUI.cs` | 拖拽种植、冷却显示、坐标转换 |
| `LawnGrid.cs` | 9×5 网格占用管理（Dictionary 记录植物） |
| `PlantBase.cs` | 植物基类：血量、注册格子、死亡释放 |
| `PlantData.cs` | ScriptableObject 植物配置数据 |
| `Projectile.cs` | 子弹飞行与命中检测 |
| `SkySunManager.cs` | 阳光生成、收集、消费 |
| `ShovelTool.cs` | 铲除植物 |

## 🎓 面试技术点

1. **有限状态机**：`Zombie` 用 `enum State` + `switch` 管理 Walking / Eating / Dying，配合 Animator 参数切换动画。
2. **单例模式**：`GameManager.Instance` 让任意脚本无需拖引用即可通知胜负。
3. **坐标转换三步**：屏幕像素 → `pixelRect` 归一化处理黑边 → 视口坐标 → 世界坐标 → `Grid.WorldToCell()` 格子坐标。
4. **数据驱动**：`ScriptableObject` 把植物数值外置为资产，新增植物不用改代码。
5. **事件驱动 UI**：`CardUI` / `ShovelTool` 实现 `IPointerDown` / `IBeginDrag` / `IDrag` / `IEndDrag` / `IPointerUp` 完成拖拽；漏掉 `IBeginDrag` 会导致拖拽完全不触发。

> 详细的面试口述稿见项目附带的 Word 文档《Unity塔防项目_面试讲解稿.docx》。

## 📄 许可

本项目为个人学习用途，素材来源于《植物大战僵尸》公开素材，仅用于学习交流。
