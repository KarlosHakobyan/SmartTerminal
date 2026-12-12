namespace SmartTerminal.UI;

public static class ConsoleUi
{
    public static void Header()
    {
        Console.Clear();
        WriteLine("╔══════════════════════════════════════════════════╗", ConsoleColor.DarkCyan);
        WriteLine("║              S M A R T   T E R M I N A L         ║", ConsoleColor.Cyan);
        WriteLine("║                 MANAGEMENT SYSTEM                ║", ConsoleColor.DarkCyan);
        WriteLine("╚══════════════════════════════════════════════════╝", ConsoleColor.DarkCyan);
        Console.WriteLine();
    }

    public static void WriteLine(string value, ConsoleColor color)
    {
        var previous = Console.ForegroundColor;
        Console.ForegroundColor = color;
        Console.WriteLine(value);
        Console.ForegroundColor = previous;
    }

    public static void Message(string message, bool success = true) =>
        WriteLine(success ? $"✓ {message}" : $"✗ {message}",
            success ? ConsoleColor.Green : ConsoleColor.Red);

    public static string ReadRequired(string label)
    {
        while (true)
        {
            Console.Write($"{label}: ");
            var value = Console.ReadLine()?.Trim();
            if (!string.IsNullOrWhiteSpace(value)) return value;
            Message("This field is required.", false);
        }
    }

    public static int ReadInt(string label, int min, int max)
    {
        while (true)
        {
            Console.Write($"{label}: ");
            if (int.TryParse(Console.ReadLine(), out var value) && value >= min && value <= max)
                return value;
            Message($"Enter a number between {min} and {max}.", false);
        }
    }

    public static Guid ReadGuid(string label)
    {
        while (true)
        {
            Console.Write($"{label}: ");
            if (Guid.TryParse(Console.ReadLine(), out var id)) return id;
            Message("Invalid ID format.", false);
        }
    }

    public static void Pause()
    {
        Console.WriteLine();
        WriteLine("Press any key to continue...", ConsoleColor.DarkGray);
        Console.ReadKey(true);
    }
}
