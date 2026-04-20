using DryIoc;
using LogService.ViewModels;
using LogService.Views;
using LogServiceInterface;
using Opal;
using Opal.Ioc;
using Opal.Modularity;
using System.Windows;

namespace LogService
{
    public class LogServiceModule : IModule
    {
        public void OnInitialized(IContainerProvider containerProvider)
        {
            LogServiceConfig logServiceDateTimeConfig = new LogServiceConfig();
            var cfgFile = logServiceDateTimeConfig.LoadConfigFromFile();
            if (cfgFile != null)
            {
                ILogService logService = containerProvider.Resolve<ILogService>();
                LogConfigGroup logConfigGroup = new LogConfigGroup()
                {
                    FilePath = cfgFile.FilePath,
                    GenerateMode = cfgFile.GenerateMode,
                    ControlFileQuantity = cfgFile.ControlFileQuantity,
                    LogFileNameFormat = cfgFile.LogFileNameFormat,
                };
                foreach (LogServiceConfigurationElement cfgFileItem in cfgFile.LogCfgs)
                {
                    LogConfig logConfig = new LogConfig();
                    logConfig.Name = cfgFileItem.Name;
                    cfgFileItem.Keyword?.Split(',').ToList().ForEach(x => logConfig.Keyword.Add(x.Trim()));
                    logConfig.FilePath = cfgFileItem.FilePath;
                    logConfig.GenerateMode = cfgFileItem.GenerateMode;
                    logConfig.LogFileType = cfgFileItem.FileType;
                    logConfig.ControlFileQuantity = cfgFileItem.ControlFileQuantity;
                    logConfig.LogFileNameFormat = cfgFileItem.LogFileNameFormat;
                    cfgFileItem.CsvHeader?.Split(',').ToList().ForEach(x => logConfig.CsvHeader.Add(x.Trim()));
                    logConfigGroup.LogConfigs.Add(logConfig);
                }
                //初始化
                var result = logService.Init(logConfigGroup);
                if (!result)
                {
                    ServiceMessageHelper.ServiceAlert("严重错误", $"日志服务初始化失败");
                }
            }
        }

        public void RegisterTypes(IContainerRegistry containerRegistry)
        {
            //加载多语言资源
            Application.Current.Resources.MergedDictionaries.Add(new ResourceDictionary() { Source = new Uri("pack://application:,,,/LogService;component/Resources/zh-cn.xaml") });
            Application.Current.Resources.MergedDictionaries.Add(new ResourceDictionary() { Source = new Uri("pack://application:,,,/LogService;component/Resources/en-us.xaml") });
            Application.Current.Resources.MergedDictionaries.Add(new ResourceDictionary() { Source = new Uri("pack://application:,,,/LogService;component/Resources/vn-vn.xaml") });

            containerRegistry.RegisterSingleton<ILogService, LogService>();
            containerRegistry.RegisterForNavigation<LogServiceDebugView, LogServiceDebugViewModel>();
        }
    }
}
