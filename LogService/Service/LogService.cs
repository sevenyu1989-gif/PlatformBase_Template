using LogServiceInterface;
using Opal;
using Opal.Ioc;
using System.Collections.Concurrent;
using System.Globalization;
using System.IO;
using System.Text;
using System.Text.RegularExpressions;
using System.Windows;

namespace LogService
{
    [ServiceStander(typeof(ILogService))]
    public class LogService : ILogService
    {
        public event Action<MessageItem> BeforeSaveToFileEvent;
        public event Action<MessageItem> ShowOnUIEvent;
        public event Action<List<MessageItem>> SaveToDBEvent;

        private MessageDegree messageDegree = MessageDegree.DEBUG;
        private int messageQueueCount = 0;
        private int deleteFileControl = 0;
        private int logThreadCycleSleepTime = 50;
        private long OnUICacheCount = 0;
        private CancellationTokenSource cancellationTokenSource;
        private ConcurrentQueue<MessageItem> messageQueue = new ConcurrentQueue<MessageItem>();

        [ServiceIocName]
        public string ServiceName => "LogService";
        public LogConfigGroup LogCfg { get; set; } = new LogConfigGroup();
        public bool ConsoleOutput { get; set; } = false;

        [ServiceInitStatus]
        public bool InitSuccess { get; private set; } = false;

        public LogService(IContainerProvider containerProvider)
        {

        }

        public bool Init(params object[] parmeters)
        {
            try
            {
                LogCfg = parmeters[0] as LogConfigGroup;
                PrepareDirectory();

                cancellationTokenSource = new CancellationTokenSource();
                Task.Factory.StartNew(LogQueueExecute, cancellationTokenSource.Token, TaskCreationOptions.LongRunning, TaskScheduler.Default);
                WriteDescrition($"{DateTime.Now}日志服务启动成功!");
                return true;
            }
            catch (Exception ex)
            {
                InitSuccess = false;
                System.Diagnostics.Debug.WriteLine($"日志服务初始化异常:{ex}");
                return false;
            }

        }

