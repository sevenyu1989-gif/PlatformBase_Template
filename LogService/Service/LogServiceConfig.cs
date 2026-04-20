using LogServiceInterface;
using System;
using System.Collections.Generic;
using System.Configuration;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LogService
{
    public class LogServiceConfig
    {
        private LogServiceConfigurationStore Store { get; set; }
        public LogServiceConfig()
        {
            Store = new LogServiceConfigurationStore();
        }

        public LogServiceConfigGroupConfigurationSection LoadConfigFromFile()
        {
            LogServiceConfigGroupConfigurationSection section = Store.RetrieveServicesTcpIpConfigurationSection();
            return section == null ? null : section;
        }
    }
    public class LogServiceConfigurationStore
    {
        private Configuration config;

        public LogServiceConfigurationStore()
        {
            ExeConfigurationFileMap exeMap = new ExeConfigurationFileMap() { ExeConfigFilename = "LogServiceConfig.config" };
            config = ConfigurationManager.OpenMappedExeConfiguration(exeMap, ConfigurationUserLevel.None);
        }
        public LogServiceConfigGroupConfigurationSection RetrieveServicesTcpIpConfigurationSection()
        {
            return config.GetSection("logServiceConfigGroup") as LogServiceConfigGroupConfigurationSection;
        }
        public void SaveAllLogCfg(string filePath, GenerateMode generateMode, int controlFileQuantity, string logFileHeadString)
        {
            LogServiceConfigGroupConfigurationSection section = this.RetrieveServicesTcpIpConfigurationSection();
            section.FilePath = filePath;
            section.GenerateMode = generateMode;
            section.ControlFileQuantity = controlFileQuantity;
            section.LogFileNameFormat = logFileHeadString;
            config.Save(ConfigurationSaveMode.Modified);
        }
        public void SaveLogCfg(string name, string keyword, string filePath, GenerateMode generateMode, LogFileType logFileType, int controlFileQuantity, string logFileNameFormat, string csvHeader)
        {
            LogServiceConfigGroupConfigurationSection section = this.RetrieveServicesTcpIpConfigurationSection();
            foreach (LogServiceConfigurationElement item in section.LogCfgs)
            {
                if (item.Name == name)
                {
                    item.Keyword = keyword;
                    item.FilePath = filePath;
                    item.GenerateMode = generateMode;
                    item.FileType = logFileType;
                    item.ControlFileQuantity = controlFileQuantity;
                    item.LogFileNameFormat = logFileNameFormat;
                    item.CsvHeader = csvHeader;
                }
            }
            config.Save(ConfigurationSaveMode.Modified);
        }
    }
    public class LogServiceConfigGroupConfigurationSection : ConfigurationSection
    {
        [ConfigurationProperty("", IsDefaultCollection = true, IsKey = false)]
        public LogServiceConfigurationElmentCollection LogCfgs
        {
            get { return (LogServiceConfigurationElmentCollection)this[""]; }
            set { this[""] = value; }
        }

        [ConfigurationProperty("filePath", IsRequired = true)]
        public string FilePath
        {
            get { return (string)this["filePath"]; }
            set { this["filePath"] = value; }
        }

        [ConfigurationProperty("generateMode", IsRequired = true)]
        public GenerateMode GenerateMode
        {
            get { return (GenerateMode)this["generateMode"]; }
            set { this["generateMode"] = value; }
        }

        [ConfigurationProperty("controlFileQuantity", IsRequired = true)]
        public int ControlFileQuantity
        {
            get { return (int)this["controlFileQuantity"]; }
            set { this["controlFileQuantity"] = value; }
        }

        [ConfigurationProperty("logFileNameFormat", IsRequired = true)]
        public string LogFileNameFormat
        {
            get { return (string)this["logFileNameFormat"]; }
            set { this["logFileNameFormat"] = value; }
        }
    }

    public class LogServiceConfigurationElmentCollection : ConfigurationElementCollection
    {
        public LogServiceConfigurationElmentCollection()
        {

        }
        public override ConfigurationElementCollectionType CollectionType
        {
            get { return ConfigurationElementCollectionType.BasicMap; }
        }
        protected override string ElementName
        {
            get { return "logServiceConfig"; }
        }
        public LogServiceConfigurationElmentCollection(LogServiceConfigurationElement[] logCfgs)
        {
            if (logCfgs == null) throw new ArgumentNullException(nameof(logCfgs));

            foreach (LogServiceConfigurationElement logcfg in logCfgs)
            {
                BaseAdd(logcfg);
            }
        }
        protected override ConfigurationElement CreateNewElement()
        {
            return new LogServiceConfigurationElement();
        }

        protected override object GetElementKey(ConfigurationElement element)
        {
            return ((LogServiceConfigurationElement)element).Name;
        }
    }

    public class LogServiceConfigurationElement : ConfigurationElement
    {
        public LogServiceConfigurationElement()
        {

        }
        public LogServiceConfigurationElement(string name, string keyword, string filePath, GenerateMode generateMode, LogFileType logFileType, string controlFileQuantity, string logFileNameFormat, string csvHeader)
        {
            base["name"] = name;
            base["keyword"] = keyword;
            base["filePath"] = filePath;
            base["generateMode"] = generateMode;
            base["fileType"] = logFileType;
            base["controlFileQuantity"] = controlFileQuantity;
            base["logFileNameFormat"] = logFileNameFormat;
            base["csvHeader"] = csvHeader;
        }
        [ConfigurationProperty("name", IsRequired = true, IsKey = true)]
        public string Name
        {
            get { return (string)this["name"]; }
            set { this["name"] = value; }
        }
        [ConfigurationProperty("keyword", IsRequired = true)]
        public string Keyword
        {
            get { return (string)this["keyword"]; }
            set { this["keyword"] = value; }
        }
        [ConfigurationProperty("filePath", IsRequired = true)]
        public string FilePath
        {
            get { return (string)this["filePath"]; }
            set { this["filePath"] = value; }
        }
        [ConfigurationProperty("generateMode", IsRequired = true)]
        public GenerateMode GenerateMode
        {
            get { return (GenerateMode)this["generateMode"]; }
            set { this["generateMode"] = value; }
        }
        [ConfigurationProperty("fileType", IsRequired = true)]
        public LogFileType FileType
        {
            get { return (LogFileType)this["fileType"]; }
            set { this["fileType"] = value; }
        }
        [ConfigurationProperty("controlFileQuantity", IsRequired = true)]
        public int ControlFileQuantity
        {
            get { return (int)this["controlFileQuantity"]; }
            set { this["controlFileQuantity"] = value; }
        }
        [ConfigurationProperty("logFileNameFormat", IsRequired = true)]
        public string LogFileNameFormat
        {
            get { return (string)this["logFileNameFormat"]; }
            set { this["logFileNameFormat"] = value; }
        }
        [ConfigurationProperty("csvHeader", IsRequired = false)]
        public string CsvHeader
        {
            get { return (string)this["csvHeader"]; }
            set { this["csvHeader"] = value; }
        }
    }
}
