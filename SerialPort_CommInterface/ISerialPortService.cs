using System;
using System.IO.Ports;
using System.Threading.Tasks;

namespace SerialPort_CommInterface
{
	/// <summary>
	/// 串口通信服务接口
	/// </summary>
	public interface ISerialPortService
	{
		/// <summary>
		/// 实例名称
		/// 服务必须设置此特性
		/// </summary>
		string IocName { get; set; }

		/// <summary>
		/// 连接状态/初始化状态 (可以共用)
		/// Null:未初始化完成. True/False:已初始化完成,连接状态
		/// 服务必须设置此特性
		/// </summary>
		bool? IsConnect { get; set; }

		/// <summary>
		/// 重新初始化方法(可选)
		/// </summary>
		bool ReInit();

		/// <summary>
		/// 重连方法(可选)
		/// </summary>
		bool ReConnect();

		/// <summary>
		/// 关闭方法(可选)
		/// </summary>
		void Close();

		/// <summary>
		/// 同步初始化
		/// </summary>
		/// <param name="parameters">参数：(string portName, int baudRate, Parity parity, StopBits stopBits, int dataBits, byte station)</param>
		/// <returns></returns>
		bool Init(params object[] parameters);

		/// <summary>
		/// 异步初始化
		/// </summary>
		/// <param name="parameters">参数：(string portName, int baudRate, Parity parity, StopBits stopBits, int dataBits, byte station)</param>
		/// <returns></returns>
		Task<bool> InitAsync(params object[] parameters);

		/// <summary>
		/// 发送数据
		/// </summary>
		/// <param name="data">要发送的字节数组</param>
		/// <returns>发送成功返回true</returns>
		bool SendData(byte[] data);

		/// <summary>
		/// 异步发送数据
		/// </summary>
		/// <param name="data">要发送的字节数组</param>
		/// <returns>发送成功返回true</returns>
		Task<bool> SendDataAsync(byte[] data);

		/// <summary>
		/// 接收数据事件
		/// </summary>
		event EventHandler<byte> DataReceived;

		/// <summary>
		/// 串口错误事件
		/// </summary>
		event EventHandler<SerialErrorReceivedEventArgs> ErrorReceived;

		/// <summary>
		/// 获取当前串口配置
		/// </summary>
		SerialPortConfig GetConfig();

		/// <summary>
		/// 刷新串口缓冲区
		/// </summary>
		void Flush();
	}

	/// <summary>
	/// 串口配置
	/// </summary>
	public class SerialPortConfig
	{
		/// <summary>
		/// 串口名称（如 COM1, COM2）
		/// </summary>
		public string PortName { get; set; } = string.Empty;

		/// <summary>
		/// 波特率
		/// </summary>
		public int BaudRate { get; set; } = 9600;

		/// <summary>
		/// 校验位
		/// </summary>
		public Parity Parity { get; set; } = Parity.None;

		/// <summary>
		/// 数据位
		/// </summary>
		public int DataBits { get; set; } = 8;

		/// <summary>
		/// 停止位
		/// </summary>
		public StopBits StopBits { get; set; } = StopBits.One;

		/// <summary>
		/// 超时时间（毫秒）
		/// </summary>
		public int Timeout { get; set; } = 1000;

		/// <summary>
		/// 站号地址（用于 Modbus 等协议）
		/// </summary>
		public byte Station { get; set; } = 1;

		/// <summary>
		/// 是否启用 DTR
		/// </summary>
		public bool DtrEnable { get; set; } = false;

		/// <summary>
		/// 是否启用 RTS
		/// </summary>
		public bool RtsEnable { get; set; } = false;

		/// <summary>
		/// 读缓冲区大小
		/// </summary>
		public int ReadBufferSize { get; set; } = 4096;

		/// <summary>
		/// 写缓冲区大小
		/// </summary>
		public int WriteBufferSize { get; set; } = 2048;

		/// <summary>
		/// 协议类型
		/// </summary>
		public string ProtocolType { get; set; } = "RTU";

		public override string ToString()
		{
			return $"{PortName}, {BaudRate}, {Parity}, {DataBits}, {StopBits}, Station={Station}";
		}
	}
}
