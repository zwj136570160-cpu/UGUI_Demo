# UGUI_Demo

一个基于 **Unity 6 + UGUI** 的登录、注册与服务器选择演示项目，主要用于学习 UI 面板管理、动态加载、淡入淡出、本地 JSON 数据读写以及场景切换。

## 功能特性

- **本地注册**：校验账号与密码长度，检测用户名是否重复，并保存注册数据。
- **账号登录**：验证本地账号信息，支持登录成功与失败提示。
- **记住密码**：再次打开登录面板时自动回填账号和密码。
- **自动登录**：根据本地保存的登录状态自动验证并进入后续流程。
- **服务器选择**：从 JSON 加载服务器列表，按区间展示服务器，并显示服务器名称、状态及新服标识。
- **场景切换**：确认服务器后由 `LoginScene` 进入 `GameScene`。
- **通用 UI 管理**：通过 `UIManager` 动态加载、缓存、显示和销毁面板。
- **面板动画**：通过 `CanvasGroup` 实现统一的淡入淡出效果。

> 本项目是本地功能演示，不包含真实网络登录或服务器通信。账号和密码以明文 JSON 保存，不应用于正式生产环境。

## 开发环境

| 项目 | 版本 / 技术 |
| --- | --- |
| Unity | 6000.3.10f1 |
| UI 系统 | UGUI 2.0.0 |
| 输入系统 | Input System 1.18.0 |
| 数据序列化 | LitJson、Unity JsonUtility |
| 开发语言 | C# |

其他主要依赖包括 Timeline 1.8.10 和 Visual Scripting 1.9.9。完整依赖及版本请查看 `Packages/manifest.json` 和 `Packages/packages-lock.json`。

## 快速开始

### 1. 克隆仓库

```bash
git clone https://github.com/zwj136570160-cpu/UGUI_Demo.git
```

也可以直接下载 ZIP 并解压。

### 2. 打开项目

1. 在 Unity Hub 中选择 **Add project from disk**。
2. 选择本仓库根目录 `UGUI_Demo`。
3. 使用 **Unity 6000.3.10f1** 打开；其他 Unity 6 版本可能需要重新导入资源或升级项目。
4. 等待 Unity 自动恢复 Package Manager 依赖并完成资源导入。

### 3. 运行演示

1. 打开 `Assets/Scenes/LoginScene.unity`。
2. 点击 Unity 编辑器顶部的 **Play**。
3. 首次使用先点击注册；账号和密码均需 **大于 6 个字符**，即至少 7 个字符。
4. 注册成功后登录，选择服务器并点击进入游戏，即可切换到 `GameScene`。

## 使用流程

```text
启动 LoginScene
    ↓
本地注册 / 账号登录
    ↓
记住密码 / 自动登录（可选）
    ↓
选择服务器
    ↓
确认进入 GameScene
```

## 目录结构

```text
UGUI_Demo/
├── Assets/
│   ├── ArtRes/                    # 登录注册及通用美术资源
│   ├── Resources/
│   │   ├── UI/                    # 可动态加载的 UI 面板与列表项预制体
│   │   └── Login.spriteatlasv2    # 登录界面 Sprite Atlas
│   ├── Scenes/
│   │   ├── LoginScene.unity       # 登录、注册与选服场景
│   │   └── GameScene.unity        # 登录后的演示场景
│   ├── Scripts/
│   │   ├── Json/
│   │   │   ├── JsonMgr.cs         # JSON 读写管理
│   │   │   └── LitJson/           # LitJson 源码
│   │   ├── Login/
│   │   │   ├── Data/              # 登录、注册和服务器数据模型
│   │   │   ├── Panel/             # 各 UI 面板逻辑
│   │   │   └── LoginMgr.cs        # 登录与注册业务管理
│   │   ├── UI/
│   │   │   ├── BasePanel.cs       # 面板基类与淡入淡出逻辑
│   │   │   └── UIManager.cs       # 通用面板管理器
│   │   └── Main.cs                # 登录界面入口
│   └── StreamingAssets/
│       └── ServerInfo.json        # 默认服务器列表
├── Packages/                      # Unity Package Manager 配置
├── ProjectSettings/               # Unity 项目设置
├── .gitignore                     # Unity Git 忽略规则
└── README.md
```

## 核心实现

### UI 面板管理

`UIManager` 使用面板脚本类名作为资源名，从 `Resources/UI` 加载对应预制体。例如：

```csharp
UIManager.Instance.ShowPanel<LoginPanel>();
UIManager.Instance.HidePanel<LoginPanel>();
```

新增面板时，应保证：

- 面板脚本继承 `BasePanel`。
- 面板预制体放在 `Assets/Resources/UI/`。
- 预制体名称与脚本类名完全一致。
- 场景中保留名为 `Canvas` 的对象，供 `UIManager` 查找并挂载面板。

### JSON 数据

`JsonMgr` 默认使用 LitJson，也支持 Unity 自带的 `JsonUtility`。

- `ServerInfo.json`：默认服务器数据，从 `Application.streamingAssetsPath` 读取。
- `LoginData.json`：保存账号、密码、记住密码、自动登录和上次选择的服务器。
- `RegisterData.json`：保存本地注册账号。
- 运行时新增或修改的数据写入 `Application.persistentDataPath`；读取时优先查找 `StreamingAssets` 中的默认文件，不存在时再读取持久化目录。

如需修改演示服务器，可编辑 `Assets/StreamingAssets/ServerInfo.json`：

```json
{
  "id": 1,
  "name": "天下无双",
  "state": 0,
  "isNew": false
}
```

`state` 用于表示服务器状态，`isNew` 用于标识新服。

## Git 提交说明

项目已配置 Unity 专用 `.gitignore`，会自动排除 `Library`、`Temp`、`Logs`、`UserSettings`、IDE 缓存和自动生成的工程文件等无需提交的内容。

建议提交 `Assets`、`Packages`、`ProjectSettings`、`.gitignore` 和 `README.md`，并保留 Unity 自动生成的 `.meta` 文件，避免资源引用丢失。

常用命令：

```bash
git status
git add .
git commit -m "docs: add project README"
git push origin main
```

## 许可证

当前仓库尚未添加开源许可证。若计划公开分发或允许他人复用，请根据项目及第三方资源的授权情况补充 `LICENSE` 文件；LitJson 等第三方代码仍遵循其各自许可证。
