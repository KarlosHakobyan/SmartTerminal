using SmartTerminal.UI;

namespace SmartTerminal.Services;

public sealed class DashboardService
{
    private readonly IUserService _users;
    private readonly ITaskService _tasks;

    public DashboardService(IUserService users, ITaskService tasks)
    {
        _users = users;
        _tasks = tasks;
    }

    public async Task ShowAsync()
    {
        var users = await _users.GetAllAsync();
        var tasks = await _tasks.GetAllAsync();
        var completed = tasks.Count(x => x.IsCompleted);
        var averageAge = users.Count == 0 ? 0 : users.Average(x => x.Age);

        ConsoleUi.WriteLine("DASHBOARD", ConsoleColor.Cyan);
        Console.WriteLine($"  Users:             {users.Count}");
        Console.WriteLine($"  Tasks:             {tasks.Count}");
        Console.WriteLine($"  Completed tasks:   {completed}");
        Console.WriteLine($"  Pending tasks:     {tasks.Count - completed}");
        Console.WriteLine($"  Average user age:  {averageAge:F1}");
    }
}
