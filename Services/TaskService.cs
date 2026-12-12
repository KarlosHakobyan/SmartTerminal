using SmartTerminal.Models;

namespace SmartTerminal.Services;

public sealed class TaskService : ITaskService
{
    private const string FileName = "tasks.json";
    private readonly IJsonStorageService _storage;
    private readonly SemaphoreSlim _gate = new(1, 1);
    private List<TaskItem> _tasks = new();
    private bool _loaded;

    public TaskService(IJsonStorageService storage) => _storage = storage;

    private async Task EnsureLoadedAsync()
    {
        if (_loaded) return;
        await _gate.WaitAsync();
        try
        {
            if (!_loaded)
            {
                _tasks = await _storage.LoadAsync<TaskItem>(FileName);
                _loaded = true;
            }
        }
        finally { _gate.Release(); }
    }

    public async Task<IReadOnlyList<TaskItem>> GetAllAsync()
    {
        await EnsureLoadedAsync();
        return _tasks.OrderBy(x => x.IsCompleted)
            .ThenBy(x => x.DueDate ?? DateTime.MaxValue).ToList();
    }

    public async Task<(bool Success, string Message)> AddAsync(string title, string description, DateTime? dueDate)
    {
        await EnsureLoadedAsync();
        if (string.IsNullOrWhiteSpace(title)) return (false, "Task title is required.");

        _tasks.Add(new TaskItem
        {
            Title = title.Trim(),
            Description = description.Trim(),
            DueDate = dueDate
        });

        await SaveAsync();
        return (true, "Task created successfully.");
    }

    public async Task<(bool Success, string Message)> ToggleAsync(Guid id)
    {
        await EnsureLoadedAsync();
        var task = _tasks.FirstOrDefault(x => x.Id == id);
        if (task is null) return (false, "Task was not found.");

        task.IsCompleted = !task.IsCompleted;
        await SaveAsync();
        return (true, task.IsCompleted ? "Task completed." : "Task reopened.");
    }

    public async Task<(bool Success, string Message)> DeleteAsync(Guid id)
    {
        await EnsureLoadedAsync();
        var task = _tasks.FirstOrDefault(x => x.Id == id);
        if (task is null) return (false, "Task was not found.");

        _tasks.Remove(task);
        await SaveAsync();
        return (true, "Task deleted successfully.");
    }

    private Task SaveAsync() => _storage.SaveAsync(FileName, _tasks);
}
