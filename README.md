# PlatformBase Template

基于 .NET 8 和 WPF 的平台应用程序模板，使用 Opal 框架实现模块化架构。支持动态加载服务模块，内置日志服务和串口通信服务。

## 项目结构

```
PlatformBase_Template/
├── PlatformBase/                    # 主应用程序
├── LogService/                      # 日志服务
├── SerialPort_CommService/          # 串口通信服务
└── DemoService/                     # 示例服务（参考模板）
```

## 技术栈

- .NET 8.0 (Windows 10.0.17763.0)
- WPF + MaterialDesignThemes
- Opal 框架（模块化架构）
- DryIoc 依赖注入

## 快速开始

1. 克隆使用 `PlatformBase_Template.sln`
2. 还原 NuGet 程序包
3. 配置 `App.config` 中的模块加载
4. 编译运行

## 模块配置

在 `PlatformBase/App.config` 中配置模块：

```xml
<modules>
    <module assemblyFile="LogService.dll"
             moduleType="LogService.LogServiceModule, LogService"
             moduleName="LogService"
             startupLoaded="True" />
</modules>
```

## 使用服务

### 日志服务

```csharp
var logService = containerProvider.Resolve<ILogService>();
logService.LogInfo("MyService", "服务已启动");
logService.LogError("MyService", "操作失败", exception);
```

### 串口服务

```csharp
var serialPort = containerProvider.Resolve<ISerialPortService>("SerialPort1");
serialPort.Init("COM1", 9600, Parity.None, StopBits.One, 8, 1);
serialPort.SendData(new byte[] { 0x01, 0x02 });
```

## 创建新模块

参考 `DemoService` 项目：

1. 创建接口项目（ServiceInterface）
2. 创建服务项目（Service），实现 `IModule`
3. 在 `App.config` 添加模块配置
4. 确保 DLL 在运行目录

## 命名规范

- 类/方法：PascalCase（如 `GetUser`）
- 变量：camelCase（如 `currentUser`）
- 私有字段：_camelCase（如 `_userService`）
- 接口：I 前缀（如 `IMyService`）

## 部署

输出目录：`bin\{Debug|Release}\net8.0-windows10.0.17763.0`

部署所需文件：
- PlatformBase.exe
- Opal.dll
- 各服务模块 DLL
- 配置文件 (*.config)

## 更新日志

### v10.0
- 初始版本发布
- 集成日志服务和串口通信服务
