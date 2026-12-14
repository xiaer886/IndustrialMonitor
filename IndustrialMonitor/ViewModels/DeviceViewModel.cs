using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using IndustrialMonitor.Models;
using IndustrialMonitor.Services;
using LiveChartsCore;
using LiveChartsCore.Defaults;
using LiveChartsCore.SkiaSharpView;
using LiveChartsCore.SkiaSharpView.Painting;
using LiveChartsCore.SkiaSharpView.Painting.Effects;
using Microsoft.Extensions.Options;
using SkiaSharp;
using System;
using System.Collections;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Linq;

using System.Text;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Threading;

namespace IndustrialMonitor.ViewModels
{
    public partial class DeviceViewModel : ObservableObject
    {
        //多设备（工厂 + JSON 持久化）
        [ObservableProperty] private string _deviceId = "DEV-001";


        private readonly IMockDataService _dataService;  //模拟服务
        private readonly DispatcherTimer _timer;

        [ObservableProperty] private string _latestTemperature = "-- °C";//最新温度
        [ObservableProperty] private string _latestPressure = "-- MPa";
        [ObservableProperty] private int _deviceCount;

        [ObservableProperty]
        [NotifyCanExecuteChangedFor(nameof(StartCommand))]
        [NotifyCanExecuteChangedFor(nameof(StopCommand))]
        private bool _isRunning;
     
        //加报警状态
        private DateTime _lastViolationTime = DateTime.MinValue;
        private DateTime _currentAlarmStartTime= DateTime.MinValue;
        private double _currentAlarmMaxTemp = 0;
        private double _currentAlarmMaxPress = 0;

        [ObservableProperty] private bool _isAlarming;
        [ObservableProperty] private string _alarmMessage = "系统运行正常";
        private readonly IAlarmLogService _alarmLogService;

        private readonly ObservableCollection<ObservablePoint> _tempPoints = new(); //温度点集合
        private readonly ObservableCollection<ObservablePoint> _pressPoints = new(); //压力点集合

        //温度
        private int _totalPointCount;   //总点数
        public ISeries[] TemperatureSeries { get; }
        public Axis[] TemperatureXAxes { get; }
        public Axis[] TemperatureYAxes { get; }
      
        //压力
        public ISeries[] PressureSeries { get; }
        public RectangularSection[] TemperatureSections {  get; }    //虚线  RectangularSection矩形截面
        public RectangularSection[] PressureSections { get; }
        public Axis[] PressureXAxes { get; }
        public Axis[] PressureYAxes { get; }


        private readonly IOptionsMonitor<MonitorConfig> _configMonitor;
        private MonitorConfig Config => _configMonitor.CurrentValue;

        public DeviceViewModel(IMockDataService dataService, IOptionsMonitor<MonitorConfig> configMonitor,IAlarmLogService alarmLogService)
        {
            _dataService = dataService;
            _configMonitor = configMonitor;
            _alarmLogService = alarmLogService;
            _timer = new DispatcherTimer { Interval =TimeSpan.FromMilliseconds(Config.RefreshIntervalMs) };
            _timer.Tick += OnTimerTick;

            TemperatureSeries = new ISeries[]
            {
                new LineSeries<ObservablePoint>
                {
                  Values=_tempPoints,
                 Name = "实时温度",
                 Stroke=new SolidColorPaint(SKColors.Red,2),
                 GeometrySize=0,
                 Fill=new SolidColorPaint(SKColors.Red.WithAlpha(20))}
                };
            var xAxes = new Axis[] { new() { ShowSeparatorLines = false } };
            TemperatureYAxes = new Axis[] { new() { Name = "°C", MinLimit = 50, MaxLimit=100 } };
            _configMonitor.OnChange(OnConfigChanged);

            PressureSeries = new ISeries[]
            {
                new LineSeries<ObservablePoint>
                {
                    Values=_pressPoints,
                      Name = "实时压力",
                      Stroke=new SolidColorPaint(SKColors.Blue,2), //// 线条：蓝色实线，线宽2
                      GeometrySize=0, //圆点大小
                      Fill=new SolidColorPaint(SKColors.Black.WithAlpha(20)), //透明度20
                }
            };
            PressureXAxes = xAxes;       //xAxes 做成变量、两张图共用，横坐标才会严格对齐。
            PressureYAxes = new Axis[] { new() { Name = "MPa", MinLimit = 1.5, MaxLimit = 3 } };


            //两条阈值虚线
            TemperatureSections = new RectangularSection[]
            {
                new()
                {
                      Yi = Config.TemperatureThreshold,     //起点与终点高度重合为一条线
                      Yj = Config.TemperatureThreshold,
                      Stroke = new SolidColorPaint(SKColors.Red, 2)
                      {
                          PathEffect=new DashEffect(new float[] {5,5 })
                      }
                }
            };

            PressureSections = new RectangularSection[]
            {
                new()
                {
                      Yi = Config.PressureThreshold,
                      Yj = Config.PressureThreshold,
                      Stroke = new SolidColorPaint(SKColors.DarkOrange, 2)
                      {
                          PathEffect=new DashEffect(new float[] {5,5 })
                      }
                }
            };


        }

