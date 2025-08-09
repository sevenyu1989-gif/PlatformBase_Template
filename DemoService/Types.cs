using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DemoService
{
    /*
     * 简单服务可以不使用如下定义
     * 直接使用字符串作为日志关键字如:
     * LogServiceAgent.LogDebug("DB, DemoService", "DemoService初始化成功");
     */
    [Flags]
    internal enum DemoServiceLogKeywordType
    {
        DB = 1 << 0,
        DemoService = 1 << 1,
    }
    internal static class DemoServiceLogKeyword
    {
        //根据需要自由组合定义
        public static DemoServiceLogKeywordType All = DemoServiceLogKeywordType.DB | DemoServiceLogKeywordType.DemoService;
        //public static DemoServiceLogKeywordType Custom = DemoServiceLogKeywordType.CustomA | DemoServiceLogKeywordType.CustomB | DemoServiceLogKeywordType.CustomC;
    }
}
