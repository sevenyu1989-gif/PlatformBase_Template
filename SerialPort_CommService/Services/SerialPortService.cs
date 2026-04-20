using SerialPort_CommInterface;
using Opal;
using Opal.Ioc;
using System;
using System.IO.Ports;
using System.Linq;
using System.Text;
using System.Threading;
using System.Threading.Tasks;

namespace SerialPort_CommService
{
	[global::Opal.ServiceStander(typeof(SerialPort_CommInterface.ISerialPortService))]
	public class SerialPortService : SerialPort_CommInterface.ISerialPortService
	{
		[global::Opal.ServiceIocName]
		public string IocName { get; set; } = null!;

		[global::Opal.ServiceInitStatus]
		[global::Opal.ServiceConnectStatus]
		public bool? IsConnect { get; set; }

		private SerialPort? _serialPort;
		private readonly object _lock = new object();
		private SerialPortConfig _config = new SerialPortConfig();

		public event EventHandler<byte>? DataReceived;
		public event EventHandler<SerialErrorReceivedEventArgs>? ErrorReceived;

		public SerialPortService(global::Opal.Ioc.IContainerProvider containerProvider)
		{
			// 依赖注入初始化
		}

		public Task<bool> InitAsync(params object[] parameters)
		{
			// 参数检查
			_portName = parameters[0].ToString() ?? throw new ArgumentNullException($"{IocName} parameters[0] is null");
			_baudRate = int.TryParse(parameters[1].ToString(), out int baudRate) ? baudRate : throw new ArgumentException($"{IocName} BaudRate parameter is invalid");
			_parity = (Enum.IsDefined(typeof(Parity), parameters[2]) && Enum.TryParse<Parity>(parameters[2].ToString(), out Parity parity)) ? parity : throw new ArgumentException($"{IocName} Parity parameter is invalid");
			_stopBits = (Enum.IsDefined(typeof(StopBits), parameters[3]) && Enum.TryParse<StopBits>(parameters[3].ToString(), out StopBits stopBits)) ? stopBits : throw new ArgumentException($"{IocName} StopBits parameter is invalid");
			_dataBits = int.TryParse(parameters[4].ToString(), out int dataBits) ? dataBits : throw new ArgumentException($"{IocName} DataBits parameter is invalid");
			_station = byte.TryParse(parameters[5].ToString(), out byte station) ? station : (byte)1;

			return Task.Run(() =>
			{
				try
				{
					// 关闭现有连接
					Close();

					// 创建新串口
					_serialPort = new SerialPort(_portName, _baudRate, _parity, _dataBits, _stopBits);
					_serialPort.ReadTimeout = _timeout;
					_serialPort.WriteTimeout = _timeout;
					_serialPort.ReadBufferSize = _readBufferSize;
					_serialPort.WriteBufferSize = _writeBufferSize;
					_serialPort.DtrEnable = _dtrEnable;
					_serialPort.RtsEnable = _rtsEnable;

					// 订阅事件
					_serialPort.DataReceived += OnDataReceived;
					_serialPort.ErrorReceived += OnErrorReceived;

					// 打开串口
					_serialPort.Open();

					// 更新配置
					UpdateConfig();

					IsConnect = true;
					LogServiceAgent.LogInfo(SerialPortLogKeyword.All, $"{IocName} 串口初始化成功: {_config}");
					return true;
				}
				catch (Exception ex)
				{
					IsConnect = false;
					LogServiceAgent.LogException(SerialPortLogKeyword.All, $"{IocName} 串口初始化失败", ex);
					return false;
				}
			});
		}

		public bool Init(params object[] parameters)
		{
			try
			{
				// 参数检查
				_portName = parameters[0].ToString() ?? throw new ArgumentNullException($"{IocName} parameters[0] is null");
				_baudRate = int.TryParse(parameters[1].ToString(), out int baudRate) ? baudRate : throw new ArgumentException($"{IocName} BaudRate parameter is invalid");
				_parity = (Enum.IsDefined(typeof(Parity), parameters[2]) && Enum.TryParse<Parity>(parameters[2].ToString(), out Parity parity)) ? parity : throw new ArgumentException($"{IocName} Parity parameter is invalid");
				_stopBits = (Enum.IsDefined(typeof(StopBits), parameters[3]) && Enum.TryParse<StopBits>(parameters[3].ToString(), out StopBits stopBits)) ? stopBits : throw new ArgumentException($"{IocName} StopBits parameter is invalid");
				_dataBits = int.TryParse(parameters[4].ToString(), out int dataBits) ? dataBits : throw new ArgumentException($"{IocName} DataBits parameter is invalid");
				_station = byte.TryParse(parameters[5].ToString(), out byte station) ? station : (byte)1;

				// 关闭现有连接
				Close();

				// 创建新串口
				_serialPort = new SerialPort(_portName, _baudRate, _parity, _dataBits, _stopBits);
				_serialPort.ReadTimeout = _timeout;
				_serialPort.WriteTimeout = _timeout;
				_serialPort.ReadBufferSize = _readBufferSize;
				_serialPort.WriteBufferSize = _writeBufferSize;
				_serialPort.DtrEnable = _dtrEnable;
				_serialPort.RtsEnable = _rtsEnable;

				// 订阅事件
				_serialPort.DataReceived += OnDataReceived;
				_serialPort.ErrorReceived += OnErrorReceived;

				// 打开串口
				_serialPort.Open();

				// 更新配置
				UpdateConfig();

				IsConnect = true;
				LogServiceAgent.LogInfo(SerialPortLogKeyword.All, $"{IocName} 串口初始化成功: {_config}");
				return true;
			}
			catch (Exception ex)
			{
				IsConnect = false;
				LogServiceAgent.LogException(SerialPortLogKeyword.All, $"{IocName} 串口初始化失败", ex);
				return false;
			}
		}

