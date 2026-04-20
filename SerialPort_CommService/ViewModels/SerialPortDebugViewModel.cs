using Opal;
using Opal.Commands;
using Opal.Events;
using Opal.Ioc;
using Opal.Mvvm;
using Opal.Regions;
using Opal.Services.Dialogs;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Linq;
using System.Windows;
using System.Text;

namespace SerialPort_CommService.ViewModels
{
	public class SerialPortDebugViewModel : BindableBase, INavigationAware
	{
		private readonly IDialogService dialogService;
		private readonly IEventAggregator eventAggregator;
		private readonly IContainerProvider containerProvider;
		private SerialPort_CommInterface.ISerialPortService? _serialPortService;
		private string _iocName = "SerialPort1";

		// 显示属性
		private string _configDisplay = string.Empty;
		private string _statusDisplay = "未连接";
		private bool _isConnected = false;
		private string _sendData = string.Empty;
		private string _receivedData = string.Empty;
		private int _receivedCount = 0;
		private int _sentCount = 0;

		public ObservableCollection<string> LogMessages { get; } = new();

		public string ConfigDisplay
		{
			get => _configDisplay;
			set => SetProperty(ref _configDisplay, value);
		}

		public string StatusDisplay
		{
			get => _statusDisplay;
			set => SetProperty(ref _statusDisplay, value);
		}

		public bool IsConnected
		{
			get => _isConnected;
			set => SetProperty(ref _isConnected, value);
		}

		public string SendDataText
		{
			get => _sendData;
			set
			{
				if (SetProperty(ref _sendData, value))
				{
					SendCommand.RaiseCanExecuteChanged();
				}
			}
		}

		public string ReceivedData
		{
			get => _receivedData;
			set => SetProperty(ref _receivedData, value);
		}

		public int ReceivedCount
		{
			get => _receivedCount;
			set => SetProperty(ref _receivedCount, value);
		}

		public int SentCount
		{
			get => _sentCount;
			set => SetProperty(ref _sentCount, value);
		}

		public string IocName
		{
			get => _iocName;
			set
			{
				if (SetProperty(ref _iocName, value))
				{
					LoadService();
				}
			}
		}

		// 命令
		public DelegateCommand RefreshConfigCommand { get; }
		public DelegateCommand ConnectCommand { get; }
		public DelegateCommand DisconnectCommand { get; }
		public DelegateCommand ReconnectCommand { get; }
		public DelegateCommand SendCommand { get; }
		public DelegateCommand ClearLogCommand { get; }
		public DelegateCommand ClearReceivedCommand { get; }

		public SerialPortDebugViewModel(IContainerProvider containerProvider)
		{
			this.containerProvider = containerProvider;
			this.dialogService = containerProvider.Resolve<IDialogService>();
			this.eventAggregator = containerProvider.Resolve<IEventAggregator>();

			RefreshConfigCommand = new DelegateCommand(RefreshConfig);
			ConnectCommand = new DelegateCommand(Connect, () => !IsConnected);
			DisconnectCommand = new DelegateCommand(Disconnect, () => IsConnected);
			ReconnectCommand = new DelegateCommand(Reconnect);
			SendCommand = new DelegateCommand(DoSendData, () => IsConnected && !string.IsNullOrWhiteSpace(SendDataText));
			ClearLogCommand = new DelegateCommand(ClearLog);
			ClearReceivedCommand = new DelegateCommand(ClearReceived);

			// 初始加载
			LoadService();
		}

		private void LoadService()
		{
			try
			{
				// 从容器解析服务实例
				_serialPortService = containerProvider.Resolve<SerialPort_CommInterface.ISerialPortService>(IocName);

				if (_serialPortService != null)
				{
					_serialPortService.DataReceived += OnDataReceived;
					_serialPortService.ErrorReceived += OnErrorReceived;
					UpdateStatus();
					AddLog($"已加载服务: {IocName}");
				}
			}
			catch (Exception ex)
			{
				AddLog($"加载服务失败: {ex.Message}");
			}
		}

