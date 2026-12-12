using SmartTerminal.Models;

namespace SmartTerminal.Services;

public interface ITaskService
{
    Task<IReadOnlyList<TaskItem>> GetAllAsync();
    Task<(bool Success, string Message)> AddAsync(string title, string description, DateTime? dueDate);
    Task<(bool Success, string Message)> ToggleAsync(Guid id);
    Task<(bool Success, string Message)> DeleteAsync(Guid id);
}
