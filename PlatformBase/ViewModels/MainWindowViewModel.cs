using Opal;
using Opal.Commands;
using Opal.Events;
using Opal.Ioc;
using Opal.Mvvm;
using PlatformBase.Event;
using System;
using System.Collections.Generic;
using System.Configuration;
using System.Diagnostics;
using System.Linq;
using System.Reflection;
using System.Text;
using System.Threading.Tasks;

namespace PlatformBase.ViewModels
{
    public class MainWindowViewModel : BindableBase
    {
        private readonly IEventAggregator eventAggregator;

        #region Binding
        private string _MainWindowTitle = string.Empty;
        public string MainWindowTitle
        {
            get { return _MainWindowTitle; }
            set { SetProperty(ref _MainWindowTitle, value); }
        }
        private bool _LeftDrawerOpen;
        public bool LeftDrawerOpen
        {
            get { return _LeftDrawerOpen; }
            set
            {
                SetProperty(ref _LeftDrawerOpen, value);
                eventAggregator.GetEvent<NavigateSyncUpEvent>().Publish(new NavigateSyncModel() { IsOpen = value, Fliter = "NavigateSync" });
            }
        }
        #endregion

        public MainWindowViewModel(IContainerProvider containerProvider)
        {
            this.eventAggregator = containerProvider.Resolve<IEventAggregator>();

            MainWindowTitle = $"COWAIN_{FileVersionInfo.GetVersionInfo(Assembly.GetExecutingAssembly().Location).FileVersion}_{System.IO.File.GetLastWriteTime(this.GetType().Assembly.Location):yyMMdd}";
            //注册打开导航栏同步事件
            eventAggregator.GetEvent<NavigateSyncDownEvent>().Subscribe(x => { LeftDrawerOpen = x.IsOpen; }, ThreadOption.UIThread, true, x => x.Fliter.Equals("NavigateSync"));
        }

    }

}
