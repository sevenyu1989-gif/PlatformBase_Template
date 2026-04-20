using AutoMapper;
using LogService.Common;
using LogServiceInterface;
using MaterialDesignThemes.Wpf;
using Microsoft.Win32;
using Opal;
using Opal.Commands;
using Opal.Ioc;
using Opal.Mvvm;
using Opal.Regions;
using System.IO;
using System.Reflection.Metadata;
using System.Windows;

namespace LogService.ViewModels
{
    public class LogServiceDebugViewModel : BindableBase, INavigationAware
    {
        private readonly IMapper mapper;
        private readonly LogService logService;
        private readonly ISnackbarMessageQueue snackbarMessageQueue;

        private LogConfigGroupModel _LogConfigGroup = new LogConfigGroupModel();
        public LogConfigGroupModel LogConfigGroup
        {
            get { return _LogConfigGroup; }
            set { SetProperty(ref _LogConfigGroup, value); }
        }


        public LogServiceDebugViewModel(IContainerProvider containerProvider)
        {
            this.mapper = containerProvider.Resolve<IMapper>();
            this.logService = containerProvider.Resolve<ILogService>() as LogService;
            this.snackbarMessageQueue = containerProvider.Resolve<ISnackbarMessageQueue>();
        }

        private DelegateCommand _ChoseAllLogsFilePathCommand;
        public DelegateCommand ChoseAllLogsFilePathCommand =>
            _ChoseAllLogsFilePathCommand ?? (_ChoseAllLogsFilePathCommand = new DelegateCommand(ExecuteChoseAllLogsFilePathCommand));

        void ExecuteChoseAllLogsFilePathCommand()
        {
            var folderPath = LogConfigGroup.FilePath;
            if (!string.IsNullOrWhiteSpace(folderPath) && !Path.IsPathRooted(folderPath))
            {
                folderPath = Path.GetFullPath(folderPath);
            }
            //打开文件夹选择对话框
            var dialog = new OpenFolderDialog()
            {
                Title = Application.Current.TryFindResource("LogService_ChoseFolder")?.ToString() ?? "请选择日志文件存储路径",
                InitialDirectory = folderPath
            };
            var ret = dialog.ShowDialog();
            if (ret == true)
            {
                LogConfigGroup.FilePath = dialog.FolderName;
            }
        }

        private DelegateCommand _SaveCommand;
        public DelegateCommand SaveCommand =>
            _SaveCommand ?? (_SaveCommand = new DelegateCommand(ExecuteSaveCommand));

        void ExecuteSaveCommand()
        {
            //检查文件夹
            if (!Directory.Exists(LogConfigGroup.FilePath)) Directory.CreateDirectory(LogConfigGroup.FilePath);
            LogConfigGroup.LogConfigs.ToList().ForEach(x => { if (!Directory.Exists(x.FilePath)) Directory.CreateDirectory(x.FilePath); });

            LogServiceConfigurationStore store = new LogServiceConfigurationStore();
            if (logService.LogCfg.FilePath != LogConfigGroup.FilePath)
                LogServiceAgent.LogInfo(LogServiceKeyword.All, $"总日志记录路径从{logService.LogCfg.FilePath}修改为{LogConfigGroup.FilePath}");

            store.SaveAllLogCfg(LogConfigGroup.FilePath, LogConfigGroup.GenerateMode, LogConfigGroup.ControlFileQuantity, LogConfigGroup.LogFileNameFormat);
            foreach (var item in LogConfigGroup.LogConfigs)
            {
                var configFile = logService.LogCfg.LogConfigs.FirstOrDefault(x => x.Name == item.Name);
                if (configFile != null)
                {
                    if (configFile.FilePath != item.FilePath)
                        LogServiceAgent.LogInfo(LogServiceKeyword.All, $"日志记录路径从{configFile.FilePath}修改为{item.FilePath}");
                }
                string keyword = string.Join(",", item.Keyword);
                string csvHeader = string.Join(",", item.CsvHeader);
                store.SaveLogCfg(item.Name, keyword, item.FilePath, item.GenerateMode, item.FileType, item.ControlFileQuantity, item.LogFileNameFormat, csvHeader);
            }

            mapper.Map(LogConfigGroup, logService.LogCfg);
            //提示保存成功
            snackbarMessageQueue.Enqueue(Application.Current.TryFindResource("LogService_ChoLogService_SaveSuccessseFolder")?.ToString() ?? "日志配置已保存成功");
        }

        private DelegateCommand<LogConfigModel> _ChoseLogFilePathCommand;
        public DelegateCommand<LogConfigModel> ChoseLogFilePathCommand =>
            _ChoseLogFilePathCommand ?? (_ChoseLogFilePathCommand = new DelegateCommand<LogConfigModel>(ExecuteChoseLogFilePathCommand));

        void ExecuteChoseLogFilePathCommand(LogConfigModel parameter)
        {
            var folderPath = parameter.FilePath;
            if (!string.IsNullOrWhiteSpace(folderPath) && !Path.IsPathRooted(folderPath))
            {
                folderPath = Path.GetFullPath(folderPath);
            }
            //打开文件夹选择对话框
            var dialog = new OpenFolderDialog()
            {
                Title = Application.Current.TryFindResource("LogService_ChoseFolder")?.ToString() ?? "请选择日志文件存储路径",
                InitialDirectory = folderPath
            };
            var ret = dialog.ShowDialog();
            if (ret == true)
            {
                parameter.FilePath = dialog.FolderName;
            }
        }

        public bool IsNavigationTarget(NavigationContext navigationContext)
        {
            return true;
        }

        public void OnNavigatedFrom(NavigationContext navigationContext)
        {

        }

        public void OnNavigatedTo(NavigationContext navigationContext)
        {
            //多语言切换
            List<ResourceDictionary> dictionaryList = new List<ResourceDictionary>();
            foreach (ResourceDictionary dictionary in Application.Current.Resources.MergedDictionaries)
            {
                if (dictionary.Source != null)
                {
                    dictionaryList.Add(dictionary);
                }
            }
            string requestedCulture = "";
            switch (System.Threading.Thread.CurrentThread.CurrentUICulture.ToString())
            {
                case "zh-CN":
                    requestedCulture = "pack://application:,,,/LogService;component/Resources/zh-cn.xaml";
                    break;
                case "en-US":
                    requestedCulture = "pack://application:,,,/LogService;component/Resources/en-us.xaml";
                    break;
                case "vn-VN":
                    requestedCulture = "pack://application:,,,/LogService;component/Resources/vn-vn.xaml";
                    break;
                default:
                    break;
            }
            ResourceDictionary resourceDictionary = dictionaryList.FirstOrDefault(d => d.Source.OriginalString.Equals(requestedCulture));
            Application.Current.Resources.MergedDictionaries.Remove(resourceDictionary);
            Application.Current.Resources.MergedDictionaries.Add(resourceDictionary);

            mapper.Map(logService.LogCfg, LogConfigGroup);
        }
    }
}
