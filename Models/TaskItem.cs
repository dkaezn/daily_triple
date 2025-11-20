using CommunityToolkit.Mvvm.ComponentModel;

namespace HabitTrackerApp.Models
{
    public partial class TaskItem : ObservableObject
    {
        [ObservableProperty]
        private string _name;

        [ObservableProperty]
        [NotifyPropertyChangedFor(nameof(StatusColor))]
        private string _status = "Pending";

        public Color StatusColor => Status == "Good job!" 
            ? Colors.LightGreen 
            : Application.Current?.RequestedTheme == AppTheme.Dark 
                ? Colors.Transparent 
                : Colors.White;
    }
}