using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using HabitTrackerApp.Models;
using System.Collections.ObjectModel;
using System.Windows.Input;

namespace HabitTrackerApp.ViewModels
{
    public partial class MainViewModel : ObservableObject
    {
        // Task Properties
        [ObservableProperty]
        private string _task1Name = "";
        
        [ObservableProperty]
        private string _task2Name = "";
        
        [ObservableProperty]
        private string _task3Name = "";
        
        [ObservableProperty]
        [NotifyPropertyChangedFor(nameof(TaskCompletionText))]
        [NotifyPropertyChangedFor(nameof(AllTasksCompleted))]
        private bool _isTask1Done;
        
        [ObservableProperty]
        [NotifyPropertyChangedFor(nameof(TaskCompletionText))]
        [NotifyPropertyChangedFor(nameof(AllTasksCompleted))]
        private bool _isTask2Done;
        
        [ObservableProperty]
        [NotifyPropertyChangedFor(nameof(TaskCompletionText))]
        [NotifyPropertyChangedFor(nameof(AllTasksCompleted))]
        private bool _isTask3Done;

        // Selected Date Property
        [ObservableProperty]
        private DateTime _selectedDate = DateTime.Today;

        // Task Storage
        public ObservableCollection<DailyTaskRecord> SavedTasks { get; } = new();

        // Habits
        public ObservableCollection<HabitItem> Habits { get; } = new();
        [ObservableProperty]
        private string _newHabit = string.Empty;

        // Commands
        public ICommand MarkTaskDoneCommand { get; }
        public ICommand MarkTaskUndoneCommand { get; }
        public ICommand AddHabitCommand { get; }
        public ICommand MarkHabitDoneCommand { get; }
        public ICommand MarkHabitUndoneCommand { get; }

        // Progress Tracking
        public string TaskCompletionText => 
            $"{GetCompletedTaskCount()}/3 Tasks Completed • {GetMotivationalMessage()}";
        
        public bool AllTasksCompleted => 
            IsTask1Done && IsTask2Done && IsTask3Done;

        public MainViewModel()
        {
            // Initialize commands
            MarkTaskDoneCommand = new Command<string>(MarkTaskDone);
            MarkTaskUndoneCommand = new Command<string>(MarkTaskUndone);
            AddHabitCommand = new Command(AddHabit);
            MarkHabitDoneCommand = new Command<HabitItem>(MarkHabitDone);
            MarkHabitUndoneCommand = new Command<HabitItem>(MarkHabitUndone);

            // Initialize with today's tasks
            LoadTasksForDate(DateTime.Today);
            
            // Sample habits
            Habits.Add(new HabitItem { Name = "Drink water" });
            Habits.Add(new HabitItem { Name = "Stretch" });
        }

        public void SaveCurrentTasks()
        {
            var existing = SavedTasks.FirstOrDefault(d => d.Date.Date == SelectedDate.Date);
            
            if (existing != null)
            {
                // Update existing record
                existing.Task1Name = Task1Name;
                existing.Task2Name = Task2Name;
                existing.Task3Name = Task3Name;
                existing.IsTask1Done = IsTask1Done;
                existing.IsTask2Done = IsTask2Done;
                existing.IsTask3Done = IsTask3Done;
            }
            else
            {
                // Create new record
                SavedTasks.Add(new DailyTaskRecord
                {
                    Date = SelectedDate,
                    Task1Name = Task1Name,
                    Task2Name = Task2Name,
                    Task3Name = Task3Name,
                    IsTask1Done = IsTask1Done,
                    IsTask2Done = IsTask2Done,
                    IsTask3Done = IsTask3Done
                });
            }
        }

        public void LoadTasksForDate(DateTime date)
        {
            var record = SavedTasks.FirstOrDefault(d => d.Date.Date == date.Date);
            
            if (record != null)
            {
                // Load saved tasks
                Task1Name = record.Task1Name;
                Task2Name = record.Task2Name;
                Task3Name = record.Task3Name;
                IsTask1Done = record.IsTask1Done;
                IsTask2Done = record.IsTask2Done;
                IsTask3Done = record.IsTask3Done;
            }
            else
            {
                // Default tasks for new dates
                Task1Name = "Task 1";
                Task2Name = "Task 2";
                Task3Name = "Task 3";
                IsTask1Done = false;
                IsTask2Done = false;
                IsTask3Done = false;
            }
            
            SelectedDate = date;
        }

        // Task Methods
        private void MarkTaskDone(string taskNumber)
        {
            switch(taskNumber)
            {
                case "1": IsTask1Done = true; break;
                case "2": IsTask2Done = true; break;
                case "3": IsTask3Done = true; break;
            }
        }

        private void MarkTaskUndone(string taskNumber)
        {
            switch(taskNumber)
            {
                case "1": IsTask1Done = false; break;
                case "2": IsTask2Done = false; break;
                case "3": IsTask3Done = false; break;
            }
        }

        // Habit Methods
        private void AddHabit()
        {
            if (!string.IsNullOrWhiteSpace(NewHabit))
            {
                Habits.Add(new HabitItem { 
                    Name = NewHabit,
                    Status = "Pending",
                    StatusColor = Application.Current.RequestedTheme == AppTheme.Dark ? 
                        Color.FromArgb("#2D2D2D") : 
                        Color.FromArgb("#EEEEEE")
                });
                NewHabit = string.Empty;
            }
        }

        private void MarkHabitDone(HabitItem habit)
        {
            habit.Status = "Completed!";
            habit.StatusColor = Application.Current.RequestedTheme == AppTheme.Dark ? 
                Color.FromArgb("#388E3C") : 
                Color.FromArgb("#4CAF50");
        }

        private async void MarkHabitUndone(HabitItem habit)
        {
            bool confirm = await Shell.Current.DisplayAlert(
                "Confirm",
                "Mark this habit as not completed?",
                "Yes", "No");
            
            if (confirm)
            {
                habit.Status = "Pending";
                habit.StatusColor = Application.Current.RequestedTheme == AppTheme.Dark ? 
                    Color.FromArgb("#2D2D2D") : 
                    Color.FromArgb("#EEEEEE");
            }
        }

        // Helpers
        private int GetCompletedTaskCount()
        {
            int count = 0;
            if (IsTask1Done) count++;
            if (IsTask2Done) count++;
            if (IsTask3Done) count++;
            return count;
        }

        private string GetMotivationalMessage()
        {
            int completed = GetCompletedTaskCount();
            return completed switch
            {
                0 => "Let's get started! 💪",
                1 => "Good start! Keep going!",
                2 => "Almost there! One more!",
                3 => "Perfect! You nailed it! 🎉",
                _ => "Making progress!"
            };
        }
    }
}