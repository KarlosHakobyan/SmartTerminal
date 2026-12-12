using SmartTerminal.Services;

namespace SmartTerminal.UI;

public sealed class ConsoleApp
{
    private readonly IUserService _users;
    private readonly ITaskService _tasks;
    private readonly DashboardService _dashboard;

    public ConsoleApp(IUserService users, ITaskService tasks, DashboardService dashboard)
    {
        _users = users;
        _tasks = tasks;
        _dashboard = dashboard;
    }

    public async Task RunAsync()
    {
        while (true)
        {
            ConsoleUi.Header();
            ConsoleUi.WriteLine("MAIN MENU", ConsoleColor.Yellow);
            Console.WriteLine("""
              1. User management
              2. Task management
              3. Search users
              4. Dashboard / statistics
              0. Exit
            """);

            Console.Write("Select an option: ");
            switch (Console.ReadLine())
            {
                case "1": await UserMenuAsync(); break;
                case "2": await TaskMenuAsync(); break;
                case "3": await SearchUsersAsync(); break;
                case "4":
                    ConsoleUi.Header();
                    await _dashboard.ShowAsync();
                    ConsoleUi.Pause();
                    break;
                case "0":
                    ConsoleUi.WriteLine("Goodbye!", ConsoleColor.Cyan);
                    return;
                default:
                    ConsoleUi.Message("Unknown option.", false);
                    await Task.Delay(700);
                    break;
            }
        }
    }

    private async Task UserMenuAsync()
    {
        while (true)
        {
            ConsoleUi.Header();
            ConsoleUi.WriteLine("USER MANAGEMENT", ConsoleColor.Yellow);
            Console.WriteLine("""
              1. Add user
              2. List users
              3. View user by ID
              4. Update user
              5. Delete user
              0. Back
            """);
            Console.Write("Select an option: ");

            switch (Console.ReadLine())
            {
                case "1": await AddUserAsync(); break;
                case "2": await ListUsersAsync(); break;
                case "3": await ViewUserAsync(); break;
                case "4": await UpdateUserAsync(); break;
                case "5": await DeleteUserAsync(); break;
                case "0": return;
                default: ConsoleUi.Message("Unknown option.", false); ConsoleUi.Pause(); break;
            }
        }
    }

    private async Task AddUserAsync()
    {
        ConsoleUi.Header();
        ConsoleUi.WriteLine("ADD USER", ConsoleColor.Yellow);
        var name = ConsoleUi.ReadRequired("Name");
        var email = ConsoleUi.ReadRequired("Email");
        var age = ConsoleUi.ReadInt("Age", 1, 120);
        var result = await _users.AddAsync(name, email, age);
        ConsoleUi.Message(result.Message, result.Success);
        ConsoleUi.Pause();
    }

    private async Task ListUsersAsync()
    {
        ConsoleUi.Header();
        var users = await _users.GetAllAsync();
        if (users.Count == 0) ConsoleUi.WriteLine("No users found.", ConsoleColor.DarkGray);

        foreach (var user in users)
            Console.WriteLine($"{user.Id} | {user.Name} | {user.Email} | Age: {user.Age}");

        ConsoleUi.Pause();
    }

    private async Task ViewUserAsync()
    {
        ConsoleUi.Header();
        var user = await _users.GetByIdAsync(ConsoleUi.ReadGuid("User ID"));
        if (user is null) ConsoleUi.Message("User not found.", false);
        else
        {
            Console.WriteLine($"ID:      {user.Id}");
            Console.WriteLine($"Name:    {user.Name}");
            Console.WriteLine($"Email:   {user.Email}");
            Console.WriteLine($"Age:     {user.Age}");
            Console.WriteLine($"Created: {user.CreatedAt.ToLocalTime():g}");
        }
        ConsoleUi.Pause();
    }

    private async Task UpdateUserAsync()
    {
        ConsoleUi.Header();
        var id = ConsoleUi.ReadGuid("User ID");
        var name = ConsoleUi.ReadRequired("New name");
        var email = ConsoleUi.ReadRequired("New email");
        var age = ConsoleUi.ReadInt("New age", 1, 120);
        var result = await _users.UpdateAsync(id, name, email, age);
        ConsoleUi.Message(result.Message, result.Success);
        ConsoleUi.Pause();
    }

