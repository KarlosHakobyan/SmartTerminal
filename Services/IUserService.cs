using SmartTerminal.Models;

namespace SmartTerminal.Services;

public interface IUserService
{
    Task<IReadOnlyList<User>> GetAllAsync();
    Task<User?> GetByIdAsync(Guid id);
    Task<(bool Success, string Message)> AddAsync(string name, string email, int age);
    Task<(bool Success, string Message)> UpdateAsync(Guid id, string name, string email, int age);
    Task<(bool Success, string Message)> DeleteAsync(Guid id);
    Task<IReadOnlyList<User>> SearchAsync(string query);
}