        private void LogQueueExecute()
        {
            try
            {
                //程序启动删除过期日志文件
                DeleteOldLogFiles(LogCfg.ControlFileQuantity, LogCfg.FilePath, LogCfg.LogFileNameFormat, LogFileType.TXT);
                foreach (var logConfig in LogCfg.LogConfigs)
                    DeleteOldLogFiles(logConfig.ControlFileQuantity, logConfig.FilePath, logConfig.LogFileNameFormat, logConfig.LogFileType);
            }
            catch (Exception ex)
            {
                messageQueue.Enqueue(new MessageItem() { Degree = MessageDegree.FATAL, Text = GetSaveStringFromException("日志服务启动删除过期日志异常", ex), Keyword = "DB" });
            }

            while (!cancellationTokenSource.IsCancellationRequested)
            {
                try
                {
                    if (messageQueue.IsEmpty) { Thread.Sleep(500); continue; }

                    if (deleteFileControl > 1000) deleteFileControl = 0;
                    deleteFileControl++;
                    //每1000次删除一次过期文件
                    if (deleteFileControl == 1000) DeleteOldLogFiles(LogCfg.ControlFileQuantity, LogCfg.FilePath, LogCfg.LogFileNameFormat, LogFileType.TXT);

                    List<MessageItem> messageItems = new List<MessageItem>();
                    messageQueueCount = messageQueue.Count;
                    //如果堆积超过1百万条数据直接销毁,不在记录
                    if (messageQueueCount > 1_000_000)
                    {
                        while (messageQueue.TryDequeue(out MessageItem _)) { }
                        logThreadCycleSleepTime = 1;
                        messageQueue.Enqueue(new MessageItem() { Degree = MessageDegree.FATAL, Text = $"日志队列过大:{messageQueueCount},已销毁部分日志!日志处理线程速度设置成1,可能影响整机性能!", Keyword = "DB" });
                        continue;
                    }

                    for (int i = 0; i < messageQueueCount; i++)
                    {
                        if (messageQueue.TryDequeue(out MessageItem messageItem))
                        {
                            BeforeSaveToFileEvent?.Invoke(messageItem);

                            //回调事件,如果超过1000条数据,则不显示到屏幕
                            if (Interlocked.Read(ref OnUICacheCount) < 1000)
                            {
                                OnShowOnUI(messageItem);
                                //输出到控制台
                                if (!messageItem.Ignore && ConsoleOutput) ConsoleWriteLog(messageItem);
                            }

                            if (!messageItem.Ignore) messageItems.Add(messageItem);
                        }
                    }
                    //数据库回调事件
                    OnSaveToDB(messageItems);
                    //写入Logs总文件
                    string logSaveFileName = GetFileSaveName(LogCfg.FilePath, LogCfg.GenerateMode, LogCfg.LogFileNameFormat, LogFileType.TXT);
                    if (!string.IsNullOrWhiteSpace(logSaveFileName))
                    {
                        string context = MessageFormate(messageItems, LogFileType.TXT);
                        using (StreamWriter sw = new StreamWriter(logSaveFileName, true, Encoding.UTF8))
                        {
                            sw.Write(context);
                            sw.Flush();
                        }
                    }

                    foreach (var logConfig in LogCfg.LogConfigs)
                    {
                        //处理定义的子日志文件
                        string logFileSaveName = GetFileSaveName(logConfig.FilePath, logConfig.GenerateMode, logConfig.LogFileNameFormat, logConfig.LogFileType);
                        if (!string.IsNullOrWhiteSpace(logFileSaveName))
                        {
                            List<MessageItem> filterMessageItems = new List<MessageItem>();
                            messageItems.ForEach(m =>
                            {
                                //检查messageItem中keyword是否包含在logConfig.Keyword中,如果包含则添加到filterMessageItems中
                                if (logConfig.Keyword.Count == 0 || logConfig.Keyword.Any(k => m.Keyword.Contains(k)))
                                {
                                    filterMessageItems.Add(m);
                                }
                            });
                            string csvHeader = "";
                            if (logConfig.LogFileType == LogFileType.CSV && !File.Exists(logFileSaveName))
                            {
                                logConfig.CsvHeader.ForEach(h => csvHeader += h + ",");
                                csvHeader = csvHeader.TrimEnd(',') + Environment.NewLine;
                            }
                            string context = csvHeader + MessageFormate(filterMessageItems, logConfig.LogFileType);
                            if (!string.IsNullOrWhiteSpace(context))
                                using (StreamWriter sw = new StreamWriter(logFileSaveName, true, Encoding.UTF8))
                                {
                                    sw.Write(context);
                                    sw.Flush();
                                }
                        }
                        //每1000次删除一次过期文件
                        if (deleteFileControl == 1000) DeleteOldLogFiles(logConfig.ControlFileQuantity, logConfig.FilePath, logConfig.LogFileNameFormat, logConfig.LogFileType);
                    }

                    Thread.Sleep(logThreadCycleSleepTime);
                }
                catch (Exception ex)
                {
                    System.Diagnostics.Debug.WriteLine($"日志服务异常:{ex}");
                    messageQueue.Enqueue(new MessageItem() { Degree = MessageDegree.FATAL, Text = $"日志记录异常,日志可能部分丢失.{Environment.NewLine}" + GetSaveStringFromException("LogServiceSelf", ex), Keyword = "DB" });
                }
            }
        }

        public void SetMessageDegree(MessageDegree degree)
        {
            messageDegree = degree;
        }

        public MessageDegree GetMessageDegree()
        {
            return messageDegree;
        }

        [ServiceCloseMethod]
        public void Close()
        {
            cancellationTokenSource?.Cancel();
            InitSuccess = false;
        }

