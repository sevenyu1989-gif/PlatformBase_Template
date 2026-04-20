using System.Windows.Controls;

namespace PlatformBase.Views
{
    /// <summary>
    /// Interaction logic for LeftDrawerView
    /// </summary>
    public partial class LeftDrawerView : UserControl
    {
        public LeftDrawerView()
        {
            InitializeComponent();
        }

        private void Button_Click(object sender, System.Windows.RoutedEventArgs e)
        {
            // 调试串口按钮点击处理
            // 这里可以打开调试窗口或执行调试逻辑
            System.Diagnostics.Debug.WriteLine("调试串口按钮被点击");
        }
    }
}
