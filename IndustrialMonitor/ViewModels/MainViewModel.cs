using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using IndustrialMonitor.Models;
using IndustrialMonitor.Services;
using IndustrialMonitor.Views;
using Microsoft.Extensions.DependencyInjection;
using OpenTK.Input;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;

namespace IndustrialMonitor.ViewModels
{
   public partial class MainViewModel:ObservableObject
    {
        private readonly DeviceManagerService _deviceManager;
        public NavigationViewModel Navigation { get; } = new();
        public Dictionary<string, Object?> _pageCache = new();   //缓存项

        [ObservableProperty]
        private object? _currentPage;

        //加权限
        private readonly AuthService _authService;
       public string CurrentUserName=>_authService.CurrentUser?.Username??string.Empty;
        public string CurrentUserRole => _authService.CurrentUser?.Role ?? string.Empty;
        public string Breadcrumb => Navigation.SelectedMenuItem is null ? "首页" : Navigation.SelectedMenuItem.Title;
        public MainViewModel(DeviceManagerService deviceManager, AuthService authService)
        {
            _deviceManager = deviceManager;
            _authService = authService;

            if (_deviceManager.TotalCounter == 0)
            {
                _deviceManager.AddDevice();
            }

            Navigation.ApplyRoleFilter(_authService);

            Navigation.PropertyChanged += OnNavigationPropertyChanged;
            Navigation.SelectedMenuItem = Navigation.MenuItems.FirstOrDefault(m => m.Key == "Monitoring");

            ToNavigation(Navigation.SelectedMenuItem?.Key ?? "Monitoring");
        }

        private void OnNavigationPropertyChanged(object? sender, PropertyChangedEventArgs e)
        {
            if (e.PropertyName != nameof(Navigation.SelectedMenuItem)) return; //过滤无关的属性变更，减少不必要执行

                OnPropertyChanged(nameof(Breadcrumb));
                ToNavigation(Navigation.SelectedMenuItem?.Key??string.Empty); //向ToNavigation传入Key

        }

        public void ToNavigation(string Key)
        {
            if(_pageCache.TryGetValue(Key, out var page)) //有缓存用缓存的，减少卡顿
            {
                CurrentPage= page;
                return;
            }

            object? _key = Key switch
            {
                "Monitoring" => App.Services.GetRequiredService<MonitoringViewModel>(),
                "Dashboard" => App.Services.GetRequiredService<DashboardViewModel>(),
                "Alarms" => App.Services.GetRequiredService<AlarmCenterViewModel>(),
                "History" => App.Services.GetRequiredService<HistoryViewModel>(),
                "Devices" => App.Services.GetRequiredService<DeviceManagementViewModel>(),
                "Users" => App.Services.GetRequiredService<UserManagementViewModel>(),
                "Settings" => App.Services.GetRequiredService<SettingsViewModel>(),
                _ => null
            };

            _pageCache[Key] = _key;  //存入缓存
            CurrentPage = _key;

        }





        [RelayCommand]
        private void Logout()  //托盘退出登陆
        {
            _authService.Logout();
            Application.Current.ShutdownMode=ShutdownMode.OnExplicitShutdown;

            foreach(var window in Application.Current.Windows.Cast<Window>().ToArray()) 
            {
                if (window is not LoginWindow)
                {
                    window.Close();
                }
            }

         var loginWindow=App.Services.GetRequiredService<LoginWindow>();
            if (loginWindow.ShowDialog() == true)
            {
                OnPropertyChanged(nameof(CurrentUserName));
                OnPropertyChanged(nameof(CurrentUserRole));
                OnPropertyChanged(nameof(Breadcrumb));

                Navigation.ApplyRoleFilter(_authService);

                Navigation.SelectedMenuItem = Navigation.MenuItems.FirstOrDefault();

                Application.Current.ShutdownMode = ShutdownMode.OnLastWindowClose;
                App.Services.GetRequiredService<MainWindow>().Show();

            }
            else
            {
                Application.Current.Shutdown();
            }
        }
    }
}