        private void PrepareDirectory()
        {
            //检查文件夹
            if (!Directory.Exists(LogCfg.FilePath)) Directory.CreateDirectory(LogCfg.FilePath);
            LogCfg.LogConfigs.ForEach(x => { if (!Directory.Exists(x.FilePath)) Directory.CreateDirectory(x.FilePath); });
        }

        private void OnShowOnUI(MessageItem messageItem)
        {
            if (ShowOnUIEvent != null)
            {
                Interlocked.Increment(ref OnUICacheCount);
                Task.Run(() =>
                {
                    Application.Current.Dispatcher.Invoke(System.Windows.Threading.DispatcherPriority.ApplicationIdle, new Action(() =>
                    {
                        try
                        {
                            //UI界面输出限制1000条,超过1000条则不输出
                            if (Interlocked.Read(ref OnUICacheCount) >= 1000) ShowOnUIEvent(new MessageItem() { Degree = MessageDegree.WARN, Text = "日志输出速度过大,已抛弃部分UI日志输出,请控制日志输出速度!", Keyword = "DB" });
                            ShowOnUIEvent(messageItem);
                        }
                        catch (NullReferenceException) { }
                        finally
                        {
                            Interlocked.Decrement(ref OnUICacheCount);
                        }
                    }));
                });
            }
        }
        private void OnSaveToDB(List<MessageItem> messageItems)
        {
            Task.Run(() => { SaveToDBEvent?.Invoke(messageItems); });
        }

        private void ConsoleWriteLog(MessageItem messageItem)
        {
            if (messageItem.Degree == MessageDegree.DEBUG) Console.ForegroundColor = ConsoleColor.DarkGray;
            else if (messageItem.Degree == MessageDegree.INFO) Console.ForegroundColor = ConsoleColor.White;
            else if (messageItem.Degree == MessageDegree.WARN) Console.ForegroundColor = ConsoleColor.Yellow;
            else if (messageItem.Degree == MessageDegree.ERROR) Console.ForegroundColor = ConsoleColor.Red;
            else if (messageItem.Degree == MessageDegree.FATAL) Console.ForegroundColor = ConsoleColor.DarkRed;
            else Console.ForegroundColor = ConsoleColor.White;

            Console.WriteLine(messageItem.ToString());
        }

        /// <summary>
        /// 通过异常文本格式化成字符串用于保存或发送
        /// </summary>
        /// <param name="text">文本消息</param>
        /// <param name="ex">异常</param>
        /// <returns>异常最终信息</returns>
        public static string GetSaveStringFromException(string text, Exception ex)
        {
            StringBuilder builder = new StringBuilder(text);

            if (ex != null)
            {
                if (!string.IsNullOrEmpty(text))
                {
                    builder.Append(Environment.NewLine);
                }

                try
                {
                    builder.Append("  错误信息: ");
                    builder.Append(ex.Message);
                    builder.Append(Environment.NewLine);
                    builder.Append("  错误源: ");
                    builder.Append(ex.Source);
                    builder.Append(Environment.NewLine);
                    builder.Append("  错误堆栈: ");
                    builder.Append(Environment.NewLine);
                    builder.Append(ex.StackTrace);
                    builder.Append(Environment.NewLine);
                    builder.Append("  错误类型: ");
                    builder.Append(ex.GetType().ToString());
                    builder.Append(Environment.NewLine);
                    builder.Append("  错误方法: ");
                    builder.Append(ex.TargetSite?.ToString());
                }
                catch
                {

                }
                builder.Append(Environment.NewLine);
                builder.Append("/=================================================[    Exception    ]================================================/");
            }

            return builder.ToString();
        }

