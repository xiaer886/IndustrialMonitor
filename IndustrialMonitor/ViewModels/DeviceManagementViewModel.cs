using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using IndustrialMonitor.Services;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace IndustrialMonitor.ViewModels
{
    public partial class DeviceManagementViewModel : ObservableObject
    {
        private readonly DeviceManagerService _deviceManager;
   
        public ObservableCollection<DeviceViewModel> Devices => _deviceManager.Devices;
        public DeviceManagementViewModel(DeviceManagerService deviceManager)
        {
            _deviceManager = deviceManager;
            _deviceManager.PropertyChanged += OnManagerPropertyChanged;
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
            set => _deviceManager.SelectedDevice = value;
        }

        [RelayCommand]
        private void AddDevice() => _deviceManager.AddDevice();

        [RelayCommand]
        private void RemoveDevice(DeviceViewModel? device) => _deviceManager.RemoveDevice(device);
    }
}
