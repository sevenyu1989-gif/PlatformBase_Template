using DemoService.ViewModels;
using DemoService.Views;
using DemoServiceInterface;
using Opal;
using Opal.Ioc;
using Opal.Modularity;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows;

namespace DemoService
{
    public class DemoServiceModule : IModule
    {
        public void OnInitialized(IContainerProvider containerProvider)
        {

            ServiceConfig serviceConfig = new ServiceConfig();
            var demoServiceCfg = serviceConfig.LoadDemoServiceConfigFromFile();

            if (demoServiceCfg != null)
            {
                foreach (ServiceConfigurationElement service in demoServiceCfg.Services)
                {
                    IDemoService demoService = containerProvider.Resolve<IDemoService>(service.IocName);

                    //同步初始化
                    if (!demoService.Init(service.DataA, service.DataB))
                    {
                        LogServiceAgent.LogError(DemoServiceLogKeyword.All, $"DemoService:{service.IocName}初始化失败");
                        //如果初始化失败，弹窗提示
                        ServiceMessageHelper.ServiceAlert("警告", $"DemoService:{service.IocName}初始化失败");
                    }

                    //异步初始化,暂不使用
                    //demoService.InitAsync(service.DataA, service.DataB).ContinueWith(r =>
                    //{
                    //    if (!r.Result)
                    //    {
                    //        ServiceLogHelper.LogError(DemoServiceLogKeyword.All, $"DemoService:{service.IocName}初始化失败");
                    //        //如果初始化失败，弹窗提示
                    //        ServiceMessageHelper.ServiceAlert(Application.Current.TryFindResource("DemoServiceWarn")?.ToString() ?? "警告", $"DemoService:{service.IocName} " + Application.Current.TryFindResource("DemoServiceInitFail")?.ToString() ?? "初始化失败");
                    //    }
                    //});
                }
            }

        }

        public void RegisterTypes(IContainerRegistry containerRegistry)
        {
            //加载多语言资源
            Application.Current.Resources.MergedDictionaries.Add(new ResourceDictionary() { Source = new Uri("pack://application:,,,/DemoService;component/Resources/zh-cn.xaml") });
            Application.Current.Resources.MergedDictionaries.Add(new ResourceDictionary() { Source = new Uri("pack://application:,,,/DemoService;component/Resources/en-us.xaml") });
            Application.Current.Resources.MergedDictionaries.Add(new ResourceDictionary() { Source = new Uri("pack://application:,,,/DemoService;component/Resources/vn-vn.xaml") });

            try
            {
                //注册调试页面
                containerRegistry.RegisterForNavigation<DemoServiceDebugView, DemoServiceDebugViewModel>();

                //根据配置文件实例化对象
                ServiceConfig serviceConfig = new ServiceConfig();
                var services = serviceConfig.LoadDemoServiceConfigFromFile();
                if (services != null)
                {
                    foreach (ServiceConfigurationElement service in services.Services)
                    {
                        IDemoService demoService = new DemoService((IContainerProvider)containerRegistry);
                        demoService.IocName = service.IocName;
                        containerRegistry.RegisterInstance(typeof(IDemoService), demoService, service.IocName);
                    }
                }
            }
            catch (Exception ex)
            {
                //记录日志
                LogServiceAgent.LogException(DemoServiceLogKeyword.All, $"初始化DemoService异常", ex);
                //弹窗
                ServiceMessageHelper.ServiceAlert(Application.Current.TryFindResource("DemoServiceError")?.ToString() ?? "错误", $"{Application.Current.TryFindResource("DemoServiceInitException")?.ToString() ?? "初始化DemoService异常"}:{ex}");
            }
        }
    }
}
