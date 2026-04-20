## OVERVIEW
服务接口定义项目，包含纯接口定义、常量、枚举和DTO。无任何依赖项，遵循接口隔离原则。

## STRUCTURE
```
DemoServiceInterface/
├── IDemoService.cs          # 服务接口定义（标准方法集）
└── Types.cs                 # 类型定义（当前为空）
```

## WHERE TO LOOK
| 任务 | 位置 | 说明 |
|------|------|------|
| 服务接口 | IDemoService.cs | 定义Init、InitAsync、ReInit、ReConnect、Close |
| 类型定义 | Types.cs | 应包含常量、枚举、DTO（当前为空） |

## CONVENTIONS
**接口项目的标准约定：**

1. **无依赖项**：纯接口项目，不引用任何第三方库
2. **接口命名**：I前缀 + 服务名（如IDemoService）
3. **命名空间**：与服务项目同名空间（DemoServiceInterface）

## ANTI-PATTERNS (THIS DIRECTORY)

1. **空类型文件**：Types.cs当前为空，只包含namespace
   - 违规：应包含日志关键字、枚举、常量定义
   - 推荐：将DemoService/Types.cs中的DemoServiceLogKeywordType等移至此

2. **参数模式违规**：IDemoService使用params object[]而非强类型配置
   - 违规：CLAUDE.md第9.1节建议使用IMyServiceConfig
   - 影响：类型安全性降低
   - 推荐：创建IDemoServiceConfig接口定义

## UNIQUE STYLES
- **标准服务接口**：IocName、IsConnect、Init、InitAsync、ReInit、ReConnect、Close

## COMMANDS
```bash
# 构建接口DLL
dotnet build DemoServiceInterface.csproj

# 查看生成的DLL
ls bin/Debug/net8.0-windows10.0.17763.0/
```

## NOTES
**接口定义规范：**

```csharp
public interface IDemoService
{
    string IocName { get; set; }
    bool? IsConnect { get; set; }
    bool Init(params object[] parmeters);  // 应改为：bool Init(IDemoServiceConfig config);
    Task<bool> InitAsync(params object[] parmeters);  // 应改为：Task<bool> InitAsync(IDemoServiceConfig config);
    bool ReInit();
    bool ReConnect();
    void Close();
}
```

**改进建议：**

1. 创建IDemoServiceConfig接口：string Host { get; set; }、int Port { get; set; }等
2. 将日志关键字枚举移至Types.cs
3. 添加服务相关的常量定义
