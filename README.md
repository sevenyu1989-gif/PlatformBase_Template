# PlatformBase Template

基于 .NET 8 和 WPF 的平台应用程序模板，使用 Opal 框架实现模块化架构。支持动态加载服务模块，内置日志服务和串口通信服务。

## 项目结构

```
PlatformBase_Template/
├── PlatformBase/                    # 主应用程序
│   ├── App.xaml                      # 应用程序入口
│   ├── App.config                    # 模块加载配置
│   ├── Views/                        # 视图层
│   └── ViewModels/                   # 视图模型层
├── LogService/                      # 日志服务实现
├── LogServiceInterface/             # 日志服务接口
├── SerialPort_CommService/          # 串口通信服务实现
├── SerialPort_CommInterface/         # 串口通信服务接口
├── DemoService/                     # 示例服务（参考模板）
└── DemoServiceInterface/            # 示例服务接口
```

## 技术栈

- **框架**: .NET 8.0 (Windows 10.0.17763.0)
- **UI**: WPF
- **架构**: Opal (基于 Prism 的模块化框架)
- **依赖注入**: DryIoc
- **日志**: LogService
- **UI 组件**: MaterialDesignThemes
- **工具**: AutoMapper

## 开发环境

- Visual Studio 2022 或更高版本
- .NET 8.0 SDK
- Windows 10/11

## 快速开始

### 1. 克隆项目

```bash
git clone https://github.com/sevenyu1989-gif/PlatformBase_Template.git
cd PlatformBase_Template
```

### 2. 打开解决方案

使用 Visual Studio 打开 `PlatformBase_Template.sln`

### 3. 还原依赖

在 Visual Studio 中，右键解决方案 → 还原 NuGet 程序包

或使用命令行：

```bash
dotnet restore
```

### 4. 编译运行

选择配置（Debug 或 Release），按 F5 或点击"开始"按钮

## 模块配置

模块加载通过 `PlatformBase/App.config` 配置：

```xml
<modules>
    <module assemblyFile="LogService.dll"
             moduleType="LogService.LogServiceModule, LogService"
             moduleName="LogService"
             startupLoaded="True" />
    <module assemblyFile="SerialPort_CommService.dll"
             moduleType="SerialPort_CommService.SerialPort_CommModule, SerialPort_CommService"
             moduleName="SerialPort_Comm"
             startupLoaded="True" />
</modules>
```

配置说明：
- `assemblyFile`: 模块 DLL 文件名
- `moduleType`: 模块类完整名称（命名空间.类名, 程序集名）
- `moduleName`: 模块名称（唯一标识）
- `startupLoaded`: 是否启动时自动加载

## 内置服务

### 日志服务 (LogService)

提供统一的日志记录功能，支持多级别日志、文件输出、控制台输出。

**使用方式：**

```csharp
// 解析服务
var logService = containerProvider.Resolve<ILogService>();

// 记录日志
logService.LogInfo("MyService", "服务已启动");
logService.LogError("MyService", "操作失败", exception);
logService.LogDebug("MyService", "调试信息");
logService.LogWarn("MyService", "警告信息");
logService.LogFatal("MyService", "致命错误", exception);
logService.LogException("MyService", "发生异常", exception);
```

**配置文件：** `LogService/LogServiceConfig.config`

### 串口通信服务 (SerialPort_CommService)

提供串口通信功能，支持同步/异步发送接收。

**使用方式：**

```csharp
// 解析服务（根据 IocName）
var serialPortService = containerProvider.Resolve<ISerialPortService>("SerialPort1");

// 初始化
serialPortService.Init("COM1", 9600, Parity.None, StopBits.One, 8, 1);

// 发送数据
byte[] data = new byte[] { 0x01, 0x02, 0x03 };
serialPortService.SendData(data);

// 接收数据（订阅事件）
serialPortService.DataReceived += (sender, data) => {
    // 处理接收的数据
};

// 获取配置
var config = serialPortService.GetConfig();
```

**配置文件：** `SerialPort_CommService/SerialPort_CommConfig.config`

## 创建新模块

参考 `DemoService` 和 `DemoServiceInterface` 项目创建新的服务模块。

### 步骤：

1. **创建接口项目**（ServiceInterface）
   - 定义服务接口
   - 定义配置类和类型

