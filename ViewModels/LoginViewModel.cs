using System.ComponentModel;
using System.Runtime.CompilerServices;
using System.Windows.Input;
using HabitTrackerApp.Services;
using Microsoft.Maui.Controls;

namespace HabitTrackerApp.ViewModels
{
    public class LoginViewModel : INotifyPropertyChanged
    {
        private readonly IAuthService _authService;
        private string _email;
        private string _password;
        private string _errorMessage;
        private bool _isBusy;

        public event EventHandler AuthenticationSuccessful;

        public LoginViewModel(IAuthService authService)
        {
            _authService = authService;
            LoginCommand = new Command(async () => await LoginAsync(), () => !IsBusy);
            CreateAccountCommand = new Command(async () => await CreateAccountAsync(), () => !IsBusy);
        }

        public string Email
        {
            get => _email;
            set
            {
                _email = value;
                OnPropertyChanged();
            }
        }

        public string Password
        {
            get => _password;
            set
            {
                _password = value;
                OnPropertyChanged();
            }
        }

        public string ErrorMessage
        {
            get => _errorMessage;
            set
            {
                _errorMessage = value;
                OnPropertyChanged();
                OnPropertyChanged(nameof(HasError));
            }
        }

        public bool HasError => !string.IsNullOrEmpty(ErrorMessage);

        public bool IsBusy
        {
            get => _isBusy;
            set
            {
                _isBusy = value;
                OnPropertyChanged();
                ((Command)LoginCommand).ChangeCanExecute();
                ((Command)CreateAccountCommand).ChangeCanExecute();
            }
        }

        public ICommand LoginCommand { get; }
        public ICommand CreateAccountCommand { get; }

        private async Task LoginAsync()
        {
            try
            {
                if (ValidateInput())
                {
                    IsBusy = true;
                    ErrorMessage = string.Empty;

                    var success = await _authService.AuthenticateAsync(Email, Password);
                    if (success)
                    {
                        await NavigateToMainPage();
                    }
                    else
                    {
                        ErrorMessage = "Invalid email or password";
                    }
                }
            }
            finally
            {
                IsBusy = false;
            }
        }

        private async Task CreateAccountAsync()
        {
            try
            {
                if (ValidateInput())
                {
                    IsBusy = true;
                    ErrorMessage = string.Empty;

                    var success = await _authService.CreateAccountAsync(Email, Password);
                    if (success)
                    {
                        await NavigateToMainPage();
                    }
                    else
                    {
                        ErrorMessage = "Account already exists or invalid credentials";
                    }
                }
            }
            finally
            {
                IsBusy = false;
            }
        }

        private async Task NavigateToMainPage()
        {
            try
            {
                // Ensure navigation happens on main thread
                if (DeviceInfo.Platform == DevicePlatform.WinUI)
                {
                    await Shell.Current.GoToAsync("//MainPage");
                }
                else
                {
                    Device.BeginInvokeOnMainThread(async () => 
                    {
                        await Shell.Current.GoToAsync("//MainPage");
                    });
                }
            }
            catch (Exception ex)
            {
                ErrorMessage = "Navigation failed. Please try again.";
                Console.WriteLine($"Navigation error: {ex.Message}");
            }
        }

        private bool ValidateInput()
        {
            if (string.IsNullOrWhiteSpace(Email))
            {
                ErrorMessage = "Please enter your email";
                return false;
            }

            if (string.IsNullOrWhiteSpace(Password))
            {
                ErrorMessage = "Please enter your password";
                return false;
            }

            return true;
        }

        public event PropertyChangedEventHandler PropertyChanged;

        protected virtual void OnPropertyChanged([CallerMemberName] string propertyName = null)
        {
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
        }
    }
}