using AutoMapper;
using DryIoc;
using LogServiceInterface;
using Opal;
using Opal.Ioc;
using Opal.Modularity;
using Opal.Regions;
using PlatformBase.ViewModels;
using PlatformBase.Views;
using System.Configuration;
using System.Data;
using System.Windows;

#nullable disable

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
            //全局捕获异常
            RegisterEvents();
        }

        protected override IModuleCatalog CreateModuleCatalog()
        {
            return new ConfigurationModuleCatalog();
        }

        protected override void RegisterTypes(IContainerRegistry containerRegistry)
        {
            //注册AutoMapper
            containerRegistry.RegisterSingleton<IAutoMapperProvider>(() => new AutoMapperProvider((IContainerProvider)containerRegistry, null));
            containerRegistry.Register(typeof(IMapper), providerContent => providerContent.Resolve<IAutoMapperProvider>().GetMapper());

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

        #region 捕获异常
        private void RegisterEvents()
        {
            //Task线程内未捕获异常处理事件
            TaskScheduler.UnobservedTaskException += TaskScheduler_UnobservedTaskException;

            //UI线程未捕获异常处理事件（UI主线程）
            this.DispatcherUnhandledException += App_DispatcherUnhandledException;

            //非UI线程未捕获异常处理事件(例如自己创建的一个子线程)
            AppDomain.CurrentDomain.UnhandledException += CurrentDomain_UnhandledException;
        }

        private void TaskScheduler_UnobservedTaskException(object sender, UnobservedTaskExceptionEventArgs e)
        {
            try
            {
                var exception = e.Exception as Exception;
                if (exception != null)
                {
                    HandleException(exception);
                }
            }
            catch (Exception ex)
            {
                HandleException(ex);
            }
            finally
            {
                e.SetObserved();
            }
        }

        //非UI线程未捕获异常处理事件(例如自己创建的一个子线程)      
        private void CurrentDomain_UnhandledException(object sender, UnhandledExceptionEventArgs e)
        {
            try
            {
                var exception = e.ExceptionObject as Exception;
                if (exception != null)
                {
                    HandleException(exception);
                }
            }
            catch (Exception ex)
            {
                HandleException(ex);
            }
            finally
            {
                //ignore
            }
        }

        //UI线程未捕获异常处理事件（UI主线程）
        private void App_DispatcherUnhandledException(object sender, System.Windows.Threading.DispatcherUnhandledExceptionEventArgs e)
        {
            try
            {
                HandleException(e.Exception);
            }
            catch (Exception ex)
            {
                HandleException(ex);
            }
            finally
            {
                //处理完后，我们需要将Handler=true表示已此异常已处理过
                e.Handled = true;
            }
        }
        private void HandleException(Exception e)
        {
            ILogService logService = Container.Resolve<ILogService>();
            string innerExString = string.Empty;
            if (e is AggregateException ex)
            {
                foreach (var item in ex.InnerExceptions)
                {
                    innerExString += item.Message;
                    logService.LogException("DB", $@"InnerException:", item);
                }
            }
            //记录日志
            logService.LogException("DB", $@"全局捕获异常", e);
            //弹窗
            MessageBox.Show("程序异常：" + e.Source + "@@" + Environment.NewLine + e.StackTrace + "##" + Environment.NewLine + (string.IsNullOrEmpty(innerExString) ? "" : innerExString) + Environment.NewLine + e.Message);
        }
        #endregion
    }

}
