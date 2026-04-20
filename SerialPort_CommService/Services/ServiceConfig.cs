using System;
using System.Configuration;

namespace SerialPort_CommService
{
	public class ServiceConfig
	{
		public ServiceConfigurationStore Store { get; set; }
		public ServiceConfig()
		{
			Store = new ServiceConfigurationStore();
		}

		public ServiceConfigurationSection LoadConfigFromFile()
		{
			ServiceConfigurationSection section = Store.RetrieveSerialPortConfigurationSection();
			return section;
		}
	}

	public class ServiceConfigurationStore
	{
		private Configuration config = null!;

		public ServiceConfigurationSection RetrieveSerialPortConfigurationSection()
		{
			ExeConfigurationFileMap exeMap = new ExeConfigurationFileMap() { ExeConfigFilename = "SerialPort_CommConfig.config" };
			config = ConfigurationManager.OpenMappedExeConfiguration(exeMap, ConfigurationUserLevel.None);
			return (config.GetSection("serialPortConfigGroup") as ServiceConfigurationSection)!;
		}

		public void SaveCfg(string iocName, string portName, int baudRate, string parity, string stopBits, int dataBits, byte station)
		{
			ServiceConfigurationSection section = this.RetrieveSerialPortConfigurationSection();
			foreach (ServiceConfigurationElement element in section.Services)
			{
				if (element.IocName == iocName)
				{
					element.PortName = portName;
					element.BaudRate = baudRate;
					element.Parity = parity;
					element.StopBits = stopBits;
					element.DataBits = dataBits;
					element.Station = station;
				}
			}
			config.Save(ConfigurationSaveMode.Modified);
		}
	}

	public class ServiceConfigurationSection : ConfigurationSection
	{
		[ConfigurationProperty("", IsDefaultCollection = true, IsKey = false)]
		public ServiceConfigurationElementCollection Services
		{
			get { return (ServiceConfigurationElementCollection)this[""]; }
			set { this[""] = value; }
		}
	}

	public class ServiceConfigurationElementCollection : ConfigurationElementCollection
	{
		public ServiceConfigurationElementCollection()
		{

		}

		public override ConfigurationElementCollectionType CollectionType
		{
			get { return ConfigurationElementCollectionType.BasicMap; }
		}

		protected override string ElementName
		{
			get { return "serialPortConfig"; }
		}

		public ServiceConfigurationElementCollection(ServiceConfigurationElement[] services)
		{
			if (services == null) throw new ArgumentNullException(nameof(services));

			foreach (ServiceConfigurationElement service in services)
			{
				BaseAdd(service);
			}
		}

		protected override ConfigurationElement CreateNewElement()
		{
			return new ServiceConfigurationElement();
		}

		protected override object GetElementKey(ConfigurationElement element)
		{
			return ((ServiceConfigurationElement)element).IocName;
		}
	}

	public class ServiceConfigurationElement : ConfigurationElement
	{
		public ServiceConfigurationElement()
		{

		}

		public ServiceConfigurationElement(string iocName, string portName, int baudRate, string parity, string stopBits, int dataBits, byte station, int timeout, bool dtrEnable, bool rtsEnable, int readBufferSize, int writeBufferSize, string protocolType)
		{
			base["iocName"] = iocName;
			base["portName"] = portName;
			base["baudRate"] = baudRate;
			base["parity"] = parity;
			base["stopBits"] = stopBits;
			base["dataBits"] = dataBits;
			base["station"] = station;
			base["timeout"] = timeout;
			base["dtrEnable"] = dtrEnable;
			base["rtsEnable"] = rtsEnable;
			base["readBufferSize"] = readBufferSize;
			base["writeBufferSize"] = writeBufferSize;
			base["protocolType"] = protocolType;
		}

		[ConfigurationProperty("iocName", IsRequired = true, IsKey = true)]
		public string IocName
		{
			get { return (string)this["iocName"]!; }
			set { this["iocName"] = value; }
		}

		[ConfigurationProperty("portName", IsRequired = true)]
		public string PortName
		{
			get { return (string)this["portName"]!; }
			set { this["portName"] = value; }
		}

		[ConfigurationProperty("baudRate", IsRequired = true)]
		public int BaudRate
		{
			get { return (int)this["baudRate"]!; }
			set { this["baudRate"] = value; }
		}

		[ConfigurationProperty("parity", IsRequired = true)]
		public string Parity
		{
			get { return (string)this["parity"]!; }
			set { this["parity"] = value; }
		}

		[ConfigurationProperty("stopBits", IsRequired = true)]
		public string StopBits
		{
			get { return (string)this["stopBits"]!; }
			set { this["stopBits"] = value; }
		}

		[ConfigurationProperty("dataBits", IsRequired = true)]
		public int DataBits
		{
			get { return (int)this["dataBits"]!; }
			set { this["dataBits"] = value; }
		}

		[ConfigurationProperty("station", IsRequired = true)]
		public byte Station
		{
			get { return (byte)this["station"]!; }
			set { this["station"] = value; }
		}

		[ConfigurationProperty("timeout", IsRequired = false, DefaultValue = "1000")]
		public int Timeout
		{
			get { return (int)this["timeout"]!; }
			set { this["timeout"] = value; }
		}

		[ConfigurationProperty("dtrEnable", IsRequired = false, DefaultValue = "false")]
		public bool DtrEnable
		{
			get { return (bool)this["dtrEnable"]!; }
			set { this["dtrEnable"] = value; }
		}

		[ConfigurationProperty("rtsEnable", IsRequired = false, DefaultValue = "false")]
		public bool RtsEnable
		{
			get { return (bool)this["rtsEnable"]!; }
			set { this["rtsEnable"] = value; }
		}

		[ConfigurationProperty("readBufferSize", IsRequired = false, DefaultValue = "4096")]
		public int ReadBufferSize
		{
			get { return (int)this["readBufferSize"]!; }
			set { this["readBufferSize"] = value; }
		}

		[ConfigurationProperty("writeBufferSize", IsRequired = false, DefaultValue = "2048")]
		public int WriteBufferSize
		{
			get { return (int)this["writeBufferSize"]!; }
			set { this["writeBufferSize"] = value; }
		}

		[ConfigurationProperty("protocolType", IsRequired = false, DefaultValue = "RTU")]
		public string ProtocolType
		{
			get { return (string)this["protocolType"]!; }
			set { this["protocolType"] = value; }
		}
	}
}
