using System;
using System.Collections.ObjectModel;
using Microsoft.Maui.Controls;
using HabitTrackerApp.Services;
using System.Threading.Tasks;
using HabitTrackerApp.Extensions;

namespace HabitTrackerApp.Views
{
    public partial class CalendarView : ContentPage
    {
        private readonly IAuthService _authService;
        public ObservableCollection<DateTime> DaysInMonth { get; set; } = new();

        public CalendarView(IAuthService authService)
        {
            _authService = authService;
            InitializeComponent();
            BindingContext = this;
            
            // Initialize toolbar/logout button
            InitializeToolbar();
        }

        protected override void OnParentSet()
        {
            base.OnParentSet();
            
            // Load calendar when view is attached to visual tree
            if (Parent != null)
            {
                CheckAuthentication();
                LoadCalendar();
            }
        }

        private void InitializeToolbar()
        {
            // Only add if we're in a navigation context
            if (this.Parent is not NavigationPage)
            {
                var logoutButton = new ToolbarItem
                {
                    Text = "Logout",
                    IconImageSource = "logout.png", // Optional icon
                    Command = new Command(async () => await LogoutAsync())
                };

                // Find the nearest parent that can have toolbar items
                var page = this.FindParentOfType<Page>();
                page?.ToolbarItems.Add(logoutButton);
            }
        }

        private async Task LogoutAsync()
        {
            _authService.SignOut();
            await Shell.Current.GoToAsync("//LoginPage");
        }

        private void CheckAuthentication()
        {
            if (!_authService.IsAuthenticated)
            {
                // If not authenticated, redirect to login
                Dispatcher.Dispatch(async () => 
                {
                    await Shell.Current.GoToAsync("//LoginPage");
                });
            }
        }

        private void LoadCalendar()
        {
            var today = DateTime.Today;
            int days = DateTime.DaysInMonth(today.Year, today.Month);

            DaysInMonth.Clear();
            for (int i = 1; i <= days; i++)
            {
                DaysInMonth.Add(new DateTime(today.Year, today.Month, i));
            }
            
            // Optional: Load user-specific habits here
            // if (_authService.IsAuthenticated)
            // {
            //     LoadUserHabits(_authService.CurrentUserEmail);
            // }
        }
    }
}