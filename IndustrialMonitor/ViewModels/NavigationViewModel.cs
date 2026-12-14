using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.DependencyInjection;
using IndustrialMonitor.Models;
using IndustrialMonitor.Services;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Linq;
using System.Runtime.InteropServices;
using System.Text;
using System.Threading.Tasks;

namespace IndustrialMonitor.ViewModels
{
 public partial  class NavigationViewModel : ObservableObject
    {
       
        private readonly List<NavMenuItem> _allItems = new()
        {
           new() { Icon = "📊", Title = "首页总览", Key = "Dashboard"  },
        new() { Icon = "🖥", Title = "设备管理", Key = "Devices"    },
        new() { Icon = "📈", Title = "实时监控", Key = "Monitoring" },
        new() { Icon = "⚠",  Title = "报警中心", Key = "Alarms"     },
        new() { Icon = "📜", Title = "历史记录", Key = "History"    },
        new() { Icon = "⚙",  Title = "系统设置", Key = "Settings"   },
        new() { Icon = "👥", Title = "用户管理", Key = "Users"      }, 
        };

        public ObservableCollection<NavMenuItem> MenuItems { get; } = new();

        [ObservableProperty]
        private NavMenuItem? _selectedMenuItem;
        
        //public NavigationViewModel()
        //{
        //    foreach (var item in _allItems)
        //    {
        //        MenuItems.Add(item);
        //    }
        //}
       
        public void ApplyRoleFilter(AuthService authService)
        {
            MenuItems.Clear();
            foreach (var item in _allItems)
            {
                if (authService.CanAccessPage(item.Key))
                {
                    MenuItems.Add(item);
                }

            
            }
        }
    }
}
