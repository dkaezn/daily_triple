using System.Globalization;
using System.Windows.Input;

namespace HabitTrackerApp.Converters
{
    public class TaskStatusFontConverter : IValueConverter
    {
        public object Convert(object value, Type targetType, object parameter, CultureInfo culture)
            => value is bool isCompleted && isCompleted ? 
                FontAttributes.Italic | FontAttributes.Bold : 
                FontAttributes.None;

        public object ConvertBack(object value, Type targetType, object parameter, CultureInfo culture)
            => throw new NotImplementedException();
    }
}