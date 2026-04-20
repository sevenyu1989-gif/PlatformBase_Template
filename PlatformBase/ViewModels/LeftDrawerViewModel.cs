using Opal.Ioc;
using Opal.Mvvm;
using Opal.Regions;
using System;
using System.Collections.ObjectModel;
using System.Diagnostics;
using System.Linq;
using System.Reflection;

namespace PlatformBase.ViewModels
{
    public class LeftDrawerViewModel : BindableBase, INavigationAware
    {
        #region Binding  
        private string _SoftwareVersion = string.Empty;
        public string SoftwareVersion
        {
            get { return _SoftwareVersion; }
            set { SetProperty(ref _SoftwareVersion, value); }
        }
        private string _SoftwareCreateTime = string.Empty;
        public string SoftwareCreateTime
        {
            get { return _SoftwareCreateTime; }
            set { SetProperty(ref _SoftwareCreateTime, value); }
        }

        private ObservableCollection<string> _MenuItems = new ObservableCollection<string>();
        public ObservableCollection<string> MenuItems
        {
            get { return _MenuItems; }
            set { SetProperty(ref _MenuItems, value); }
        }
        #endregion
        public LeftDrawerViewModel(IContainerProvider containerProvider)
        {
            //版本号
            var assembly = Assembly.GetExecutingAssembly().Location;
            if (!string.IsNullOrEmpty(assembly))
            {
                SoftwareVersion = FileVersionInfo.GetVersionInfo(assembly).FileVersion ?? "0.0.0.0";
            }
            //版本编译时间
            var assemblyLocation = this.GetType().Assembly.Location;
            if (!string.IsNullOrEmpty(assemblyLocation))
            {
                SoftwareCreateTime = System.IO.File.GetLastWriteTime(assemblyLocation).ToString();
            }

            // 初始化菜单项
            MenuItems = new ObservableCollection<string> {
                "主页",
                "设置",
                "关于",
                "调试串口"
            };
        }

        public void OnNavigatedTo(NavigationContext navigationContext)
        {

        }

        public bool IsNavigationTarget(NavigationContext navigationContext)
        {
            return true;
        }

        public void OnNavigatedFrom(NavigationContext navigationContext)
        {

        }
    }
}
