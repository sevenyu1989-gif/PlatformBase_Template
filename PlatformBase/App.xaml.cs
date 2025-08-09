using DryIoc;
using Opal;
using Opal.Ioc;
using Opal.Modularity;
using Opal.Regions;
using PlatformBase.ViewModels;
using PlatformBase.Views;
using System.Configuration;
using System.Data;
using System.Windows;

namespace PlatformBase
{
    /// <summary>
    /// Interaction logic for App.xaml
    /// </summary>
    public partial class App : OpalApplication
    {
        protected override void OnStartup(StartupEventArgs e)
        {
            base.OnStartup(e);
        }

        protected override IModuleCatalog CreateModuleCatalog()
        {
            return new ConfigurationModuleCatalog();
        }

        protected override void RegisterTypes(IContainerRegistry containerRegistry)
        {
            containerRegistry.RegisterForNavigation<MainWindowNoneClientAreaView, MainWindowNoneClientAreaViewModel>();
            containerRegistry.RegisterForNavigation<LeftDrawerView, LeftDrawerViewModel>();
            containerRegistry.RegisterForNavigation<IndexView, IndexViewModel>();
        }

        protected override Window CreateShell()
        {
            return Container.Resolve<MainWindowView>();
        }

        protected override void InitializeShell(Window shell)
        {
            base.InitializeShell(shell);
        }

        protected override void InitializeModules()
        {
            base.InitializeModules();
        }

        protected override void OnInitialized()
        {
            base.OnInitialized();

            #region 主页面及标题栏区域内容
            Container.Resolve<IRegionManager>().RegisterViewWithRegion("MainViewNoneClientAreaRegion", nameof(MainWindowNoneClientAreaView));
            Container.Resolve<IRegionManager>().RegisterViewWithRegion("MainWindowLeftDrawerHostRegion", nameof(LeftDrawerView));
            Container.Resolve<IRegionManager>().RegisterViewWithRegion("MainViewRegion", nameof(IndexView));
            #endregion
        }

        protected override void OnExit(ExitEventArgs e)
        {
            base.OnExit(e);
        }
    }

}
