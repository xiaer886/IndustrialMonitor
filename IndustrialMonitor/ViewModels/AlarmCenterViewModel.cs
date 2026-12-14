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
using System.Windows;

namespace IndustrialMonitor.ViewModels
{
   public partial class AlarmCenterViewModel : ObservableObject
    {

        private readonly IAlarmLogService _alarmLogService;
        private readonly List<AlarmRecord> _allAlarms  = new();
        private  int _currentPage;
        private int PageSize = 15;

        [ObservableProperty] private string _pageInfo = string.Empty;
        [ObservableProperty] private string _filterType = "全部";
        public List<string> FilterTypes { get; } = new() { "全部", "温度", "压力", "温度+压力" };
        public AlarmCenterViewModel(IAlarmLogService alarmLogService)
        {
            _alarmLogService= alarmLogService;
            _alarmLogService.AlarmAdded+=() => _ = LoadAsync();
            _ = LoadAsync();
        }
        partial void OnFilterTypeChanged(string value)//调用在生成器[ObservableProperty]里
        {
            _currentPage = 0;
            ApplyPaging();
        }
  
        public ObservableCollection<AlarmRecord> PagedAlarms { get; } = new();
        [RelayCommand] private void FirstPage() { _currentPage = 0; ApplyPaging(); }
        [RelayCommand] private void LastPage() { _currentPage = Math.Max(0, (FilteredList.Count - 1) / PageSize); ApplyPaging(); }
        [RelayCommand] private void PrevPage() { if (_currentPage > 0) _currentPage--; ApplyPaging(); }
        [RelayCommand] private void NextPage() { if ((_currentPage + 1) * PageSize < FilteredList.Count) _currentPage++; ApplyPaging(); }

        private List<AlarmRecord> FilteredList => FilterType switch
        {
            "温度" => _allAlarms.Where(a => a.AlarmType == "温度").ToList(),
            "压力" => _allAlarms.Where(a => a.AlarmType == "压力").ToList(),
            "温度+压力" => _allAlarms.Where(a => a.AlarmType == "温度+压力").ToList(),
            _ => _allAlarms
        };
        private void ApplyPaging()
        {
            PagedAlarms.Clear();

            var filtered = FilteredList;
            foreach (var r in filtered.Skip(_currentPage * PageSize).Take(PageSize))
            {
                PagedAlarms.Add(r);
            }

            int total = Math.Max(1, (filtered.Count + PageSize - 1) / PageSize);
            PageInfo = $"第 {_currentPage + 1}/{total} 页 (共 {filtered.Count} 条)";
        }

        [RelayCommand] private async Task Refresh() => await LoadAsync();
        private async Task LoadAsync()
        {
            var records = await  _alarmLogService.GetAllAsync();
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
