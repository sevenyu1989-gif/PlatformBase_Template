using System;
using System.Collections.Generic;
using System.Configuration;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DemoService
{
    public class ServiceConfig
    {
        public ServiceConfigurationStore Store { get; set; }
        public ServiceConfig()
        {
            Store = new ServiceConfigurationStore();
        }

        public ServiceConfigurationSection LoadDemoServiceConfigFromFile()
        {
            ServiceConfigurationSection section = Store.RetrieveDemoServiceConfigurationSection();
            return section;
        }
    }

    public class ServiceConfigurationStore
    {
        private Configuration config = null!;

        public ServiceConfigurationSection RetrieveDemoServiceConfigurationSection()
        {
            ExeConfigurationFileMap exeMap = new ExeConfigurationFileMap() { ExeConfigFilename = "DemoServiceConfig.config" };
            config = ConfigurationManager.OpenMappedExeConfiguration(exeMap, ConfigurationUserLevel.None);
            return (config.GetSection("demoServiceConfigGroup") as ServiceConfigurationSection)!;
        }

        public void SaveCfg(string iocName, string dataA, string dataB)
        {
            ServiceConfigurationSection section = this.RetrieveDemoServiceConfigurationSection();
            foreach (ServiceConfigurationElement element in section.Services)
            {
                if (element.IocName == iocName)
                {
                    element.DataA = dataA;
                    element.DataB = dataB;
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
            get { return "demoServiceConfig"; }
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
        public ServiceConfigurationElement(string iocName, string dataA, string dataB)
        {
            base["iocName"] = iocName;
            base["dataA"] = dataA;
            base["dataB"] = dataB;
        }

        [ConfigurationProperty("iocName", IsRequired = true, IsKey = true)]
        public string IocName
        {
            get { return (string)this["iocName"]; }
            set { this["iocName"] = value; }
        }

        [ConfigurationProperty("dataA", IsRequired = true)]
        public string DataA
        {
            get { return (string)this["dataA"]; }
            set { this["dataA"] = value; }
        }

        [ConfigurationProperty("dataB", IsRequired = true)]
        public string DataB
        {
            get { return (string)this["dataB"]; }
            set { this["dataB"] = value; }
        }
    }
}
