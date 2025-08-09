using Opal.Ioc;
using Opal.Mvvm;
using Opal.Regions;
using System;
using System.Collections.Generic;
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
        #endregion
        public LeftDrawerViewModel(IContainerProvider containerProvider)
        {
            //版本号  
            var version = Assembly.GetExecutingAssembly()?.GetName()?.Version;
            SoftwareVersion = version?.ToString() ?? "Unknown Version";
            //版本编译时间  
            SoftwareCreateTime = System.IO.File.GetLastWriteTime(this.GetType().Assembly.Location).ToString();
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