        public void WriteDescrition(string description)
        {
            if (string.IsNullOrEmpty(description)) return;

            // 和上面的文本之间追加一行空行
            StringBuilder stringBuilder = new StringBuilder();
            stringBuilder.Append(Environment.NewLine);
            stringBuilder.Append("/");

            int count = 118 - CalculateStringOccupyLength(description);
            if (count >= 8)
            {
                int count_1 = (count - 8) / 2;
                AppendCharToStringBuilder(stringBuilder, '*', count_1);
                stringBuilder.Append("   ");
                stringBuilder.Append(description);
                stringBuilder.Append("   ");
                if (count % 2 == 0)
                {
                    AppendCharToStringBuilder(stringBuilder, '*', count_1);
                }
                else
                {
                    AppendCharToStringBuilder(stringBuilder, '*', count_1 + 1);
                }
            }
            else if (count >= 2)
            {
                int count_1 = (count - 2) / 2;
                AppendCharToStringBuilder(stringBuilder, '*', count_1);
                stringBuilder.Append(description);
                if (count % 2 == 0)
                {
                    AppendCharToStringBuilder(stringBuilder, '*', count_1);
                }
                else
                {
                    AppendCharToStringBuilder(stringBuilder, '*', count_1 + 1);
                }
            }
            else
            {
                stringBuilder.Append(description);
            }

            stringBuilder.Append("/");
            stringBuilder.Append(Environment.NewLine);
            InternalEnqueue(MessageDegree.None, null, stringBuilder.ToString());
        }

        private int CalculateStringOccupyLength(string str)
        {
            if (string.IsNullOrEmpty(str)) return 0;
            int result = 0;
            for (int i = 0; i < str.Length; i++)
            {
                if (str[i] >= 0x4e00 && str[i] <= 0x9fbb)
                {
                    result += 2;
                }
                else
                {
                    result += 1;
                }
            }
            return result;
        }

        private void AppendCharToStringBuilder(StringBuilder sb, char c, int count)
        {
            for (int i = 0; i < count; i++)
            {
                sb.Append(c);
            }
        }

        private string MessageFormate(List<MessageItem> messages, LogFileType logFileType)
        {

            StringBuilder stringBuilder = new StringBuilder();

            foreach (var message in messages)
            {
                //如果文件存储格式为TXT，则需要添加等级和时间等信息
                switch (logFileType)
                {
                    case LogFileType.TXT:
                        if (message.Degree != MessageDegree.None || (message.Degree == MessageDegree.None && message.Objects != null && message.Objects.Count > 0))
                        {
                            stringBuilder.Append(GetDegreeDescription(message.Degree));

                            stringBuilder.Append(message.Time.ToString("yyyy-MM-dd HH:mm:ss.fff"));
                            stringBuilder.Append(" Thread:[");
                            stringBuilder.Append(message.ThreadId.ToString("D3"));
                            stringBuilder.Append("] ");

                            if (message.ErrorCode != 0)
                            {
                                stringBuilder.Append("ErrorCode:[0x");
                                stringBuilder.Append(message.ErrorCode.ToString("X"));
                                stringBuilder.Append("] ");
                            }

                            if (!string.IsNullOrEmpty(message.Keyword))
                            {
                                stringBuilder.Append("[");
                                stringBuilder.Append(message.Keyword);
                                stringBuilder.Append("]: ");
                            }

                            //处理List<string>内容
                            if (message.Objects != null && message.Objects.Count > 0)
                            {
                                stringBuilder.Append(" [");
                                stringBuilder.Append(ListObjsFormate(message.Objects));
                                stringBuilder.Append("] ");
                            }
                        }

                        stringBuilder.Append(message.Text);
                        stringBuilder.Append(Environment.NewLine);
                        break;
                    case LogFileType.CSV:
                        stringBuilder.Append(ListObjsFormate(message.Objects));
                        stringBuilder.Append(Environment.NewLine);
                        break;
                    default:
                        break;
                }
            }

            return stringBuilder.ToString();
        }

        private string GetDegreeDescription(MessageDegree degree)
        {
            switch (degree)
            {
                case MessageDegree.DEBUG: return "[Debug] ";
                case MessageDegree.INFO: return "[Info ] ";
                case MessageDegree.WARN: return "[Warn ] ";
                case MessageDegree.ERROR: return "[Error] ";
                case MessageDegree.FATAL: return "[Fatal] ";
                case MessageDegree.None: return "[None ] ";
                default: return "None";
            }
        }

