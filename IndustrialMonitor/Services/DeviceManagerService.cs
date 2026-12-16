using CommunityToolkit.Mvvm.ComponentModel;
using IndustrialMonitor.Models;
using IndustrialMonitor.ViewModels;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.IO;
using System.Linq;
using System.Text;
using System.Text.Json;
using System.Threading.Tasks;

namespace IndustrialMonitor.Services
{
    public partial class DeviceManagerService: ObservableObject
    {
        private readonly Func<DeviceViewModel> _deviceFactory; //设备工厂
        private readonly string _savePath;
        private int _deviceCounter = 1;

        public ObservableCollection<DeviceViewModel> Devices { get; } = new ();

        [ObservableProperty] private DeviceViewModel? _selectedDevice;

       public int TotalCounter => Devices.Count;
        public int RunningCount=>(Devices.Count(t=>t.IsRunning));

        public event Action? DeviceListChanged;
        private class DeviceSaveData
        {
            public List<string> DiviceIds { get; set; } = new();
            public int Counter { get; set; } = 1;
        }


        public DeviceManagerService(Func<DeviceViewModel> deviceFactory)
        {
            _deviceFactory = deviceFactory;
            _savePath=Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "devices.json");
            LoadDevices();
        }
        private void LoadDevices()
        {
            if (!File.Exists(_savePath)) return;

            var josn = File.ReadAllText(_savePath);
            var data = JsonSerializer.Deserialize<DeviceSaveData>(josn);
            if (data is null) return;

            _deviceCounter = data.Counter;
            foreach (var id in data.DiviceIds)  
            {
                var device = _deviceFactory();
                device.DeviceId = id;
                Devices.Add(device);
            }
            ;

            if (Devices.Count > 0)
            {
                SelectedDevice = Devices[0];
            }

        }
        public  DeviceViewModel AddDevice()
        {
            var device = _deviceFactory();
            device.DeviceId = $"DEV-{_deviceCounter++:D3}";

            Devices.Add(device);
            SelectedDevice = device;

            SaveDevices();
            DeviceListChanged?.Invoke();
            return device;

        }

        private void SaveDevices()
        {
          var ids = Devices.Select(t => t.DeviceId).ToList();
            var josn= JsonSerializer.Serialize(new { DeviceId=ids, DeviceCount= _deviceCounter });
            File.WriteAllText(_savePath, josn);
        }
        public void RemoveDevice(DeviceViewModel device)
        {
            if(device is  null) return;
            //device.StartCommand.Execute(null);
            Devices.Remove(device);

            if (SelectedDevice == device)
            {
                SelectedDevice= Devices.FirstOrDefault();
            }

            SaveDevices();
            //DeviceListChanged?.Invoke();
            device.OnAlarmSaved = () => DeviceListChanged?.Invoke();
        }

     
      
       
    }
}
