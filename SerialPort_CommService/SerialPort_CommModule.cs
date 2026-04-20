using SerialPort_CommService.ViewModels;
using SerialPort_CommService.Views;
using SerialPort_CommInterface;
using Opal;
using Opal.Ioc;
using Opal.Modularity;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows;

namespace SerialPort_CommService
{
	public class SerialPort_CommModule : IModule
	{
		public void OnInitialized(global::Opal.Ioc.IContainerProvider containerProvider)
		{

			ServiceConfig serviceConfig = new ServiceConfig();
			var serialPortCfg = serviceConfig.LoadConfigFromFile();

			if (serialPortCfg != null)
			{
				foreach (ServiceConfigurationElement service in serialPortCfg.Services)
				{
					SerialPort_CommInterface.ISerialPortService serialPortService = containerProvider.Resolve<SerialPort_CommInterface.ISerialPortService>(service.IocName);

					// 同步初始化
					if (!serialPortService.Init(service.PortName, service.BaudRate, service.Parity, service.StopBits, service.DataBits, service.Station))
					{
						LogServiceAgent.LogError(SerialPortLogKeyword.All, $"SerialPortService:{service.IocName}初始化失败");
						// 如果初始化失败，弹窗提示
						//ServiceMessageHelper.ServiceAlert("警告", $"SerialPortService:{service.IocName}初始化失败");
					}

					// 异步初始化，暂不使用
					// serialPortService.InitAsync(service.PortName, service.BaudRate, service.Parity, service.StopBits, service.DataBits, service.Station).ContinueWith(r =>
					// {
					//     if (!r.Result)
					//     {
					//         LogServiceAgent.LogError(SerialPortLogKeyword.All, $"SerialPortService:{service.IocName}初始化失败");
					//         ServiceMessageHelper.ServiceAlert("警告", $"SerialPortService:{service.IocName}初始化失败");
					//     }
					// });
				}
			}

		}

		public void RegisterTypes(global::Opal.Ioc.IContainerRegistry containerRegistry)
		{
			// 加载多语言资源
			Application.Current.Resources.MergedDictionaries.Add(new ResourceDictionary() { Source = new Uri("pack://application:,,,/SerialPort_CommService;component/Resources/zh-cn.xaml") });
			Application.Current.Resources.MergedDictionaries.Add(new ResourceDictionary() { Source = new Uri("pack://application:,,,/SerialPort_CommService;component/Resources/en-us.xaml") });
			Application.Current.Resources.MergedDictionaries.Add(new ResourceDictionary() { Source = new Uri("pack://application:,,,/SerialPort_CommService;component/Resources/vn-vn.xaml") });

			try
			{
				// 注册调试页面
				containerRegistry.RegisterForNavigation<SerialPortDebugView, SerialPortDebugViewModel>();

				// 根据配置文件实例化对象
				ServiceConfig serviceConfig = new ServiceConfig();
				var services = serviceConfig.LoadConfigFromFile();
				if (services != null)
				{
					foreach (ServiceConfigurationElement service in services.Services)
					{
						SerialPort_CommInterface.ISerialPortService serialPortService = new SerialPortService((global::Opal.Ioc.IContainerProvider)containerRegistry);
						serialPortService.IocName = service.IocName;
						containerRegistry.RegisterInstance(typeof(SerialPort_CommInterface.ISerialPortService), serialPortService, service.IocName);
					}
				}
			}
			catch (Exception ex)
			{
				// 记录日志
				LogServiceAgent.LogException(SerialPortLogKeyword.All, $"初始化SerialPortCommService异常", ex);
				// 弹窗
				ServiceMessageHelper.ServiceAlert(Application.Current.TryFindResource("SerialPortCommError")?.ToString() ?? "错误", $"{Application.Current.TryFindResource("SerialPortCommInitException")?.ToString() ?? "初始化SerialPortCommService异常"}:{ex}");
			}
		}
	}
}