        private string GetFileSaveName(string filePath, GenerateMode generateMode, string logFileNameFormat, LogFileType logFileType)
        {
            if (string.IsNullOrEmpty(filePath)) return string.Empty;

            string filtType = logFileType == LogFileType.CSV ? ".csv" : ".txt";
            //通过正则提取字符串{YYYYMMDD}\hour_{HH}中{}中的内容
            var timeFormateGroup = Regex.Matches(logFileNameFormat, @"\{([^}]*)\}");
            if (timeFormateGroup.Count != 0)
            {
                DateTime currentTime = DateTime.Now;
                foreach (Match match in timeFormateGroup)
                {
                    string timeFormat = match.Groups[1].Value;
                    logFileNameFormat = logFileNameFormat.Replace(match.Value, currentTime.ToString(timeFormat));
                }
                var path = Path.Combine(filePath, logFileNameFormat + filtType);
                string pathDirectory = Path.GetDirectoryName(path);
                if (!Directory.Exists(pathDirectory))
                    Directory.CreateDirectory(pathDirectory);
                return path;
            }

            switch (generateMode)
            {
                case GenerateMode.ByEveryMinute:
                    return Path.Combine(filePath, logFileNameFormat + DateTime.Now.ToString("yyyyMMdd_HHmm") + filtType);
                case GenerateMode.ByEveryHour:
                    return Path.Combine(filePath, logFileNameFormat + DateTime.Now.ToString("yyyyMMdd_HH") + filtType);
                case GenerateMode.ByEveryDay:
                    return Path.Combine(filePath, logFileNameFormat + DateTime.Now.ToString("yyyyMMdd") + filtType);
                case GenerateMode.ByEveryWeek:
                    {
                        GregorianCalendar gc = new GregorianCalendar();
                        int weekOfYear = gc.GetWeekOfYear(DateTime.Now, CalendarWeekRule.FirstDay, DayOfWeek.Monday);
                        return Path.Combine(filePath, logFileNameFormat + DateTime.Now.Year + "_W" + weekOfYear + filtType);
                    }
                case GenerateMode.ByEveryMonth:
                    return Path.Combine(filePath, logFileNameFormat + DateTime.Now.ToString("yyyy_MM") + filtType);
                case GenerateMode.ByEverySeason:
                    return Path.Combine(filePath, logFileNameFormat + DateTime.Now.Year + "_Q" + (DateTime.Now.Month / 3 + 1) + filtType);
                case GenerateMode.ByEveryYear:
                    return Path.Combine(filePath, logFileNameFormat + DateTime.Now.Year + filtType);
                default: return string.Empty;
            }
        }


        private void DeleteOldLogFiles(int controlFileQuantity, string filePath, string logFileHeaderString, LogFileType logFileType)
        {
            // 如果配置最大的文件数量，就进行删除操作，需要注意的是提高删除的速度
            if (controlFileQuantity > 1)
            {
                try
                {
                    string[] files = GetExistLogFileNames(filePath, logFileHeaderString, logFileType);
                    if (files.Length > controlFileQuantity)
                    {
                        List<FileInfo> fileInfos = new List<FileInfo>();
                        for (int i = 0; i < files.Length; i++)
                        {
                            fileInfos.Add(new FileInfo(files[i]));
                        }

                        fileInfos.Sort(new Comparison<FileInfo>((m, n) =>
                        {
                            return m.CreationTime.CompareTo(n.CreationTime);
                        }));

                        for (int i = 0; i < fileInfos.Count - controlFileQuantity; i++)
                        {
                            File.Delete(fileInfos[i].FullName);
                        }
                    }
                }
                catch
                {

                }
            }
        }
        /// <summary>
        /// 返回所有的日志文件名称，返回一个列表
        /// </summary>
        /// <returns>所有的日志文件信息</returns>
        public string[] GetExistLogFileNames(string filePath, string logFileHeaderString, LogFileType logFileType)
        {
            if (!string.IsNullOrEmpty(filePath))
                return Directory.GetFiles(filePath, logFileHeaderString + (logFileType == LogFileType.TXT ? "*.txt" : "*.csv"));
            else
                return new string[] { };
        }

