using System;
using Microsoft.Maui.Controls;
using HabitTrackerApp.ViewModels;
using System.Linq;

namespace HabitTrackerApp
{
    public partial class MainPage : ContentPage
    {
        private DateTime _currentMonth;

        public MainPage()
        {
            InitializeComponent();
            _currentMonth = DateTime.Today;
            GenerateDateButtons(_currentMonth);
            
            // Scroll to today's date after UI is rendered
            Dispatcher.Dispatch(() => ScrollToDate(DateTime.Today));
        }

        private void GenerateDateButtons(DateTime dateInMonth)
        {
            if (CalendarStrip == null) return;
            
            CalendarStrip.Children.Clear();

            int year = dateInMonth.Year;
            int month = dateInMonth.Month;
            int daysInMonth = DateTime.DaysInMonth(year, month);

            for (int day = 1; day <= daysInMonth; day++)
            {
                var date = new DateTime(year, month, day);
                var button = new Button
                {
                    Text = date.ToString("dd MMM"),
                    BackgroundColor = GetButtonBackgroundColor(date),
                    Padding = new Thickness(10),
                    CornerRadius = 20,
                    FontSize = 14,
                    TextColor = GetButtonTextColor(),
                    MinimumWidthRequest = 70,
                    HeightRequest = 50,
                    CommandParameter = date  // Store the full date for easier access
                };

                button.Clicked += (s, e) => OnDateButtonClicked(date);
                CalendarStrip.Children.Add(button);
            }

            // Update visuals for current date
            if (BindingContext is MainViewModel vm)
            {
                UpdateDateCompletionVisuals(vm.SelectedDate);
                HighlightSelectedDate(vm.SelectedDate);
            }
        }

        private void OnDateButtonClicked(DateTime date)
        {
            if (BindingContext is MainViewModel vm)
            {
                vm.SaveCurrentTasks();
                vm.LoadTasksForDate(date);
                HighlightSelectedDate(date);
                UpdateDateCompletionVisuals(date);
            }
        }

        private void HighlightSelectedDate(DateTime selectedDate)
        {
            if (CalendarStrip == null) return;
            
            foreach (var child in CalendarStrip.Children)
            {
                if (child is Button btn && btn.CommandParameter is DateTime btnDate)
                {
                    btn.BackgroundColor = btnDate.Date == selectedDate.Date ? 
                        GetSelectedButtonColor() : 
                        GetButtonBackgroundColor(btnDate);
                }
            }
        }

        private void UpdateDateCompletionVisuals(DateTime date)
        {
            if (CalendarStrip == null || BindingContext is not MainViewModel vm) return;

            foreach (var child in CalendarStrip.Children)
            {
                if (child is Button btn && btn.CommandParameter is DateTime btnDate)
                {
                    bool hasCompleted = vm.SavedTasks
                        .Where(d => d.Date.Date == btnDate.Date)
                        .Any(d => d.IsTask1Done || d.IsTask2Done || d.IsTask3Done);

                    // Keep the original date format but add checkmark if completed
                    btn.Text = hasCompleted ? 
                        $"{btnDate.ToString("dd MMM")} ✓" : 
                        btnDate.ToString("dd MMM");
                }
            }
        }

        private void ScrollToDate(DateTime date)
        {
            if (CalendarStrip == null || CalendarStrip.Children.Count == 0) return;
            
            var buttonWidth = CalendarStrip.Children[0].Width;
            var scrollPosition = (date.Day - 1) * (buttonWidth + CalendarStrip.Spacing);
            CalendarScrollView.ScrollToAsync(scrollPosition, 0, animated: true);
        }

        private Color GetButtonBackgroundColor(DateTime date)
        {
            if (date.Date == DateTime.Today.Date)
                return GetTodayButtonColor();
            
            return Application.Current.RequestedTheme == AppTheme.Dark ? 
                Color.FromArgb("#2D2D2D") : 
                Color.FromArgb("#EEEEEE");
        }

        private Color GetTodayButtonColor() => 
            Application.Current.RequestedTheme == AppTheme.Dark ? 
                Color.FromArgb("#7A5AFF") : 
                Color.FromArgb("#512BD4");

        private Color GetSelectedButtonColor() => 
            Application.Current.RequestedTheme == AppTheme.Dark ? 
                Color.FromArgb("#5A5AFF") : 
                Color.FromArgb("#3A1BC4");

        private Color GetButtonTextColor() => 
            Application.Current.RequestedTheme == AppTheme.Dark ? 
                Colors.White : 
                Colors.Black;

        protected override void OnAppearing()
        {
            base.OnAppearing();
            
            // Refresh the calendar when returning to the page
            if (BindingContext is MainViewModel vm)
            {
                GenerateDateButtons(_currentMonth);
                HighlightSelectedDate(vm.SelectedDate);
                UpdateDateCompletionVisuals(vm.SelectedDate);
            }
        }
    }
}