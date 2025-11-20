using System.Globalization;

namespace HabitTrackerApp.Converters
{
    public class DayTextColorConverter : IValueConverter
    {
        public object Convert(object value, Type targetType, object parameter, CultureInfo culture)
        {
            if (value is int day && day == DateTime.Now.Day)
                return Colors.Black;
            return Colors.Black;
        }

        public object ConvertBack(object value, Type targetType, object parameter, CultureInfo culture)
        {
            throw new NotImplementedException();
        }
    }
}