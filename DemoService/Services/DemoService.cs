using DemoServiceInterface;
using Opal;
using Opal.Ioc;
using System;
using System.Collections.Generic;
using System.IO.Ports;
using System.Linq;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using System.Windows.Media.Imaging;

namespace DemoService
{
    [ServiceStander(typeof(IDemoService))]
    public class DemoService : IDemoService
    {
        [ServiceIocName]
        public string IocName { get; set; } = null!;

        [ServiceInitStatus]
        [ServiceConnectStatus]
        public bool? IsConnect { get; set; }

        public DemoService(IContainerProvider containerProvider)
        {

        }

        public Task<bool> InitAsync(params object[] parmeters)
        {
            //参数检查
            string dataA = parmeters[0].ToString() ?? throw new ArgumentNullException($"{IocName} parmeters[0] is null");
            string dataB = parmeters[1].ToString() ?? throw new ArgumentNullException($"{IocName} parmeters[0] is null");

            //如下为串口参数检查示例
            //_portName = pars[0].ToString();
            //_baudRate = int.TryParse(pars[1].ToString(), out int baudRate) ? baudRate : throw new Exception("初始化参数BaudRate检查失败");
            //_parity = (Enum.IsDefined(typeof(Parity), pars[2]) && Enum.TryParse(pars[2].ToString(), out Parity parity)) ? parity : throw new Exception("初始化参数Parity检查失败");
            //_stopBits = (Enum.IsDefined(typeof(StopBits), pars[3]) && Enum.TryParse(pars[3].ToString(), out StopBits stopBits)) ? stopBits : throw new Exception("初始化参数Parity检查失败");
            //_dataBits = int.TryParse(pars[4].ToString(), out int dataBits) ? dataBits : throw new Exception("初始化参数DataBits检查失败");
            //_station = byte.TryParse(pars[5].ToString(), out byte station) ? station : throw new Exception("初始化参数Station检查失败");

            return Task.Run(() =>
            {
                //初始化...

                Thread.Sleep(1000);
                //必须设置IsConnect的状态
                //(框架需要使用ServiceInitStatusAttribute与ServiceConnectStatusAttribute获取初始化状态及连接状态)
                IsConnect = false;

                return false;
            });
        }

        public bool Init(params object[] parmeters)
        {
            //参数检查
            string dataA = parmeters[0].ToString() ?? throw new ArgumentNullException($"{IocName} parmeters[0] is null");
            string dataB = parmeters[1].ToString() ?? throw new ArgumentNullException($"{IocName} parmeters[0] is null");

            //初始化...

            //必须设置IsConnect的状态
            //(框架需要使用ServiceInitStatusAttribute与ServiceConnectStatusAttribute获取初始化状态及连接状态)
            IsConnect = true;

            //服务中记录日志使用ServiceLogHelper
            LogServiceAgent.LogDebug(DemoServiceLogKeyword.All, "DemoService初始化成功");

            return true;
        }

        [ServiceReinitilalizeMethod]
        public bool ReInit()
        {
            //重新初始化...
            return true;
        }

        [ServiceReconnectMethod]
        public bool ReConnect()
        {
            //重新连接...
            return true;
        }

        [ServiceCloseMethod]
        public void Close()
        {
            //断开关闭连接...
        }

        [ServiceCallbackWhenFrameworkInit]
        public void TaskStart()
        {
            //此方法与特性可选,函数名称可自定义,但方法签名需要一致
            //当主框架初始化完成后由主框架调用此方法开始某些任务(如轮询线程)...
        }
    }
}
