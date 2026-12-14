using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace IndustrialMonitor.Models
{
    public class DeviceData
    {
       public string DeviceId {  get; set; }=string.Empty;
       public Double Temperature { get; set; }
       public Double Pressure { get; set; }
       public DateTime Timestamp { get; set; }
    }
}
