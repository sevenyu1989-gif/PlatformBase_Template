using Opal.Commands;
using Opal.Events;
using Opal.Ioc;
using Opal.Mvvm;
using Opal.Regions;
using PlatformBase.Common.Models;
using PlatformBase.Views;
using System.Collections.ObjectModel;
using SerialPort_CommInterface;

namespace PlatformBase.ViewModels
{
    public class IndexViewModel : BindableBase, INavigationAware
    {
        private MenuBar CurrentSubView { get; set; }

        private readonly IRegionManager regionManager;

        public ObservableCollection<MenuBar> SettingMenuBars { get; set; } = new ObservableCollection<MenuBar>();
        public IndexViewModel(IContainerProvider containerProvider)
        {
            regionManager = containerProvider.Resolve<IRegionManager>();

            // 检查串口服务是否已注册（使用特定的IocName检查） "SerialPort1"
            if (containerProvider.IsRegistered<ISerialPortService>())
            {
                SettingMenuBars.Add(new MenuBar() { Icon = "AlphaABoxOutline", Title = "调试串口", LanguageKey = "SerialPortDebug", NameSpace = "SerialPortDebugView" });
            }
        }

        private DelegateCommand<MenuBar> _NavigateCommand;
        public DelegateCommand<MenuBar> NavigateCommand =>
            _NavigateCommand ?? (_NavigateCommand = new DelegateCommand<MenuBar>(ExecuteNavigateCommand));

        void ExecuteNavigateCommand(MenuBar parameter)
        {
            if (parameter == null) return;
            if (CurrentSubView != null && parameter.NameSpace == CurrentSubView.NameSpace) return;

            regionManager.RequestNavigate("SettingViewRegion", parameter.NameSpace, x =>
            {
                if (x.Result.HasValue && (bool)x.Result)
                {
                    if (CurrentSubView != null)
                        CurrentSubView.IsShow = false;
                    CurrentSubView = parameter;
                    CurrentSubView.IsShow = true;
                }
            });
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
            if (CurrentSubView == null)
                regionManager.RequestNavigate("IndexRegion", nameof(IndexView), x =>
                {
                    if (x.Result.HasValue && (bool)x.Result)
                    {
                        CurrentSubView = SettingMenuBars.Where(v => v.NameSpace == nameof(IndexView)).FirstOrDefault();
                        CurrentSubView.IsShow = true;
                    }
                });
            else
                regionManager.RequestNavigate("IndexRegion", CurrentSubView.NameSpace);
        }
    }
}
