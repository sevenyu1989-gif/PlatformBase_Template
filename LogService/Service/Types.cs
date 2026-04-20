using LogServiceInterface;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LogService
{
    [Flags]
    internal enum LogServiceKeywordType
    {
        DB = 1 << 0, // 数据库
        LogService = 1 << 1, // 日志服务
    }
    internal static class LogServiceKeyword
    {
        public static LogServiceKeywordType All = LogServiceKeywordType.DB | LogServiceKeywordType.LogService;
    }
    /// <summary>
    /// 文件存储格式
    /// </summary>
    public enum LogFileType
    {
        TXT,
        CSV,
    }

    /// <summary>
    /// 日志文件输出模式
    /// </summary>
    public enum GenerateMode
    {
        None,
        ByEveryMinute,
        ByEveryHour,
        ByEveryDay,
        ByEveryWeek,
        ByEveryMonth,
        ByEverySeason,
        ByEveryYear,
    }

    public class LogConfigGroup
    {
        /// <summary>
        /// 存储文件的路径，如果设置为空，就不进行存储。
        /// </summary>
        public string FilePath { get; set; } = ".\\Logs\\";
        /// <summary>
        /// 文件的存储模式，默认按照每日来存储
        /// </summary>
        public GenerateMode GenerateMode { get; set; } = GenerateMode.ByEveryDay;
        /// <summary>
        /// 控制文件的数量，小于1则不进行任何操作，当设置为10的时候，就限制文件数量为10。
        /// </summary>
        public int ControlFileQuantity { get; set; } = 10;
        /// <summary>
        /// 日志文件的头标志
        /// </summary>
        public string LogFileNameFormat { get; set; } = "Logs_";

        public List<LogConfig> LogConfigs { get; set; } = new List<LogConfig>();
    }

    public class LogConfig
    {
        public string Name { get; set; }
        public List<string> Keyword { get; set; } = new List<string>();
        public string FilePath { get; set; } = ".\\Logs\\";
        public GenerateMode GenerateMode { get; set; } = GenerateMode.ByEveryDay;
        public LogFileType LogFileType { get; set; } = LogFileType.TXT;
        public int ControlFileQuantity { get; set; } = 10;
        public string LogFileNameFormat { get; set; } = "Logs_";
        public List<string> CsvHeader { get; set; } = new List<string>();

    }
}
