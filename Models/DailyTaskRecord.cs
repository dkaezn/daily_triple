// DailyTaskRecord.cs (in Models folder)
using CommunityToolkit.Mvvm.ComponentModel;



namespace HabitTrackerApp.Models
{
    public class DailyTaskRecord
    {
        public DateTime Date { get; set; }
        public string Task1Name { get; set; } = "";
        public string Task2Name { get; set; } = "";
        public string Task3Name { get; set; } = "";
        public bool IsTask1Done { get; set; }
        public bool IsTask2Done { get; set; }
        public bool IsTask3Done { get; set; }
    }
}