2. **创建服务项目**（Service）
   - 实现 `IModule` 接口
   - 在 `RegisterTypes` 中注册服务和视图
   - 在 `OnInitialized` 中初始化服务

3. **添加模块配置**
   - 在 `App.config` 中添加模块配置
   - 确保服务 DLL 在运行时可访问

4. **实现调试页面**（可选）
   - 创建 View 和 ViewModel
   - 实现服务测试和状态监控

### 模块模板示例：

```csharp
public class MyServiceModule : IModule
{
    public void RegisterTypes(IContainerRegistry containerRegistry)
    {
        // 加载多语言资源
        Application.Current.Resources.MergedDictionaries.Add(
            new ResourceDictionary { Source = new Uri("pack://application:,,,/MyService;component/Resources/zh-cn.xaml") });

        // 注册调试页面
        containerRegistry.RegisterForNavigation<MyServiceDebugView, MyServiceDebugViewModel>();

        // 加载配置并注册服务实例
        var config = ServiceConfig.LoadConfig();
        foreach (var item in config.Items)
        {
            var service = new MyService((IContainerProvider)containerRegistry);
            service.IocName = item.IocName;
            containerRegistry.RegisterInstance(typeof(IMyService), service, service.IocName);
        }
    }

    public void OnInitialized(IContainerProvider containerProvider)
    {
        var config = ServiceConfig.LoadConfig();
        foreach (var item in config.Items)
        {
            var service = containerProvider.Resolve<IMyService>(item.IocName);
            var serviceConfig = new MyServiceConfig
            {
                // 设置配置参数
            };

            if (!service.Init(serviceConfig))
            {
                LogServiceAgent.LogError("MyService", $"服务 {service.IocName} 初始化失败");
            }
        }
    }
}
```

## 命名规范

- **文件名**: PascalCase (如 `MyServiceView.xaml`)
- **类名**: PascalCase (如 `MyService`)
- **方法名**: PascalCase (如 `GetUsers`)
- **局部变量**: camelCase (如 `currentUser`)
- **私有字段**: _camelCase (如 `_userService`)
- **接口**: I 前缀 (如 `IMyService`)

## 版本管理

- AssemblyVersion: 10.0.0.0 (固定)
- FileVersion: 自动递增
- InformationalVersion: AssemblyVersion_FileVersion

## 部署

### Debug 部署

输出目录：`bin\Debug\net8.0-windows10.0.17763.0`

### Release 部署

输出目录：`bin\Release\net8.0-windows10.0.17763.0`

部署文件清单：
- PlatformBase.exe
- Opal.dll
- LogService.dll
- LogServiceInterface.dll
- SerialPort_CommService.dll
- SerialPort_CommInterface.dll
- 其他依赖 DLL
- 配置文件 (*.config)

## 故障排查

### 模块加载失败

**症状：** `Opal.Modularity.ModuleTypeLoadingException`

**解决方案：**
1. 检查 `App.config` 中的模块配置是否正确
2. 确认服务 DLL 在运行目录中
3. 检查模块类名和命名空间是否正确
4. 查看日志文件获取详细错误信息

### 串口通信异常

**症状：** 串口打开失败或通信错误

**解决方案：**
1. 确认串口名称正确（如 COM1, COM2）
2. 检查串口是否被其他程序占用
3.aria 查看系统设备管理器中的串口状态
4. 检查串口配置参数（波特率、数据位等）

### 日志服务异常

**症状：** 日志未记录或文件未生成

**解决方案：**
1. 检查 `LogServiceConfig.config` 配置
2. 确认日志输出目录存在且有写入权限
3. 检查日志级别设置
4. 查看全局异常日志

## 贡献指南



1. Fork 本项目
2. 创建功能分支 (`git checkout -b feature/新功能`)
3. 提交更改 (`git commit -m '添加新功能'`)
4. 推送到分支 (`git push origin feature/新功能`)
5. 创建 Pull Request

## 许可证

本项目仅供内部使用

## 联系方式

- GitHub: https://github.com/sevenyu1989-gif/PlatformBase_Template
- Issues: https://github.com/sevenyu1989-gif/PlatformBase_Template/issues

## 更新日志

### v10.0
- 初始版本发布
- 集成 LogService 模块
- 集成 SerialPort_CommService 模块
- 添加 MaterialDesignThemes UI 支持
- 实现模块化架构