		private void RefreshConfig()
		{
			if (_serialPortService != null)
			{
				var config = _serialPortService.GetConfig();
				ConfigDisplay = $"端口: {config.PortName}\n" +
							  $"波特率: {config.BaudRate}\n" +
							  $"校验位: {config.Parity}\n" +
							  $"数据位: {config.DataBits}\n" +
								$"停止位: {config.StopBits}\n" +
							  $"站号: {config.Station}\n" +
							  $"超时: {config.Timeout}ms\n" +
							  $"DTR: {config.DtrEnable}\n" +
							  $"RTS: {config.RtsEnable}\n" +
							  $"协议: {config.ProtocolType}";
				AddLog("配置已刷新");
			}
		}

		private void Connect()
		{
			if (_serialPortService != null && _serialPortService.ReConnect())
			{
				UpdateStatus();
				AddLog("连接成功");
			}
			else
			{
				AddLog("连接失败");
			}
		}

		private void Disconnect()
		{
			if (_serialPortService != null)
			{
				_serialPortService.Close();
				UpdateStatus();
				AddLog("已断开连接");
			}
		}

		private void Reconnect()
		{
			if (_serialPortService != null)
			{
				_serialPortService.Close();
				System.Threading.Thread.Sleep(100);
				if (_serialPortService.ReConnect())
				{
					UpdateStatus();
					AddLog("重新连接成功");
				}
				else
				{
					AddLog("重新连接失败");
				}
			}
		}

		private void DoSendData()
		{
			if (_serialPortService != null)
			{
				try
				{
					byte[] data;
					if (SendDataText.StartsWith("0x") || SendDataText.StartsWith("0X"))
					{
						// 十六进制格式
						string hexStr = SendDataText.Replace("0x", "").Replace("0X", "").Replace(" ", "");
						data = new byte[hexStr.Length / 2];
						for (int i = 0; i < data.Length; i++)
						{
							data[i] = Convert.ToByte(hexStr.Substring(i * 2, 2), 16);
						}
					}
					else
					{
						// ASCII 格式
						data = Encoding.ASCII.GetBytes(SendDataText);
					}

					if (_serialPortService.SendData(data))
					{
						SentCount = data.Length;
						AddLog($"发送成功: {BitConverter.ToString(data).Replace("-", " ")}");
					}
					else
					{
						AddLog("发送失败");
					}
				}
				catch (Exception ex)
				{
					AddLog($"发送数据异常: {ex.Message}");
				}
			}
		}

		private void ClearLog()
		{
			LogMessages.Clear();
		}

		private void ClearReceived()
		{
			ReceivedData = string.Empty;
			ReceivedCount = 0;
		}

		private void UpdateStatus()
		{
			if (_serialPortService != null)
			{
				IsConnected = _serialPortService.IsConnect == true;
				StatusDisplay = IsConnected ? "已连接" : "未连接";
				RefreshConfig();
			}
		}

		private void OnDataReceived(object? sender, byte data)
		{
			Application.Current.Dispatcher.Invoke(() =>
			{
				ReceivedData += $" {data:X2}";
				ReceivedCount++;
			});
		}

		private void OnErrorReceived(object? sender, System.IO.Ports.SerialErrorReceivedEventArgs e)
		{
			Application.Current.Dispatcher.Invoke(() =>
			{
				AddLog($"串口错误: {e.EventType}");
			});
		}

		private void AddLog(string message)
		{
			string log = $"[{DateTime.Now:HH:mm:ss.fff}] {message}";
			LogMessages.Add(log);
			if (LogMessages.Count > 100)
			{
				LogMessages.RemoveAt(0);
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
					requestedCulture = "pack://application:,,,/SerialPort_CommService;component/Resources/zh-cn.xaml";
					break;
				case "en-US":
					requestedCulture = "pack://application:,,,/SerialPort_CommService;component/Resources/en-us.xaml";
					break;
				case "vn-VN":
					requestedCulture = "pack://application:,,,/SerialPort_CommService;component/Resources/vn-vn.xaml";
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
