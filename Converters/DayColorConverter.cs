using System.Globalization;
using Microsoft.Maui.Graphics;

namespace HabitTrackerApp.Converters
{
    public class DayColorConverter : IValueConverter
    {
        public object Convert(object value, Type targetType, object parameter, CultureInfo culture)
            => value is int day && day == DateTime.Now.Day ? Colors.Green : Colors.Transparent;

        public object ConvertBack(object value, Type targetType, object parameter, CultureInfo culture)
            => throw new NotImplementedException();
    }
}