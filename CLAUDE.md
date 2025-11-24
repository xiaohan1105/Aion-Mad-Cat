# CLAUDE.md

This file provides guidance to Claude Code (claude.ai/code) when working with code in this repository.

## 项目概述

这是一个 **Aion MMORPG 游戏服务器模拟器**项目，包含 32 个 C# 项目和 1 个 C++ 项目。项目使用 .NET Core 3.1 和 .NET 6.0 混合架构。

## 构建命令

```bash
# 构建整个解决方案
dotnet build "Aion Mad Cat.sln" --configuration Release

# 构建特定项目
dotnet build GameWorldServer/GameWorldServer.csproj --configuration Release
dotnet build AuthenticationServer/AuthenticationServer.csproj --configuration Release

# 构建 C++ RecastNavigation（需要 Visual Studio）
msbuild RecastNavigation/RecastNavigation.vcxproj /p:Configuration=Release /p:Platform=x64
```

## 运行服务器

```bash
# 启动身份验证服务器
dotnet run --project AuthenticationServer/AuthenticationServer.csproj

# 启动游戏世界服务器
dotnet run --project GameWorldServer/GameWorldServer.csproj
```

**服务器交互式命令：**
- `generate_db` - 生成数据库
- `generate_db_collection` - 生成数据库集合
- `tasks` - 查看任务列表
- `gametime` - 查看游戏时间
- `exit` - 退出服务器

## 核心架构

### 服务器组件

1. **AuthenticationServer** (`netcoreapp3.1`) - 登录认证服务
   - 处理玩家登录验证
   - 管理游戏服务器列表
   - 网络包：`CP_*`（客户端包）、`SP_*`（服务器包）

2. **GameWorldServer** (`net6.0`) - 主游戏世界服务器
   - 依赖：AiCore、Common、GeoEngine、NavEngineCore、QuestCore
   - 管理游戏逻辑、NPC、任务、地图

### 核心库

- **Common** - ORM 框架、网络层、配置系统、任务调度
  - `DbFactory`/`DbSet`/`DbQuery` - 自定义数据库 ORM
  - `TaskManager` - Cron 任务调度
  - `Crypter` - 网络加密

- **AiCore** - NPC AI 行为树系统
  - 基于 Brainiac 框架
  - Actions：`GiveExp`、`SpawnOnTarget`、`FleeFrom` 等
  - Conditions：`IsHpLowerThan`、`IsDistanceShorterThan` 等

- **GeoEngine** / **GeoEngineCore** - 地理数据和碰撞检测
  - 处理 `.geo` 文件（地图数据）

- **NavEngineCore** - 导航寻路
  - 封装 C++ RecastNavigation 库

- **QuestCore** - 任务系统核心

- **MathCore** - 3D/2D 数学运算库

### C++ 组件

**RecastNavigation** - 导航网格生成和寻路查询
- 基于 Recast/Detour 库
- 提供 C# 互操作接口

### 工具链

**编辑器（WinForms/WPF）：**
- `GameEditor` - 主游戏数据编辑器
- `LevelEditor` - 等级编辑器（WPF + MonoGame）
- `AiPatternEditor` - AI 行为模式编辑器
- `QuestPatternEditor` - 任务编辑器

**数据转换器：**
- `NpcConverter`、`QuestConverter`、`ClientLevelConverter`、`ToypetConverter`

**生成器：**
- `GeodataBuilder` - 地理数据构建
- `WorldInfoGenerator`、`ServerFilesGenerator`

## 数据库配置

默认数据库配置（`App.config`）：
- Server: `localhost`
- Database: `login`
- User: `aion` / Password: `aion`
- 支持 MySQL 和 MSSQL

## 关键技术点

**网络协议：**
- 基于 Packet opcode 路由
- 客户端包前缀 `CP_*`，服务器包前缀 `SP_*`
- 使用 `Crypter` 加密

**数据库 ORM：**
- 属性驱动映射：`[DbTable]`、`[DbColumn]`、`[DbPrimaryKey]`
- 自定义查询构建器

**AI 系统：**
- 行为树节点：Sequence、Parallel、Decorator、Action
- NPC 状态机：`CreatureAiState`、`CreatureAiEvent`

## 主要依赖

- MySql.Data (8.0.21)
- Newtonsoft.Json (12.0.3)
- MonoGame.Framework（编辑器）
- SharpGL（图形渲染）
- System.Reactive（AI 事件）
