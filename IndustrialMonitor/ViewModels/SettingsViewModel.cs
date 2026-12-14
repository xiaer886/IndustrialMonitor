using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using IndustrialMonitor.Models;
using IndustrialMonitor.Services;
using Microsoft.Extensions.Options;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Text.Json;
using System.Text.Json.Nodes;
using System.Threading.Tasks;

namespace IndustrialMonitor.ViewModels
{
  public partial  class SettingsViewModel:ObservableObject
    {

        private IOptionsMonitor<MonitorConfig> _configMonitor;
        private AuthService _authService;
        private readonly string _configPath;

        [ObservableProperty] private double _temperatureThreshold;
        [ObservableProperty] private double _pressureThreshold;
        [ObservableProperty] private int _refreshIntervalMs;
        [ObservableProperty] private int _slidingWindowSize;
        [ObservableProperty] private double _alarmDebounceSeconds;

        [ObservableProperty] private string _message = string.Empty;
        [ObservableProperty] private string _oldPassword = string.Empty;
        [ObservableProperty] private string _newPassword = string.Empty;
        [ObservableProperty] private string _confirmPassword = string.Empty;

        public SettingsViewModel(IOptionsMonitor<MonitorConfig> configMonitor, AuthService authService)
        {
            _configMonitor=configMonitor;
            _authService=authService;

            _configPath = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "..", "..", "..", "appsettings.json");
        
            var cfg = _configMonitor.CurrentValue;
            TemperatureThreshold = cfg.TemperatureThreshold;
            PressureThreshold = cfg.PressureThreshold;
            RefreshIntervalMs=cfg.RefreshIntervalMs;
            SlidingWindowSize = cfg.SlidingWindowSize;
            AlarmDebounceSeconds=cfg.AlarmDebounceSeconds;
        }
        [RelayCommand]
        private void Save()
        {
            JsonObject root;

            if( File.Exists(_configPath))
            {
                root = JsonNode.Parse(File.ReadAllText(_configPath)) as JsonObject ?? new JsonObject();
            }
            else
            {
                root = new JsonObject();
            }
            root["MonitorConfig"] = JsonSerializer.SerializeToNode(new 
            {
                TemperatureThreshold,
                PressureThreshold,
                RefreshIntervalMs,
                SlidingWindowSize,
                AlarmDebounceSeconds
            });

            File.WriteAllText(_configPath, root.ToJsonString(new JsonSerializerOptions
            {
                WriteIndented = true,//自动换行
            }));

        }

        [RelayCommand]
        private void ChangePassword()
        {
            var user = _authService.CurrentUser;
            if(user is  null) { return; }

            if (!_authService.Login(user.Username, OldPassword))
            {
                Message = "旧密码错误";
                return;
            }
            if(NewPassword!= ConfirmPassword)
            {
                Message = "两次输入的新密码不一致";
                return;
            }
            if (string.IsNullOrWhiteSpace(OldPassword) ||
            string.IsNullOrWhiteSpace(NewPassword) ||
            string.IsNullOrWhiteSpace(ConfirmPassword))
            {
                Message = "所有密码字段都不能为空";
                return;
            }
            if (NewPassword.Length < 4)
            {
                Message = "新密码至少 4 位";
                return;
            }


            _authService.ChangePassword(user.Id, NewPassword);
            Message = "密码修改成功，下次登录请用新密码";

            OldPassword = NewPassword = ConfirmPassword = string.Empty;
        }
    }
}