		[global::Opal.ServiceReinitilalizeMethod]
		public bool ReInit()
		{
			try
			{
				Close();
				Thread.Sleep(100);
				return Init(_portName, _baudRate, _parity, _stopBits, _dataBits, _station);
			}
			catch (Exception ex)
			{
				IsConnect = false;
				LogServiceAgent.LogException(SerialPortLogKeyword.All, $"{IocName} 重新初始化失败", ex);
				return false;
			}
		}

		[global::Opal.ServiceReconnectMethod]
		public bool ReConnect()
		{
			return ReInit();
		}

		[global::Opal.ServiceCloseMethod]
		public void Close()
		{
			lock (_lock)
			{
				if (_serialPort != null)
				{
					if (_serialPort.IsOpen)
					{
						try
						{
							_serialPort.DataReceived -= OnDataReceived;
							_serialPort.ErrorReceived -= OnErrorReceived;
							_serialPort.Close();
							LogServiceAgent.LogInfo(SerialPortLogKeyword.All, $"{IocName} 串口已关闭");
						}
						catch (Exception ex)
						{
							LogServiceAgent.LogException(SerialPortLogKeyword.All, $"{IocName} 关闭串口时发生异常", ex);
						}
					}
					_serialPort.Dispose();
					_serialPort = null;
				}
				IsConnect = false;
			}
		}

		public bool SendData(byte[] data)
		{
			lock (_lock)
			{
				if (_serialPort == null || !_serialPort.IsOpen)
				{
					LogServiceAgent.LogDebug(SerialPortLogKeyword.All, $"{IocName} 串口未打开，无法发送数据");
					return false;
				}

				try
				{
					_serialPort.Write(data, 0, data.Length);
					LogServiceAgent.LogDebug(SerialPortLogKeyword.All, $"{IocName} 发送数据: {BitConverter.ToString(data, 0, Math.Min(data.Length, 32))}");
					return true;
				}
				catch (Exception ex)
				{
					LogServiceAgent.LogException(SerialPortLogKeyword.All, $"{IocName} 发送数据失败", ex);
					return false;
				}
			}
		}

		public async Task<bool> SendDataAsync(byte[] data)
		{
			return await Task.Run(() => SendData(data));
		}

		public SerialPortConfig GetConfig()
		{
			UpdateConfig();
			return _config;
		}

		public void Flush()
		{
			lock (_lock)
			{
				if (_serialPort != null && _serialPort.IsOpen)
				{
					_serialPort.DiscardInBuffer();
					_serialPort.DiscardOutBuffer();
					LogServiceAgent.LogDebug(SerialPortLogKeyword.All, $"{IocName} 串口缓冲区已刷新");
				}
			}
		}

		[global::Opal.ServiceCallbackWhenFrameworkInit]
		public void TaskStart()
		{
			// 此方法与特性可选，函数名称可自定义，但方法签名需要一致
			// 当主框架初始化完成后由主框架调用此方法开始某些任务（如轮询线程）...
		}

		private void OnDataReceived(object sender, SerialDataReceivedEventArgs e)
		{
			try
			{
				if (_serialPort != null && _serialPort.IsOpen && _serialPort.BytesToRead > 0)
				{
					int bytesToRead = _serialPort.BytesToRead;
					byte[] buffer = new byte[bytesToRead];
					_serialPort.Read(buffer, 0, bytesToRead);

					// 触发接收事件（每个字节触发一次，或批量触发）
					foreach (byte data in buffer)
					{
						DataReceived?.Invoke(this, data);
					}

					LogServiceAgent.LogDebug(SerialPortLogKeyword.All, $"{IocName} 接收数据: {BitConverter.ToString(buffer, 0, Math.Min(buffer.Length, 32))}");
				}
			}
			catch (Exception ex)
			{
				LogServiceAgent.LogException(SerialPortLogKeyword.All, $"{IocName} 接收数据时发生异常", ex);
			}
		}

		private void OnErrorReceived(object sender, SerialErrorReceivedEventArgs e)
		{
			LogServiceAgent.LogError(SerialPortLogKeyword.All, $"{IocName} 串口错误: {e.EventType}");
			ErrorReceived?.Invoke(this, e);
		}

		private void UpdateConfig()
		{
			if (_serialPort != null)
			{
				_config.PortName = _serialPort.PortName;
				_config.BaudRate = _serialPort.BaudRate;
				_config.Parity = _serialPort.Parity;
				_config.DataBits = _serialPort.DataBits;
				_config.StopBits = _serialPort.StopBits;
				_config.Timeout = _serialPort.ReadTimeout;
				_config.Station = _station;
				_config.DtrEnable = _serialPort.DtrEnable;
				_config.RtsEnable = _serialPort.RtsEnable;
				_config.ReadBufferSize = _serialPort.ReadBufferSize;
				_config.WriteBufferSize = _serialPort.WriteBufferSize;
			}
		}

		// 参数字段
		private string _portName = "COM1";
		private int _baudRate = 9600;
		private Parity _parity = Parity.None;
		private StopBits _stopBits = StopBits.One;
		private int _dataBits = 8;
		private byte _station = 1;
		private int _timeout = 1000;
		private bool _dtrEnable = false;
		private bool _rtsEnable = false;
		private int _readBufferSize = 4096;
		private int _writeBufferSize = 2048;
	}
}
