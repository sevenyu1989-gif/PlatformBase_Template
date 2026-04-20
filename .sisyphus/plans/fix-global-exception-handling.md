# Plan: 修复全局异常处理中的阻塞式MessageBox

## OVERVIEW
修复 `PlatformBase/App.xaml.cs` 中全局异常处理使用的阻塞式 `MessageBox.Show`。根据 CLAUDE.md 第138行规范，必须使用非阻塞的通知服务替代阻塞式弹窗。

## TODOs

- [x] 分析当前异常处理代码 - 识别使用 `MessageBox.Show` 的代码位置
- [x] 查找现有的非阻塞通知服务或创建新的通知服务接口
- [ ] 创建 NotifyService 类 - 提供非阻塞通知功能
- [ ] 修改 App.xaml.cs 中的 HandleException 方法 - 替换 MessageBox.Show 为 NotifyService.ShowError
- [ ] 测试异常处理流程 - 确保非阻塞通知正常工作
- [ ] 验证没有引入新的阻塞调用
- [ ] 提交修复

## CONTEXT
根据 AGENTS.md 分析发现的反模式：
1. **阻塞式全局异常处理**：App.xaml.cs行163使用`MessageBox.Show`
2. **违规**：CLAUDE.md第138行明确禁止在全局异常处理中使用阻塞式弹窗

## SUCCESS CRITERIA
1. 不再使用阻塞式 `MessageBox.Show` 显示错误
2. 异常信息通过非阻塞方式通知用户
3. 日志记录功能保持不变
4. 异常处理流程完整，没有破坏现有功能

## NOTES
- 当前文件：`G:\AI_Project\OpenCodeProject\PlatformNet8\Template\PlatformBase\App.xaml.cs`
- 违规代码位于 `HandleException` 方法中
- 需要保持向后兼容性