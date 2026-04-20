using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Text;
using System.Threading;
using System.Threading.Tasks;

namespace LogServiceInterface
{
    /// <summary>
    /// 记录消息的等级
    /// </summary>
    public enum MessageDegree
    {
        None = 1,
        FATAL = 2,
        ERROR = 3,
        WARN = 4,
        INFO = 5,
        DEBUG = 6
    }

    public class MessageItem
    {
        /// <summary>
        /// 实例化一个默认的对象
        /// </summary>
        public MessageItem()
        {
            Time = DateTime.Now;
        }

        /// <summary>
        /// 消息的等级，包括DEBUG，INFO，WARN，ERROR，FATAL，NONE共计六个等级
        /// </summary>
        public MessageDegree Degree { get; set; } = MessageDegree.DEBUG;

        /// <summary>
        /// 线程ID，发生异常时的线程号
        /// </summary>
        public int ThreadId { get; set; }

        /// <summary>
        /// 消息文本，记录日志的时候给定
        /// </summary>
        public string Text { get; set; }

        /// <summary>
        /// 记录日志的时间，而非存储日志的时间
        /// </summary>
        public DateTime Time { get; set; }

        /// <summary>
        /// 消息的关键字
        /// </summary>
        public string Keyword { get; set; }
        /// <summary>
        /// 是否丢弃这个消息记录
        /// </summary>
        public bool Ignore { get; set; }
        /// <summary>
        /// 错误代码，通常用于标识错误的类型或状态码
        /// </summary>
        public int ErrorCode { get; set; }

        public List<string> Objects { get; set; }

        public override string ToString()
        {
            string text = string.Empty;
            if (!string.IsNullOrWhiteSpace(Text))
            {
                text = Text;
                if (Objects != null && Objects.Count != 0) text += ": ";
            }

            if (Objects != null && Objects.Count != 0)
            {
                foreach (var obj in Objects)
                {
                    text += obj == null ? "Null" : obj + ",";
                }
                text = text.TrimEnd(',');
            }

            return text;
        }

        public MessageItem Clone()
        {
            return new MessageItem
            {
                Degree = this.Degree,
                ThreadId = this.ThreadId,
                Text = this.Text,
                Time = this.Time,
                Keyword = this.Keyword,
                Ignore = this.Ignore,
                ErrorCode = this.ErrorCode,
                Objects = this.Objects != null ? new List<string>(this.Objects) : null
            };
        }
    }
}
