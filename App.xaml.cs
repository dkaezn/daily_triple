using Microsoft.Maui.Controls;
using HabitTrackerApp.Services;
using HabitTrackerApp.Views;
using System.Diagnostics;
using System.Linq.Expressions;

namespace HabitTrackerApp
{
    public partial class App : Application
    {
        private readonly IAuthService _authService;
        
        public App(IAuthService authService)
        {
            _authService = authService;
            InitializeComponent();
            
            // Initialize the main page as AppShell
            MainPage = new AppShell();
            
            // Check authentication state and navigate accordingly
            CheckAuthenticationState();
        }

        private async void CheckAuthenticationState()
        {
            try
        {
            Debug.WriteLine("Checking auth state...");
            Debug.WriteLine($"IsAuthenticated: {_authService.IsAuthenticated}");
            
            if (_authService.IsAuthenticated)
            {
                // User is already authenticated, navigate to main app
                Debug.WriteLine("Navigating to MainPage");
                await Shell.Current.GoToAsync($"//MainPage");
            }
            else
            {
                // User needs to authenticate, show login page
                Debug.WriteLine("Navigating to LoginPage");
                await Shell.Current.GoToAsync("//LoginPage");
            }
        }
        catch (Exception ex) 
        {
            Debug.WriteLine($"Navigation error: {ex.Message}");
        }
        }

        protected override void OnStart()
        {
            base.OnStart();
            
            // Optional: Handle any app start logic here
            // You could check for authentication updates here if needed
        }
    }
}