using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace IndustrialMonitor.Models
{
    public class MonitorConfig
    {
        public double TemperatureThreshold { get; set; } = 85.0;
        public double PressureThreshold { get; set; } = 2.4;
        public int RefreshIntervalMs { get; set; } = 400;   //刷新间隔
        public int SlidingWindowSize { get; set; } = 50;   //滑动窗口大小
        public double AlarmDebounceSeconds { get; set; } = 3.0;  //防抖秒
    }
}
