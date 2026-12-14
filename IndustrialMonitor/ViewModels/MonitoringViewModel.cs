using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using IndustrialMonitor.Models;
using IndustrialMonitor.Services;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Drawing.Printing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows;

namespace IndustrialMonitor.ViewModels
{
 public  partial  class MonitoringViewModel:ObservableObject
    {
        private readonly IAlarmLogService _alarmLogService;

        private readonly DeviceManagerService _deviceManager;

        public ObservableCollection<DeviceViewModel> Devices =>_deviceManager.Devices;
        public MonitoringViewModel(DeviceManagerService deviceManager, IAlarmLogService alarmLogService)
        {
            _deviceManager = deviceManager;
            _alarmLogService = alarmLogService;
            _deviceManager.PropertyChanged += OnManagerPropertyChanged;

            _alarmLogService.AlarmAdded+=() => _ = LoadAlarmsAsync();

            _deviceManager.DeviceListChanged+=() => _ = LoadAlarmsAsync();
            _ = LoadAlarmsAsync();
        }

      

        private void OnManagerPropertyChanged(object? sender, PropertyChangedEventArgs e)
        {
            if (e.PropertyName == nameof(DeviceManagerService.SelectedDevice))
            {
                OnPropertyChanged(nameof(SelectedDevice));
            }
        }

        public DeviceViewModel SelectedDevice
        {
            get => _deviceManager.SelectedDevice;
            set=>_deviceManager.SelectedDevice=value;
        }

        [RelayCommand]
        private void AddDevice() => _deviceManager.AddDevice();

        [RelayCommand]
        private void RemoveDevice(DeviceViewModel? device)=>_deviceManager.RemoveDevice(device);



        //历史报警表格 + 分页
        public List<AlarmRecord> _allAlarms = new();
        public ObservableCollection<AlarmRecord> PagedAlarms { get; }=new();

        private int _currentPage;
        private const int PageSize = 10;

        [ObservableProperty] private string _pageInfo = string.Empty;

        [RelayCommand] private void FirstPage() { _currentPage = 0; ApplyPaging(); }
        [RelayCommand] private void LastPage() { _currentPage = Math.Max(0, (_allAlarms.Count - 1) / PageSize); ApplyPaging(); }
        [RelayCommand] private void PrevPage() { if (_currentPage > 0) _currentPage--; ApplyPaging(); }
        [RelayCommand] private void NextPage() { if ((_currentPage + 1) * PageSize < _allAlarms.Count) _currentPage++; ApplyPaging(); }
        [RelayCommand]
        private void JumpPage(string? pageText)
        {
            if (int.TryParse(pageText, out int page) && page >= 1)
            {
                int totalPages = Math.Max(1, (_allAlarms.Count + PageSize - 1) / PageSize);
                _currentPage = Math.Clamp(page - 1, 0, totalPages - 1);
                ApplyPaging();
            }
        }
        private void ApplyPaging()
        {
            PagedAlarms.Clear();

            foreach (var r in _allAlarms.Skip(_currentPage * PageSize).Take(PageSize))
            {
                PagedAlarms.Add(r);
            }

            int total = Math.Max(1, (_allAlarms.Count + PageSize - 1) / PageSize);
            PageInfo = $"第 {_currentPage + 1}/{total} 页 (共 {_allAlarms.Count} 条)";
        }

        [RelayCommand] private async Task RefreshAlarms() => await LoadAlarmsAsync();

        private async Task LoadAlarmsAsync()
        {
            var records = await _alarmLogService.GetAllAsync();
            Application.Current?.Dispatcher.Invoke(() =>
            {
                _allAlarms.Clear();
                _allAlarms.AddRange(records);
                _currentPage = 0;
                ApplyPaging();
            });
        }
    }
}
