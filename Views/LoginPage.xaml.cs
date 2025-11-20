using HabitTrackerApp.Services;
using HabitTrackerApp.ViewModels;

namespace HabitTrackerApp.Views
{
    public partial class LoginPage : ContentPage
    {
        public LoginPage(LoginViewModel viewModel)
        {
            InitializeComponent();
            BindingContext = viewModel;
            
            // Optional: Subscribe to authentication success event
            viewModel.AuthenticationSuccessful += OnAuthenticationSuccessful;
        }

        private async void OnAuthenticationSuccessful(object sender, EventArgs e)
        {
            // Navigate to CalendarView after successful login/signup
            await Shell.Current.GoToAsync("//CalendarView");
        }

        protected override void OnDisappearing()
        {
            base.OnDisappearing();
            
            // Clean up event subscription
            if (BindingContext is LoginViewModel viewModel)
            {
                viewModel.AuthenticationSuccessful -= OnAuthenticationSuccessful;
            }
        }
    }
}