        private void OnConfigChanged(MonitorConfig newConfig)
        {
            Application.Current?.Dispatcher.Invoke(() =>
            {
                _timer.Interval=TimeSpan.FromMilliseconds(Config.RefreshIntervalMs);
                TemperatureSections[0].Yi=newConfig.TemperatureThreshold;
                TemperatureSections[0].Yj=newConfig.TemperatureThreshold;

                PressureSections[0].Yi = newConfig.PressureThreshold;
                PressureSections[0].Yj = newConfig.PressureThreshold;

                TemperatureYAxes[0].MaxLimit=Math.Max(100,newConfig.TemperatureThreshold+10);
                PressureYAxes[0].MaxLimit = Math.Max(3.0, newConfig.PressureThreshold + 0.6);
            });
        }

        [RelayCommand(CanExecute =nameof(CanStart))]
        private void Start()
        {
         
            IsRunning = true;
            _dataService.Start();
            _timer.Start();
        }
        private bool CanStart()=>!IsRunning;

        [RelayCommand(CanExecute =nameof(CanStop))]
        private void Stop()
        {
            IsRunning = false;
            _dataService.Stop();
            _timer.Stop();
        }
        private bool CanStop()=>IsRunning;


        private async void OnTimerTick(object? sender, EventArgs e)
        {
            int count = 0;
            double maxTemp = 0;
            double maxPress = 0;
            while (_dataService.DataQueue.TryDequeue(out var data)&&count<100)
            {
                count++;
                LatestTemperature = data.Temperature.ToString("F2") + "°C";
                LatestPressure = data.Pressure.ToString("F3") + " MPa";

                _tempPoints.Add(new ObservablePoint(_totalPointCount, data.Temperature));
                _pressPoints.Add(new ObservablePoint(_totalPointCount, data.Pressure));
                
                if (data.Temperature>maxTemp)maxTemp=data.Temperature;
                if (data.Pressure > maxPress) maxPress = data.Pressure;
            }
            _totalPointCount++;

            if (count > 0)
            {
                DeviceCount += count;
            }
            while (_tempPoints.Count > Config.SlidingWindowSize)
            {
                _tempPoints.RemoveAt(0);
                _pressPoints.RemoveAt(0);
            }

            // ───────── 报警状态机 ─────────
            var cfg = Config;
            bool tempError =maxTemp>cfg.TemperatureThreshold;
            bool pressError = maxPress > cfg.PressureThreshold;

            if(tempError || pressError)
            {
                _lastViolationTime = DateTime.Now;
                if (!IsAlarming)
                {
                    _currentAlarmStartTime = DateTime.Now;
                    _currentAlarmMaxTemp = 0;
                    _currentAlarmMaxPress = 0;
                    IsAlarming = true;
                }
                if (maxTemp > _currentAlarmMaxTemp) _currentAlarmMaxTemp = maxTemp;
                if (maxPress > _currentAlarmMaxPress) _currentAlarmMaxPress = maxPress;

                var errors=new List<string>();
                if (tempError)
                {
                    errors.Add($"温度超标{maxTemp:F1}°C > {cfg.TemperatureThreshold}°C");
                    
                }
                if (pressError)
                {
                    errors.Add($"压力超标{maxPress:F3}MPa > {cfg.PressureThreshold}MPa");
                }
                AlarmMessage = "⚠️ 警报: " + string.Join("|", errors);

            }else if (IsAlarming) //已经在报警中  ，，但是没超标了就↓
            {          //秒↓
                double seconds=(DateTime.Now-_lastViolationTime).TotalSeconds;

                if (seconds >= cfg.AlarmDebounceSeconds)
                {
                    IsAlarming = false;
                    AlarmMessage = "系统运行正常";
                     await SaveCurrentAlarmLogAsync(); //报警解除时写入一条记录
                }
                else
                {
                    AlarmMessage= $"⚠️ 警报待解除，观察中... (剩余 {cfg.AlarmDebounceSeconds - seconds:F1} 秒)";
                }
            }
        }
        public Action? OnAlarmSaved { get; set; }
        private async Task SaveCurrentAlarmLogAsync()
        {
            if(_currentAlarmStartTime== DateTime.MinValue)  return;

            string alarmType;
            double maxValue;
            double threshold;

            bool tempViolated=_currentAlarmMaxTemp>Config.TemperatureThreshold;
            bool pressViolated = _currentAlarmMaxPress > Config.PressureThreshold;
            if (tempViolated && pressViolated)
            {
                alarmType = "温度+压力";
                maxValue = _currentAlarmMaxTemp;
                threshold = Config.TemperatureThreshold;
            }
            else if (tempViolated)
            {   
                alarmType = "温度";
                maxValue = _currentAlarmMaxTemp;
                threshold = Config.TemperatureThreshold;
            }
            else
            {
                alarmType = "压力";
                maxValue = _currentAlarmMaxPress;
                threshold = Config.PressureThreshold;
            }
            await _alarmLogService.InsertAsync(new AlarmRecord
            {
                DeviceId = DeviceId,
                AlarmType = alarmType,
                MaxValue = maxValue,
                Threshold = threshold,
                StartTime = _currentAlarmStartTime,
                EndTime = DateTime.Now
            });

            OnAlarmSaved?.Invoke();
        }

      
      
    }
}
