using System.Globalization;
using Microsoft.Maui.Graphics;
using System.Windows.Input;

namespace HabitTrackerApp.Converters
{
    public class TaskStatusColorConverter : IValueConverter
    {
        public object Convert(object value, Type targetType, object parameter, CultureInfo culture)
        {
            if (value is bool isCompleted)
            {
                return isCompleted ? 
                    Color.FromArgb("#4CAF50") : // Green for completed
                    Application.Current?.RequestedTheme == AppTheme.Dark ? 
                        Colors.White : Colors.Black;
            }
            return Colors.Black;
        }

        public object ConvertBack(object value, Type targetType, object parameter, CultureInfo culture)
            => throw new NotImplementedException();
    }
}