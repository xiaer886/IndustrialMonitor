using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Data;
using System.Windows.Media;
                                                                                                                                    
namespace IndustrialMonitor.Converters
{
    public class AlarmTypeColorConverter : IValueConverter
    {
        public object Convert(object value, Type targetType, object parameter, CultureInfo culture) //ViewModel → 界面（正向转换
        {
            var alarmType = value as string ?? string.Empty;
            return alarmType switch
            {
                "温度" => (Brush)new SolidColorBrush(Color.FromRgb(0xEF, 0x44, 0x44)),
                "压力" => (Brush)new SolidColorBrush(Color.FromRgb(0x3B, 0x82, 0xF6)),
                "温度+压力" => (Brush)new SolidColorBrush(Color.FromRgb(0x8B, 0x5C, 0xF6)),
                _ => (Brush)new SolidColorBrush(Color.FromRgb(0x64, 0x74, 0x8B))
            };
        }

        public object ConvertBack(object value, Type targetType, object parameter, CultureInfo culture)//界面 → ViewModel（反向转换
        {
            throw new NotImplementedException();
        }
    }
}
