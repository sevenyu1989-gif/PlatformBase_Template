## OVERVIEW
服务模块示例，展示如何实现Opal框架的IModule接口、服务标准和调试页面模式。

## STRUCTURE
```
DemoService/
├── DemoServiceModule.cs     # 模块注册类（实现IModule）
├── DemoServiceConfig.config # 服务配置文件
├── Services/               # 服务实现
│   ├── DemoService.cs       # 服务主体（实现IDemoService）
│   └── ServiceConfig.cs     # 配置读写类
├── Viewmodels/            # 调试页面视图模型（命名违规）
│   └── DemoServiceDebugViewModel.cs
├── Views/                 # 调试页面视图
│   └── DemoServiceDebugView.xaml
├── Resources/              # 多语言资源
│   ├── zh-cn.xaml
│   ├── en-us.xaml
│   └── vn-vn.xaml
├── Types.cs               # 日志关键字定义
└── DemoService.csproj       # 项目文件（含复杂的构建事件）
```

## WHERE TO LOOK
| 任务 | 位置 | 说明 |
|------|------|------|
| 模块注册 | DemoServiceModule.cs | RegisterTypes注册服务，OnInitialized初始化 |
| 服务实现 | Services/DemoService.cs | 使用[ServiceStander]等属性标记 |
| 配置读取 | Services/ServiceConfig.cs | LoadConfig静态方法加载配置 |
| 调试页面 | Views/DemoServiceDebugView.xaml | 通过IRegionManager注册到导航 |

## CONVENTIONS
**此模块的特有约定：**

1. **目录命名违规**：Viewmodels应为ViewModels（PascalCase）
2. **资源加载**：在RegisterTypes中加载Resources/x.xaml到MergedDictionaries
3. **服务实例化**：使用ServiceConfig.LoadConfig()读取配置，循环创建多个实例
4. **iocName唯一性**：每个实例必须有唯一的iocName属性

## ANTI-PATTERNS (THIS DIRECTORY)

1. **目录命名违规**：Viewmodels/应为ViewModels/
   - 影响：与PlatformBase/ViewModels/不一致
   - 推荐：重命名目录

2. **复杂构建脚本**：DemoService.csproj包含100+行内联批处理
   - 位置：PreBuild和PostBuild事件
   - 影响：维护困难，应提取为独立脚本

## UNIQUE STYLES
- **多实例配置**：支持通过iocName配置多个相同服务的不同实例
- **调试页面模式**：每个服务都提供DebugView/DebugViewModel用于调试
- **日志关键字集中管理**：Types.cs定义DemoServiceLogKeywordType枚举

## COMMANDS
```bash
# 构建服务DLL
dotnet build DemoService.csproj

# 查看生成的DLL文件
ls bin/Debug/net8.0-windows10.0.17763.0/
```

## NOTES
**模块生命周期：**

1. **RegisterTypes阶段**：加载资源字典，注册调试页面导航，读取配置但暂不初始化
2. **OnInitialized阶段**：解析配置项，为每个实例创建服务对象并调用Init()
3. **服务属性**：使用[ServiceStander]、[ServiceIocName]、[ServiceInitStatus]等标记
