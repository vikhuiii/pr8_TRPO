using System;
using System.Collections.Generic;
using System.Globalization;
using System.Text;
using System.Windows.Data;

namespace pr8.Converters
{
    public class TimeConvert : IValueConverter
    {
        public object Convert(object value, Type targetType, object parameter, CultureInfo culture)
        {
            if (value == null) return 0.0;
            if (value is int minutes) return minutes / 60.0;
            return 0.0;
        }

        public object ConvertBack(object value, Type targetType, object parameter, CultureInfo culture)
        {
            if (value == null) return 0;
            if (double.TryParse(value.ToString(), NumberStyles.Float, culture, out double hours))
                return (int)Math.Round(hours * 60);
            return 0;
        }
    }
}
