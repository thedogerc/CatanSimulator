# 殖民者游戏模拟器 - 架构说明

## 系统组件

### 1. 核心组件 (Core)
- **Game**: 游戏主控制器，管理游戏流程
- **Board**: 游戏棋盘，包含六边形和定居点
- **Player**: 玩家状态和资源
- **Hex**: 六边形地块，包含地形和点数

### 2. 行动系统 (Actions)
- **IAction**: 行动接口，定义所有行动
- **具体行动**: 建路、建定居点、升级城市

### 3. 策略系统 (Strategies)
- **IPlayerStrategy**: 策略接口
- **GreedyStrategy**: 贪婪策略（优先发展）
- **RandomStrategy**: 随机策略（随机选择）

### 4. 工厂模式 (Factories)
- **BoardFactory**: 创建不同类型的棋盘
- **ActionFactory**: 创建行动对象

### 5. 装饰器模式 (Decorators)
- **LoggingPlayerDecorator**: 为玩家添加日志功能

## 设计模式应用

### 1. 策略模式 (Strategy Pattern)
- **解决的问题**: 玩家有不同的行为方式
- **实现位置**: `Strategies/` 文件夹
- **说明**: 通过 `IPlayerStrategy` 接口，可以轻松添加新的玩家策略（如防守型、贸易型等）

### 2. 命令模式 (Command Pattern)
- **解决的问题**: 将玩家的每个动作封装成对象
- **实现位置**: `Actions/` 文件夹
- **说明**: 每个行动（建路、建定居点等）都实现 `IAction` 接口，可以统一执行、撤销和记录

### 3. 装饰器模式 (Decorator Pattern)
- **解决的问题**: 动态添加功能而不修改原有类
- **实现位置**: `Decorators/LoggingPlayerDecorator.cs`
- **说明**: `LoggingPlayerDecorator` 包装了 `Player` 类，在不修改原类的情况下添加了日志记录功能

### 4. 工厂模式 (Factory Pattern)
- **解决的问题**: 复杂对象的创建
- **实现位置**: `Factories/` 文件夹
- **说明**: `BoardFactory` 负责创建不同配置的棋盘，`ActionFactory` 负责创建行动对象

## SOLID原则应用

1. **单一职责原则**: 
   - `Player` 只负责玩家状态
   - `Board` 只负责棋盘管理
   - `Game` 只负责游戏流程

2. **开闭原则**:
   - 添加新策略只需实现 `IPlayerStrategy`
   - 添加新行动只需实现 `IAction`
   - 无需修改现有代码

3. **里氏替换原则**:
   - 所有策略类可以互相替换
   - 所有行动类可以互相替换

4. **接口隔离原则**:
   - `IAction` 只包含必要的方法
   - `IPlayerStrategy` 保持简单

5. **依赖倒置原则**:
   - 高层模块(`Game`)依赖抽象(`IPlayerStrategy`, `IAction`)
   - 不依赖具体实现

## 扩展性设计

### 如何添加新策略？
1. 在 `Strategies` 文件夹创建新类
2. 实现 `IPlayerStrategy` 接口
3. 在 `Game.Initialize()` 中使用新策略

### 如何添加新行动？
1. 在 `Actions` 文件夹创建新类
2. 实现 `IAction` 接口
3. 定义行动的成本和执行逻辑

### 如何添加新地形？
1. 在 `TerrainType` 枚举添加新类型
2. 在 `Hex.GetResourceType()` 中添加对应资源