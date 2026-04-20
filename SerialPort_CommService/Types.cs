using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SerialPort_CommService
{
    /*
     * 简单服务可以不使用如下定义
     * 直接使用字符串作为日志关键字如:
     * LogServiceAgent.LogDebug("DB, SerialPortService", "SerialPortService初始化成功");
     */
    [Flags]
    internal enum SerialPortLogKeywordType
    {
        DB = 1 << 0,
        SerialPortService = 1 << 1,
    }
    internal static class SerialPortLogKeyword
    {
        //根据需要自由组合定义
        public static SerialPortLogKeywordType All = SerialPortLogKeywordType.DB | SerialPortLogKeywordType.SerialPortService;
        //public static SerialPortLogKeywordType Custom = SerialPortLogKeywordType.CustomA | SerialPortLogKeywordType.CustomB | SerialPortLogKeywordType.CustomC;
    }
}
