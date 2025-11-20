using System.Collections.Generic;
using System.Threading.Tasks;

namespace HabitTrackerApp.Services
{
    public class AuthService : IAuthService
    {
        // Stores users in memory (email -> password)
        private readonly Dictionary<string, string> _users = new();
        private string _currentUserEmail;

        public bool IsAuthenticated => _currentUserEmail != null;
        public string CurrentUserEmail => _currentUserEmail;

        public Task<bool> CreateAccountAsync(string email, string password)
        {
            // Validate input
            if (string.IsNullOrWhiteSpace(email) || string.IsNullOrWhiteSpace(password))
            {
                return Task.FromResult(false);
            }

            // Check if user already exists
            if (_users.ContainsKey(email.ToLower()))
            {
                return Task.FromResult(false);
            }

            // Store user (in production, you would hash the password!)
            _users[email.ToLower()] = password;
            return Task.FromResult(true);
        }

        public Task<bool> AuthenticateAsync(string email, string password)
        {
            // Validate input
            if (string.IsNullOrWhiteSpace(email) || string.IsNullOrWhiteSpace(password))
            {
                return Task.FromResult(false);
            }

            // Check credentials
            if (_users.TryGetValue(email.ToLower(), out var storedPassword) && 
                storedPassword == password)
            {
                _currentUserEmail = email;
                return Task.FromResult(true);
            }

            return Task.FromResult(false);
        }

        public void SignOut()
        {
            _currentUserEmail = null;
        }

        // Optional: Add some test users for development
        public void AddTestUsers()
        {
            _users["test@example.com"] = "password123";
            _users["user@demo.com"] = "demo123";
        }
    }
}