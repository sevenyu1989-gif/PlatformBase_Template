using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DemoServiceInterface
{
    /// <summary>
    /// 标准服务接口
    /// 接口中函数被框架所管控
    /// 方法参数不能变更
    /// </summary>
    public interface IDemoService
    {
        /// <summary>
        /// 实例名称
        /// 服务必须设置此特性
        /// </summary>
        string IocName { get; set; }

        /// <summary>
        /// 连接状态/初始化状态 (可以共用)
        /// Null:未初始化完成. True/False:已初始化完成,连接状态
        /// 服务必须设置此特性
        /// </summary>
        bool? IsConnect { get; set; }

        /// <summary>
        /// 重新初始化方法(可选)
        /// </summary>
        bool ReInit();

        /// <summary>
        /// 重连方法(可选)
        /// </summary>
        bool ReConnect();

        /// <summary>
        /// 关闭方法(可选)
        /// </summary>
        void Close();

        /// <summary>
        /// 同步初始化
        /// </summary>
        /// <param name="parmeters"></param>
        /// <returns></returns>
        bool Init(params object[] parmeters);

        /// <summary>
        /// 异步初始化
        /// </summary>
        /// <param name="parmeters"></param>
        /// <returns></returns>
        Task<bool> InitAsync(params object[] parmeters);
    }
}
