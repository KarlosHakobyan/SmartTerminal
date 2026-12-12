using System.Text.RegularExpressions;
using SmartTerminal.Models;

namespace SmartTerminal.Services;

public sealed class UserService : IUserService
{
    private const string FileName = "users.json";
    private readonly IJsonStorageService _storage;
    private readonly SemaphoreSlim _gate = new(1, 1);
    private List<User> _users = new();
    private bool _loaded;

    public UserService(IJsonStorageService storage) => _storage = storage;

    private async Task EnsureLoadedAsync()
    {
        if (_loaded) return;
        await _gate.WaitAsync();
        try
        {
            if (!_loaded)
            {
                _users = await _storage.LoadAsync<User>(FileName);
                _loaded = true;
            }
        }
        finally { _gate.Release(); }
    }

    public async Task<IReadOnlyList<User>> GetAllAsync()
    {
        await EnsureLoadedAsync();
        return _users.OrderBy(x => x.Name).ToList();
    }

    public async Task<User?> GetByIdAsync(Guid id)
    {
        await EnsureLoadedAsync();
        return _users.FirstOrDefault(x => x.Id == id);
    }

    public async Task<(bool Success, string Message)> AddAsync(string name, string email, int age)
    {
        await EnsureLoadedAsync();
        name = name.Trim();
        email = email.Trim();

        if (string.IsNullOrWhiteSpace(name)) return (false, "Name is required.");
        if (!IsValidEmail(email)) return (false, "Email address is invalid.");
        if (age is < 1 or > 120) return (false, "Age must be between 1 and 120.");
        if (_users.Any(x => x.Email.Equals(email, StringComparison.OrdinalIgnoreCase)))
            return (false, "This email is already registered.");

        _users.Add(new User { Name = name, Email = email, Age = age });
        await SaveAsync();
        return (true, "User created successfully.");
    }

    public async Task<(bool Success, string Message)> UpdateAsync(Guid id, string name, string email, int age)
    {
        await EnsureLoadedAsync();
        var user = _users.FirstOrDefault(x => x.Id == id);
        if (user is null) return (false, "User was not found.");

        name = name.Trim();
        email = email.Trim();

        if (string.IsNullOrWhiteSpace(name)) return (false, "Name is required.");
        if (!IsValidEmail(email)) return (false, "Email address is invalid.");
        if (age is < 1 or > 120) return (false, "Age must be between 1 and 120.");
        if (_users.Any(x => x.Id != id && x.Email.Equals(email, StringComparison.OrdinalIgnoreCase)))
            return (false, "Another user already uses this email.");

        user.Name = name;
        user.Email = email;
        user.Age = age;
        await SaveAsync();
        return (true, "User updated successfully.");
    }

    public async Task<(bool Success, string Message)> DeleteAsync(Guid id)
    {
        await EnsureLoadedAsync();
        var user = _users.FirstOrDefault(x => x.Id == id);
        if (user is null) return (false, "User was not found.");

        _users.Remove(user);
        await SaveAsync();
        return (true, "User deleted successfully.");
    }

    public async Task<IReadOnlyList<User>> SearchAsync(string query)
    {
        await EnsureLoadedAsync();
        query = query.Trim();
        return _users.Where(x =>
                x.Name.Contains(query, StringComparison.OrdinalIgnoreCase) ||
                x.Email.Contains(query, StringComparison.OrdinalIgnoreCase))
            .OrderBy(x => x.Name).ToList();
    }

    private Task SaveAsync() => _storage.SaveAsync(FileName, _users);

    private static bool IsValidEmail(string email) =>
        Regex.IsMatch(email, @"^[^\s@]+@[^\s@]+\.[^\s@]+$");
}
