using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using IndustrialMonitor.Services;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Threading;

namespace IndustrialMonitor.ViewModels
{
    public partial class DashboardViewModel:ObservableObject
    {
        private readonly DeviceManagerService _deviceManager;

        private readonly DispatcherTimer _timer;

        [ObservableProperty] private int _totalDevices ;
        [ObservableProperty] private int _runningCount;
        [ObservableProperty] private int _alarmCount;
        [ObservableProperty] private double _onlinePercent;
        [ObservableProperty] private double _alarmPercent;

        public DashboardViewModel(DeviceManagerService deviceManager)
        {
            _deviceManager= deviceManager;

            RefreshStats();
            _timer = new DispatcherTimer
            {
                Interval = TimeSpan.FromSeconds(2)
            };
            _timer.Tick += (s, e) => RefreshStats();
            _timer.Start();
        }

        private void RefreshStats()
        {
            TotalDevices = _deviceManager.TotalCounter;
            RunningCount = _deviceManager.RunningCount;
            AlarmCount = _deviceManager.Devices.Count(a=>a.IsAlarming);
            OnlinePercent = TotalDevices > 0 ? (double)RunningCount / TotalDevices * 100 : 0;
            AlarmPercent = TotalDevices > 0 ? (double)AlarmCount / TotalDevices * 100 : 0;
        }
    }
}
