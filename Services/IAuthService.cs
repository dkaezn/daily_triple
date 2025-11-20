// Services/IAuthService.cs
public interface IAuthService
{
    Task<bool> CreateAccountAsync(string email, string password);
    Task<bool> AuthenticateAsync(string email, string password);
    bool IsAuthenticated { get; }
    string CurrentUserEmail { get; }
    void SignOut();
}

// Services/AuthService.cs (simple in-memory implementation for demo)
public class AuthService : IAuthService
{
    private readonly Dictionary<string, string> _users = new();
    private string _currentUserEmail;

    public bool IsAuthenticated => _currentUserEmail != null;
    public string CurrentUserEmail => _currentUserEmail;

    public Task<bool> CreateAccountAsync(string email, string password)
    {
        if (_users.ContainsKey(email))
            return Task.FromResult(false);

        _users[email] = password;
        return Task.FromResult(true);
    }

    public Task<bool> AuthenticateAsync(string email, string password)
    {
        if (_users.TryGetValue(email, out var storedPassword) && storedPassword == password)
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
}