        private void InternalEnqueue(MessageDegree degree, string keyword, string text, int errorCode = 0, List<string> objs = null)
        {
            if (degree <= messageDegree)
            {
                MessageItem item = new MessageItem()
                {
                    ThreadId = Thread.CurrentThread.ManagedThreadId,
                    Keyword = keyword ?? string.Empty,
                    Degree = degree,
                    Text = text ?? string.Empty,
                    ErrorCode = errorCode,
                    Objects = objs,
                };
                messageQueue.Enqueue(item);
            }
        }

        private string ListObjsFormate<T>(List<T> objs)
        {
            StringBuilder sb = new StringBuilder();
            if (objs == null || objs.Count == 0) return Environment.NewLine;
            foreach (var obj in objs)
            {
                if (obj == null)
                    sb.Append("Null");
                else
                    sb.Append(obj.ToString());
                sb.Append(",");
            }
            if (sb.Length > 0)
            {
                sb.Remove(sb.Length - 1, 1); // 移除最后一个逗号
            }
            return sb.ToString();
        }

        public void WriteLog(string keyword, string text, MessageDegree degree)
        {
            InternalEnqueue(degree, keyword, text);
        }

        public void WriteLog(string text, MessageDegree degree)
        {
            InternalEnqueue(degree, string.Empty, text);
        }

        public void WriteLog(string keyWord, string text, Exception ex)
        {
            InternalEnqueue(MessageDegree.FATAL, keyWord, GetSaveStringFromException(text, ex));
        }

        public void WriteLog(string keyWord, Exception ex)
        {
            InternalEnqueue(MessageDegree.FATAL, keyWord, GetSaveStringFromException(string.Empty, ex));
        }

        public void InternalLog(string keyword, string text, MessageDegree degree, int errorCode = 0, Exception ex = null, List<string> objs = null)
        {
            InternalEnqueue(degree, keyword, ex == null ? text : GetSaveStringFromException(text, ex), errorCode, objs);
        }

        public void InternalLog(Enum keword, string text, MessageDegree degree, int errorCode = 0, Exception ex = null, List<string> objs = null)
        {
            InternalEnqueue(degree, keword != null ? keword.ToString() : string.Empty, ex == null ? text : GetSaveStringFromException(text, ex), errorCode, objs);
        }

        public void LogDebug(Enum keyword, string text)
        {
            InternalEnqueue(MessageDegree.DEBUG, keyword != null ? keyword.ToString() : string.Empty, text);
        }

        public void LogInfo(Enum keyword, string text)
        {
            InternalEnqueue(MessageDegree.INFO, keyword != null ? keyword.ToString() : string.Empty, text);
        }

        public void LogWarn(Enum keyword, string text)
        {
            InternalEnqueue(MessageDegree.WARN, keyword != null ? keyword.ToString() : string.Empty, text);
        }

        public void LogError(Enum keyword, string text)
        {
            InternalEnqueue(MessageDegree.ERROR, keyword != null ? keyword.ToString() : string.Empty, text);
        }

        public void LogError(Enum keyword, string text, int errorCode = 0)
        {
            InternalEnqueue(MessageDegree.ERROR, keyword != null ? keyword.ToString() : string.Empty, text, errorCode);
        }

        public void LogFatal(Enum keyword, string text)
        {
            InternalEnqueue(MessageDegree.FATAL, keyword != null ? keyword.ToString() : string.Empty, text);
        }

        public void LogFatal(Enum keyword, string text, int errorCode = 0)
        {
            InternalEnqueue(MessageDegree.FATAL, keyword != null ? keyword.ToString() : string.Empty, text, errorCode);
        }

