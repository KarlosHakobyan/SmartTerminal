using Microsoft.Extensions.DependencyInjection;
using SmartTerminal.Services;
using SmartTerminal.UI;

namespace SmartTerminal;

internal static class Program
{
    private static async Task Main()
    {
        Console.Title = "SMART TERMINAL";
        Console.OutputEncoding = System.Text.Encoding.UTF8;

        var services = new ServiceCollection();
        services.AddSingleton<IJsonStorageService, JsonStorageService>();
        services.AddSingleton<IUserService, UserService>();
        services.AddSingleton<ITaskService, TaskService>();
        services.AddSingleton<DashboardService>();
        services.AddSingleton<ConsoleApp>();

        using var provider = services.BuildServiceProvider();
        await provider.GetRequiredService<ConsoleApp>().RunAsync();
    }
}
