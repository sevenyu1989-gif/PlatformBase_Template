using Opal.Mvvm;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LogService.Common
{
    public class LogConfigGroupModel : BindableBase
    {
        private string _FilePath;
        public string FilePath
        {
            get { return _FilePath; }
            set { SetProperty(ref _FilePath, value); }
        }
        private GenerateMode _GenerateMode;
        public GenerateMode GenerateMode
        {
            get { return _GenerateMode; }
            set { SetProperty(ref _GenerateMode, value); }
        }
        private int _ControlFileQuantity;
        public int ControlFileQuantity
        {
            get { return _ControlFileQuantity; }
            set { SetProperty(ref _ControlFileQuantity, value); }
        }
        private string _LogFileNameFormat;
        public string LogFileNameFormat
        {
            get { return _LogFileNameFormat; }
            set { SetProperty(ref _LogFileNameFormat, value); }
        }

        public ObservableCollection<LogConfigModel> LogConfigs { get; set; } = new ObservableCollection<LogConfigModel>();
    }

    public class LogConfigModel : BindableBase
    {
        private string _Name;
        public string Name
        {
            get { return _Name; }
            set { SetProperty(ref _Name, value); }
        }
        private List<string> _Keyword;
        public List<string> Keyword
        {
            get { return _Keyword; }
            set { SetProperty(ref _Keyword, value); }
        }
        private string _FilePath;
        public string FilePath
        {
            get { return _FilePath; }
            set { SetProperty(ref _FilePath, value); }
        }
        private GenerateMode _GenerateMode;
        public GenerateMode GenerateMode
        {
            get { return _GenerateMode; }
            set { SetProperty(ref _GenerateMode, value); }
        }
        private LogFileType _FileType;
        public LogFileType FileType
        {
            get { return _FileType; }
            set { SetProperty(ref _FileType, value); }
        }
        private int _ControlFileQuantity;
        public int ControlFileQuantity
        {
            get { return _ControlFileQuantity; }
            set { SetProperty(ref _ControlFileQuantity, value); }
        }
        private string _LogFileNameFormat;
        public string LogFileNameFormat
        {
            get { return _LogFileNameFormat; }
            set { SetProperty(ref _LogFileNameFormat, value); }
        }
        private List<string> _CsvHeader;
        public List<string> CsvHeader
        {
            get { return _CsvHeader; }
            set { SetProperty(ref _CsvHeader, value); }
        }
    }
}