        public void LogException(Enum keyword, Exception ex)
        {
            InternalEnqueue(MessageDegree.FATAL, keyword != null ? keyword.ToString() : string.Empty, GetSaveStringFromException(string.Empty, ex));
        }

        public void LogException(Enum keyword, Exception ex, int errorCode = 0)
        {
            InternalEnqueue(MessageDegree.FATAL, keyword != null ? keyword.ToString() : string.Empty, GetSaveStringFromException(string.Empty, ex), errorCode);
        }

        public void LogException(Enum keyword, string text, Exception ex)
        {
            InternalEnqueue(MessageDegree.FATAL, keyword != null ? keyword.ToString() : string.Empty, GetSaveStringFromException(text, ex));
        }

        public void LogException(Enum keyword, string text, Exception ex, int errorCode = 0)
        {
            InternalEnqueue(MessageDegree.FATAL, keyword != null ? keyword.ToString() : string.Empty, GetSaveStringFromException(text, ex), errorCode);
        }

        public void LogNoneObjs(Enum keyword, List<string> objs)
        {
            InternalEnqueue(MessageDegree.None, keyword != null ? keyword.ToString() : string.Empty, string.Empty, 0, objs);
        }

        public void LogAnyString(string text)
        {
            InternalEnqueue(MessageDegree.None, string.Empty, text);
        }

        public void LogAnyString(Enum keyword, string text)
        {
            InternalEnqueue(MessageDegree.None, keyword != null ? keyword.ToString() : string.Empty, text);
        }

        public void LogNewLine()
        {
            InternalEnqueue(MessageDegree.None, string.Empty, string.Empty);
        }

        public string GetLogSavePath()
        {
            return LogCfg.FilePath;
        }

        public void LogDebug(string keyword, string text)
        {
            InternalEnqueue(MessageDegree.DEBUG, keyword ?? string.Empty, text);
        }

        public void LogInfo(string keyword, string text)
        {
            InternalEnqueue(MessageDegree.INFO, keyword ?? string.Empty, text);
        }

        public void LogWarn(string keyword, string text)
        {
            InternalEnqueue(MessageDegree.WARN, keyword ?? string.Empty, text);
        }

        public void LogError(string keyword, string text)
        {
            InternalEnqueue(MessageDegree.ERROR, keyword ?? string.Empty, text);
        }

        public void LogError(string keyword, string text, int errorCode = 0)
        {
            InternalEnqueue(MessageDegree.ERROR, keyword ?? string.Empty, text, errorCode);
        }

        public void LogFatal(string keyword, string text)
        {
            InternalEnqueue(MessageDegree.FATAL, keyword ?? string.Empty, text);
        }

        public void LogFatal(string keyword, string text, int errorCode = 0)
        {
            InternalEnqueue(MessageDegree.FATAL, keyword ?? string.Empty, text, errorCode);
        }

        public void LogException(string keyword, Exception ex)
        {
            InternalEnqueue(MessageDegree.FATAL, keyword ?? string.Empty, GetSaveStringFromException(string.Empty, ex));
        }

        public void LogException(string keyword, Exception ex, int errorCode = 0)
        {
            InternalEnqueue(MessageDegree.FATAL, keyword ?? string.Empty, GetSaveStringFromException(string.Empty, ex), errorCode);
        }

        public void LogException(string keyword, string text, Exception ex)
        {
            InternalEnqueue(MessageDegree.FATAL, keyword ?? string.Empty, GetSaveStringFromException(text, ex));
        }

        public void LogException(string keyword, string text, Exception ex, int errorCode = 0)
        {
            InternalEnqueue(MessageDegree.FATAL, keyword ?? string.Empty, GetSaveStringFromException(text, ex), errorCode);
        }

        public void LogNoneObjs(string keyword, List<string> objs)
        {
            InternalEnqueue(MessageDegree.None, keyword ?? string.Empty, string.Empty, 0, objs);
        }

        public void LogAnyString(string keyword, string text)
        {
            InternalEnqueue(MessageDegree.None, keyword ?? string.Empty, text);
        }
    }
}
