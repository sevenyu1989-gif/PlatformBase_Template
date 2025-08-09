using Opal;
using Opal.Commands;
using Opal.Events;
using Opal.Ioc;
using Opal.Mvvm;
using Opal.Regions;
using Opal.Services.Dialogs;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Windows;

namespace DemoService.ViewModels
{
    public class DemoServiceDebugViewModel : BindableBase, INavigationAware
    {
        private readonly IDialogService dialogService;
        private readonly IEventAggregator eventAggregator;

        #region Binding

        #endregion
        public DemoServiceDebugViewModel(IContainerProvider containerProvider)
        {
            this.dialogService = containerProvider.Resolve<IDialogService>();
            this.eventAggregator = containerProvider.Resolve<IEventAggregator>();
        }

        private DelegateCommand? _SaveCfgCommand;
        public DelegateCommand SaveCfgCommand => _SaveCfgCommand ??= new DelegateCommand(ExecuteSaveCfgCommand);

        void ExecuteSaveCfgCommand()
        {
            //建议弹窗交互可以使用内置窗口
            if (ServiceMessageHelper.ServiceConfirm("提示", "确认保存?", "取消", "确定") == ButtonResult.Yes)
                ServiceMessageHelper.ServiceAlert("提示", "配置已保存", "确定");
            else
                return;

            //保存配置...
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
                    requestedCulture = "pack://application:,,,/DemoService;component/Resources/zh-cn.xaml";
                    break;
                case "en-US":
                    requestedCulture = "pack://application:,,,/DemoService;component/Resources/en-us.xaml";
                    break;
                case "vn-VN":
                    requestedCulture = "pack://application:,,,/DemoService;component/Resources/vn-vn.xaml";
                    break;
                default:
                    break;
            }
            ResourceDictionary resourceDictionary = dictionaryList.FirstOrDefault(d => d.Source.OriginalString.Equals(requestedCulture))!;
            Application.Current.Resources.MergedDictionaries.Remove(resourceDictionary);
            Application.Current.Resources.MergedDictionaries.Add(resourceDictionary);

            //业务
            //...
        }
    }
}
