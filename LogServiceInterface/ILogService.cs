using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LogServiceInterface
{
    public interface ILogService
    {
        /// <summary>
        /// 存储之前引发的事件，同步方法
        /// </summary>
        event Action<MessageItem> BeforeSaveToFileEvent;
        /// <summary>
        /// 存储到数据库的事件，异步方法
        /// </summary>
        event Action<List<MessageItem>> SaveToDBEvent;

        /// <summary>
        /// 将日志消息显示到UI，支持跨线程访问
        /// </summary>
        event Action<MessageItem> ShowOnUIEvent;

        /// <summary>
        /// 获取或设置当前的日志信息在存储的时候是否在控制台进行输出，默认不输出。
        /// </summary>
        bool ConsoleOutput { get; set; }

        /// <summary>
        /// 标识LogService是否初始化与是否初始化成
        /// </summary>
        bool InitSuccess { get; }


        /// <summary>
        /// 初始化日志服务
        /// </summary>
        /// <returns></returns>
        bool Init(params object[] parmeters);

        /// <summary>
        /// 设置日志的存储等级，高于该等级的才会被存储
        /// </summary>
        /// <param name="degree">登记信息</param>
        void SetMessageDegree(MessageDegree degree);

        /// <summary>
        /// 获取设置的日志存储等级
        /// </summary>
        /// <returns></returns>
        MessageDegree GetMessageDegree();

        /// <summary>
        /// 关闭日志服务，释放资源
        /// </summary>
        void Close();

        [Obsolete("此方法已过时,将删除,请使用新方法", false)]
        void WriteLog(string keyword, string text, MessageDegree degree);

        [Obsolete("此方法已过时,将删除,请使用新方法", false)]
        void WriteLog(string text, MessageDegree degree);

        [Obsolete("此方法已过时,将删除,请使用新方法", false)]
        void WriteLog(string keyWord, string text, Exception ex);

        [Obsolete("此方法已过时,将删除,请使用新方法", false)]
        void WriteLog(string keyWord, Exception ex);

        [EditorBrowsable(EditorBrowsableState.Never)]
        void InternalLog(string keyword, string text, MessageDegree degree, int errorCode = 0, Exception ex = null, List<string> objs = null);
        [EditorBrowsable(EditorBrowsableState.Never)]
        void InternalLog(Enum keword, string text, MessageDegree degree, int errorCode = 0, Exception ex = null, List<string> objs = null);

        
        void LogDebug(Enum keyword, string text);

        [EditorBrowsable(EditorBrowsableState.Never)]
        void LogDebug(string keyword, string text);

        
        void LogInfo(Enum keyword, string text);

        [EditorBrowsable(EditorBrowsableState.Never)]
        void LogInfo(string keyword, string text);

        
        void LogWarn(Enum keyword, string text);

        [EditorBrowsable(EditorBrowsableState.Never)]
        void LogWarn(string keyword, string text);

        
        void LogError(Enum keyword, string text);

        [EditorBrowsable(EditorBrowsableState.Never)]
        void LogError(string keyword, string text);

        [EditorBrowsable(EditorBrowsableState.Never)]
        void LogError(Enum keyword, string text, int errorCode = 0);

        [EditorBrowsable(EditorBrowsableState.Never)]
        void LogError(string keyword, string text, int errorCode = 0);

        
        void LogFatal(Enum keyword, string text);

        [EditorBrowsable(EditorBrowsableState.Never)]
        void LogFatal(string keyword, string text);

        [EditorBrowsable(EditorBrowsableState.Never)]
        void LogFatal(Enum keyword, string text, int errorCode = 0);

        [EditorBrowsable(EditorBrowsableState.Never)]
        void LogFatal(string keyword, string text, int errorCode = 0);

        
        void LogException(Enum keyword, Exception ex);

        [EditorBrowsable(EditorBrowsableState.Never)]
        void LogException(string keyword, Exception ex);

        [EditorBrowsable(EditorBrowsableState.Never)]
        void LogException(Enum keyword, Exception ex, int errorCode = 0);

        [EditorBrowsable(EditorBrowsableState.Never)]
        void LogException(string keyword, Exception ex, int errorCode = 0);

        
        void LogException(Enum keyword, string text, Exception ex);

        [EditorBrowsable(EditorBrowsableState.Never)]
        void LogException(string keyword, string text, Exception ex);

        [EditorBrowsable(EditorBrowsableState.Never)]
        void LogException(Enum keyword, string text, Exception ex, int errorCode = 0);

        [EditorBrowsable(EditorBrowsableState.Never)]
        void LogException(string keyword, string text, Exception ex, int errorCode = 0);

        [EditorBrowsable(EditorBrowsableState.Never)]
        void LogNoneObjs(Enum keyword, List<string> objs);

        [EditorBrowsable(EditorBrowsableState.Never)]
        void LogNoneObjs(string keyword, List<string> objs);

        [EditorBrowsable(EditorBrowsableState.Never)]
        void LogAnyString(string text);

        [EditorBrowsable(EditorBrowsableState.Never)]
        void LogAnyString(Enum keyword, string text);

        [EditorBrowsable(EditorBrowsableState.Never)]
        void LogAnyString(string keyword, string text);

        [EditorBrowsable(EditorBrowsableState.Never)]
        void LogNewLine();
        string GetLogSavePath();
    }
}
