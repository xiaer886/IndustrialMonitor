using IndustrialMonitor.Models;
using IndustrialMonitor.Services;
using IndustrialMonitor.Services;
using IndustrialMonitor.ViewModels;
using IndustrialMonitor.Views;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Options;
using System.Configuration;
using System.Data;
using System.IO;
using System.Windows;
using System.Windows;

namespace IndustrialMonitor
{
    /// <summary>
    /// Interaction logic for App.xaml
    /// </summary>
    public partial class App : Application
    {
        public static IServiceProvider Services { get; private set; } = null!;
        protected override void OnStartup(StartupEventArgs e)
        {
            base.OnStartup(e); //创建配置读取器，以程序运行目录为根，加载 appsettings.json，文件不可缺失，文件改动自动重载，最后生成配置实例赋值给 config。
            var config = new ConfigurationBuilder().SetBasePath(AppDomain.CurrentDomain.BaseDirectory)
                .AddJsonFile("appsettings.json",optional:false,reloadOnChange:true)
                .AddJsonFile(Path.Combine(AppDomain.CurrentDomain.BaseDirectory,"..","..","..", "appsettings.json")
                ,optional:true,reloadOnChange:true)
                .Build();
        var services=new ServiceCollection();//新建服务容器集合
            services.Configure<MonitorConfig>(config.GetSection("MonitorConfig"));
            services.AddSingleton<IAlarmLogService, AlarmLogService>(); 
            services.AddTransient<IMockDataService, MockDataService>(); //注册瞬时服务
            services.AddTransient<DeviceViewModel>();                   //注册瞬时服务
            services.AddSingleton<Func<DeviceViewModel>>(sp => () => sp.GetRequiredService<DeviceViewModel>());
            services.AddSingleton<DeviceManagerService>();
            services.AddSingleton<DeviceManagementViewModel>();
            services.AddSingleton<NavigationViewModel>();
            services.AddSingleton<MainViewModel>();
            services.AddSingleton<MonitoringViewModel>();
            services.AddSingleton<DashboardViewModel>();
            services.AddSingleton<AlarmCenterViewModel>();
            services.AddSingleton<HistoryViewModel>();
            services.AddSingleton<AuthService>();
            services.AddTransient<LoginViewModel>();
            services.AddTransient<LoginWindow>();
            services.AddSingleton<MainWindow>();
            services.AddSingleton<UserManagementViewModel>();
            services.AddSingleton<SettingsViewModel>();
            Services =services.BuildServiceProvider();

            Services.GetRequiredService<IAlarmLogService>();
            //Services.GetRequiredService<AuthService>().Login("admin", "admin123");

            ShutdownMode = ShutdownMode.OnExplicitShutdown;  //必须手动退出
            var loginWindow = Services.GetRequiredService<LoginWindow>();
            if(loginWindow.ShowDialog() == true)
            {
                ShutdownMode = ShutdownMode.OnLastWindowClose;  //恢复普通退出
                Services.GetRequiredService<MainWindow>().Show();
            }
            else
            {
                Shutdown();   //退出
            }
        }
       
    }

}
