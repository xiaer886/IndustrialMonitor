//using IndustrialMonitor.Models;
//using IndustrialMonitor.Services;
//using IndustrialMonitor.ViewModels;
//using Microsoft.Extensions.DependencyInjection;
//using Microsoft.Extensions.Options;
//using System.Text;
//using System.Windows;
//using System.Windows.Controls;
//using System.Windows.Data;
//using System.Windows.Documents;
//using System.Windows.Input;
//using System.Windows.Media;
//using System.Windows.Media.Imaging;
//using System.Windows.Navigation;
//using System.Windows.Shapes;

//namespace IndustrialMonitor
//{
//    /// <summary>
//    /// Interaction logic for MainWindow.xaml
//    /// </summary>
//    public partial class MainWindow : Window
//    {
//        private readonly DeviceManagerService _manager;
//        public MainWindow()
//        {
//            //InitializeComponent();
//            //var mock=new MockDataService();
//            //var monitor = App.Services.GetRequiredService<IOptionsMonitor<MonitorConfig>>();
//            //var alarmlog=App.Services.GetRequiredService<IAlarmLogService>();
//            //DataContext =new DeviceViewModel(mock,monitor, alarmlog);

//            InitializeComponent();
//            DataContext = App.Services.GetRequiredService<MainViewModel>();

//            //_manager = App.Services.GetRequiredService<DeviceManagerService>();
//            //if (_manager.TotalCounter == 0)
//            //{
//            //    _manager.AddDevice();
//            //}
//            //DataContext = App.Services.GetRequiredService<MonitoringViewModel>();

//            //var nav = new NavigationViewModel();
//            //Title = $"菜单 {nav.MenuItems.Count} 个";
//            //MessageBox.Show($"nav.MenuItems.Count = {nav.MenuItems.Count}");
//        }


//    }
//}




using CommunityToolkit.Mvvm.Input;
using IndustrialMonitor.Services;
using IndustrialMonitor.ViewModels;
using IndustrialMonitor.Views;
using Microsoft.Extensions.DependencyInjection;
using System.Windows;

namespace IndustrialMonitor;

public partial class MainWindow : Window
{
    private readonly MainViewModel _viewModel;
    private readonly System.Windows.Forms.NotifyIcon _tray;
    private bool _reallyClosing;  //真的要关闭了吗
    public MainWindow()
    {
        InitializeComponent();
        _viewModel= App.Services.GetRequiredService<MainViewModel>();
        DataContext = _viewModel;

        _tray = new System.Windows.Forms.NotifyIcon()
        {
            Icon = new System.Drawing.Icon(@"Image\IndustrialMonitor.ico"),
            Text ="工业监控",
            Visible = true,  
        };  

        var menu = new System.Windows.Forms.ContextMenuStrip();
        menu.Items.Add("显示窗口", null, (s, e) =>
        {
            Show();
            WindowState = WindowState.Normal;
            Activate(); //激活
        });
        menu.Items.Add("退出登录", null, (s, e) =>
        {
            Show();
            _viewModel.LogoutCommand.Execute(null);

        });

        menu.Items.Add("-");

        menu.Items.Add("关闭系统", null, (s, e) =>
        {
            _reallyClosing = true;
            _tray.Visible = false;

            Application.Current.Shutdown(); //关机
        });
       
        _tray.ContextMenuStrip= menu;
        _tray.DoubleClick += (s, e) => { Show(); WindowState = WindowState.Normal; Activate(); };

        Closing += MainWindow_Closing;
    }

    private void MainWindow_Closing(object? sender, System.ComponentModel.CancelEventArgs e)
    {
        if (!_reallyClosing)
        {
            e.Cancel = true;
            Hide();  //隐藏
        }
    }
}