    private async Task DeleteUserAsync()
    {
        ConsoleUi.Header();
        var id = ConsoleUi.ReadGuid("User ID");
        if (Confirm())
        {
            var result = await _users.DeleteAsync(id);
            ConsoleUi.Message(result.Message, result.Success);
        }
        ConsoleUi.Pause();
    }

    private async Task SearchUsersAsync()
    {
        ConsoleUi.Header();
        var query = ConsoleUi.ReadRequired("Search by name or email");
        var users = await _users.SearchAsync(query);
        ConsoleUi.WriteLine($"Found: {users.Count}", ConsoleColor.Cyan);
        foreach (var user in users)
            Console.WriteLine($"{user.Name} | {user.Email} | Age: {user.Age} | {user.Id}");
        ConsoleUi.Pause();
    }

    private async Task TaskMenuAsync()
    {
        while (true)
        {
            ConsoleUi.Header();
            ConsoleUi.WriteLine("TASK MANAGEMENT", ConsoleColor.Yellow);
            Console.WriteLine("""
              1. Add task
              2. List tasks
              3. Complete / reopen task
              4. Delete task
              0. Back
            """);
            Console.Write("Select an option: ");

            switch (Console.ReadLine())
            {
                case "1": await AddTaskAsync(); break;
                case "2": await ListTasksAsync(); break;
                case "3": await ToggleTaskAsync(); break;
                case "4": await DeleteTaskAsync(); break;
                case "0": return;
                default: ConsoleUi.Message("Unknown option.", false); ConsoleUi.Pause(); break;
            }
        }
    }

    private async Task AddTaskAsync()
    {
        ConsoleUi.Header();
        var title = ConsoleUi.ReadRequired("Title");
        Console.Write("Description (optional): ");
        var description = Console.ReadLine() ?? string.Empty;
        Console.Write("Due date (yyyy-MM-dd, optional): ");
        var dueText = Console.ReadLine();
        DateTime? dueDate = null;

        if (!string.IsNullOrWhiteSpace(dueText))
        {
            if (!DateTime.TryParseExact(dueText, "yyyy-MM-dd",
                    System.Globalization.CultureInfo.InvariantCulture,
                    System.Globalization.DateTimeStyles.None, out var parsed))
            {
                ConsoleUi.Message("Invalid date. Use yyyy-MM-dd.", false);
                ConsoleUi.Pause();
                return;
            }
            dueDate = parsed;
        }

        var result = await _tasks.AddAsync(title, description, dueDate);
        ConsoleUi.Message(result.Message, result.Success);
        ConsoleUi.Pause();
    }

    private async Task ListTasksAsync()
    {
        ConsoleUi.Header();
        var tasks = await _tasks.GetAllAsync();
        if (tasks.Count == 0) ConsoleUi.WriteLine("No tasks found.", ConsoleColor.DarkGray);

        foreach (var task in tasks)
        {
            Console.WriteLine($"{(task.IsCompleted ? "[DONE]" : "[OPEN]")} {task.Title}");
            Console.WriteLine($"  Due: {(task.DueDate?.ToString("yyyy-MM-dd") ?? "Not set")}");
            Console.WriteLine($"  {task.Description}");
            ConsoleUi.WriteLine($"  ID: {task.Id}", ConsoleColor.DarkGray);
        }
        ConsoleUi.Pause();
    }

    private async Task ToggleTaskAsync()
    {
        ConsoleUi.Header();
        var result = await _tasks.ToggleAsync(ConsoleUi.ReadGuid("Task ID"));
        ConsoleUi.Message(result.Message, result.Success);
        ConsoleUi.Pause();
    }

    private async Task DeleteTaskAsync()
    {
        ConsoleUi.Header();
        var id = ConsoleUi.ReadGuid("Task ID");
        if (Confirm())
        {
            var result = await _tasks.DeleteAsync(id);
            ConsoleUi.Message(result.Message, result.Success);
        }
        ConsoleUi.Pause();
    }

    private static bool Confirm()
    {
        Console.Write("Are you sure? (y/n): ");
        return Console.ReadLine()?.Trim().Equals("y", StringComparison.OrdinalIgnoreCase) == true;
    }
}
