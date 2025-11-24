# Aion Mad Cat

Aion MMORPG 游戏服务器模拟器，包含 32 个 C# 项目和 1 个 C++ 项目。

## 项目概述

这是一个完整的 Aion 游戏服务端实现，采用 .NET Core 3.1 和 .NET 6.0 混合架构。

### 核心服务器

| 项目 | 框架 | 说明 |
|------|------|------|
| AuthenticationServer | .NET Core 3.1 | 登录认证服务器 |
| GameWorldServer | .NET 6.0 | 游戏世界服务器 |

### 核心库

| 项目 | 说明 |
|------|------|
| Common | ORM 框架、网络层、配置系统、任务调度 |
| AiCore | NPC AI 行为树系统（基于 Brainiac） |
| GeoEngine / GeoEngineCore | 地理数据和碰撞检测 |
| NavEngineCore | 导航寻路（封装 RecastNavigation） |
| QuestCore | 任务系统 |
| MathCore | 3D/2D 数学运算 |

### 编辑器工具

| 项目 | 类型 | 说明 |
|------|------|------|
| GameEditor | WinForms | 主游戏数据编辑器 |
| LevelEditor | WPF + MonoGame | 等级编辑器 |
| AiPatternEditor | WinForms | AI 行为模式编辑器 |
| QuestPatternEditor | WinForms | 任务编辑器 |

### 数据转换工具

- NpcConverter - NPC 数据转换
- QuestConverter - 任务数据转换
- ClientLevelConverter - 客户端等级转换
- GeodataBuilder - 地理数据构建
- WorldInfoGenerator - 世界信息生成
- ServerFilesGenerator - 服务器文件生成

## 构建

### 要求

- Visual Studio 2022
- .NET 6.0 SDK
- .NET Core 3.1 SDK（部分项目）

### 构建命令

```bash
# 构建整个解决方案
dotnet build "Aion Mad Cat.sln" --configuration Release

# 构建特定项目
dotnet build GameWorldServer/GameWorldServer.csproj --configuration Release
dotnet build AuthenticationServer/AuthenticationServer.csproj --configuration Release
```

### 构建 C++ 组件（RecastNavigation）

```bash
msbuild RecastNavigation/RecastNavigation.vcxproj /p:Configuration=Release /p:Platform=x64
```

## 运行

### 启动服务器

```bash
# 启动身份验证服务器
dotnet run --project AuthenticationServer/AuthenticationServer.csproj

# 启动游戏世界服务器
dotnet run --project GameWorldServer/GameWorldServer.csproj
```

### 服务器控制台命令

| 命令 | 说明 |
|------|------|
| `generate_db` | 生成数据库 |
| `generate_db_collection` | 生成数据库集合 |
| `tasks` | 查看任务列表 |
| `gametime` | 查看游戏时间 |
| `exit` | 退出服务器 |

## 数据库配置

默认配置（`App.config`）：

```
Server: localhost
Port: 3306
Database: login
User: aion
Password: aion
```

支持 MySQL 和 MSSQL。

## 架构说明

### 网络协议

- 基于 Packet opcode 路由
- 客户端包前缀：`CP_*`
- 服务器包前缀：`SP_*`
- 使用 `Crypter` 进行网络加密

### 数据库 ORM

自定义 ORM 框架，使用属性驱动映射：

```csharp
[DbTable("accounts")]
public class Account
{
    [DbPrimaryKey]
    [DbColumn("id")]
    public int Id { get; set; }

    [DbColumn("username")]
    public string Username { get; set; }
}
```

### AI 系统

基于 Brainiac 行为树框架：

- **节点类型**：Sequence、Parallel、Decorator、Action
- **Actions**：GiveExp、SpawnOnTarget、FleeFrom 等
- **Conditions**：IsHpLowerThan、IsDistanceShorterThan 等
- **状态机**：CreatureAiState、CreatureAiEvent

## 主要依赖

- MySql.Data (8.0.21)
- Newtonsoft.Json (12.0.3)
- MonoGame.Framework
- SharpGL
- System.Reactive

## 注意事项

由于 GitHub 文件大小限制，以下大型数据文件未包含在仓库中：

- `GameWorldServer/Data/Templates/Npcs/npcs.xml` (1.1 GB)
- `GameWorldServer/Data/Templates/Items/items_*.xml`
- `GameWorldServer/Data/Geo/meshs.geo` (392 MB)
- `PacketSamurai_4.9/*.zip`

如需这些文件，请单独获取。

## License

本项目仅供学习和研究使用。
