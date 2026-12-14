using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using IndustrialMonitor.Models;
using IndustrialMonitor.Services;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace IndustrialMonitor.ViewModels
{
 public partial  class HistoryViewModel:ObservableObject
    {
        [ObservableProperty] private DateTime _startDate=DateTime.Today.AddDays(-7);
        [ObservableProperty] private DateTime _endDate=DateTime.Today;
        private IAlarmLogService _alarmLogService;
        public ObservableCollection<string> DeviceFilters { get; } = new() { "全部" }; //下拉框
        private readonly List<AlarmRecord> _allAlarms = new();
        [ObservableProperty] private string _selectedDeviceFilter =  "全部";
        private int PageSize = 15;
        private int _currentPage;
        [ObservableProperty] private string _pageInfo = string.Empty;
        [ObservableProperty] private string _summaryText = string.Empty; //摘要信息
        public HistoryViewModel(IAlarmLogService alarmLogService)
        {
            _alarmLogService= alarmLogService;
            _alarmLogService.AlarmAdded += () => _ = LoadAsync();
            _ = LoadAsync();
        }
        public ObservableCollection<AlarmRecord> PagedRecords { get; } = new();
        [RelayCommand] private void FirstPage() { _currentPage = 0; ApplyFilters(); }
        [RelayCommand] private void LastPage() { _currentPage = Math.Max(0, (FilteredList.Count - 1) / PageSize); ApplyFilters(); }
        [RelayCommand] private void PrevPage() { if (_currentPage > 0) _currentPage--; ApplyFilters(); }
        [RelayCommand] private void NextPage() { if ((_currentPage + 1) * PageSize < FilteredList.Count) _currentPage++; ApplyFilters(); }
        [RelayCommand]
        private void JumpPage(string? pageText)
        {
            if (int.TryParse(pageText, out int page) && page >= 1)
            {
                int totalPages = Math.Max(1, (_allAlarms.Count + PageSize - 1) / PageSize);
                _currentPage = Math.Clamp(page - 1, 0, totalPages - 1);
                ApplyFilters();
            }
        }
        private List<AlarmRecord> FilteredList => _allAlarms.Where(a=>a.StartTime>=StartDate && a.StartTime<=EndDate.Date.AddDays(1))
            .Where(a=>SelectedDeviceFilter=="全部" || a.DeviceId==SelectedDeviceFilter).ToList();
     

        [RelayCommand]
        private void Query()
        {
            _currentPage = 0;
            ApplyFilters();
        }
        [RelayCommand]
        private async Task Refresh()
        {
            SelectedDeviceFilter = "全部";
            await LoadAsync();

        }
     
        private void ApplyFilters()
        {
            var filetered = FilteredList;
            PagedRecords.Clear();
            foreach (var r in filetered.Skip(_currentPage * PageSize).Take(PageSize))
            {
                PagedRecords.Add(r);
            }
            int total = Math.Max(1, (filetered.Count + PageSize - 1) / PageSize);
            PageInfo = $"第 {_currentPage + 1}/{total} 页 (共 {filetered.Count} 条)";

            int tempOnly = filetered.Count(a => a.AlarmType == "温度");
            int pressOnly = filetered.Count(a => a.AlarmType == "压力");
            int both = filetered.Count(a => a.AlarmType == "温度+压力");
   
            SummaryText = $"共 {filetered.Count} 条：温度 {tempOnly}、压力 {pressOnly}、温度+压力 {both}";
        }

        private async Task LoadAsync()
        {
            var records = await _alarmLogService.GetAllAsync();

            App.Current.Dispatcher.Invoke(() =>
            {
                _allAlarms.Clear();
                _allAlarms.AddRange(records);
              var deviceIds = _allAlarms.Select(a=>a.DeviceId).Distinct().ToList(); ///只取ID给DeviceFilters，去重
                DeviceFilters.Clear();
                DeviceFilters.Add("全部");
                foreach(var id in deviceIds)
                {
                    DeviceFilters.Add(id);
                }
                if(!DeviceFilters.Contains(SelectedDeviceFilter??string.Empty))
                {
                    SelectedDeviceFilter = "全部";
                }
                _currentPage = 0;
                ApplyFilters();
            });
           
        }
    }
}
