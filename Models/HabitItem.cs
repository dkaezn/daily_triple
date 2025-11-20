using CommunityToolkit.Mvvm.ComponentModel;

namespace HabitTrackerApp.Models
{
    public partial class HabitItem : ObservableObject
    {
        [ObservableProperty]
        private string _name;
        
        [ObservableProperty]
        private string _status = "Pending";
        
        [ObservableProperty]
        private Color _statusColor = Colors.LightGray;
    }
}