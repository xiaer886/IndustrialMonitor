using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace IndustrialMonitor.Models
{
    public class AlarmRecord
    {
        public int Id { get; set; }
        public string DeviceId { get; set; } = string.Empty;
        public string AlarmType { get; set; } = string.Empty;
        public double MaxValue { get; set; }
        public double Threshold { get; set; }
        public DateTime StartTime { get; set; }
        public DateTime EndTime { get; set; }
    }
}
