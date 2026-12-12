using System.Text.Json;

namespace SmartTerminal.Services;

public sealed class JsonStorageService : IJsonStorageService
{
    private readonly string _dataDirectory = Path.Combine(AppContext.BaseDirectory, "Data");
    private readonly JsonSerializerOptions _options = new() { WriteIndented = true };

    public JsonStorageService() => Directory.CreateDirectory(_dataDirectory);

    public async Task<List<T>> LoadAsync<T>(string fileName)
    {
        var path = GetPath(fileName);
        if (!File.Exists(path)) return new List<T>();

        await using var stream = File.OpenRead(path);
        return await JsonSerializer.DeserializeAsync<List<T>>(stream, _options)
               ?? new List<T>();
    }

    public async Task SaveAsync<T>(string fileName, IEnumerable<T> items)
    {
        var path = GetPath(fileName);
        var tempPath = path + ".tmp";

        await using (var stream = File.Create(tempPath))
            await JsonSerializer.SerializeAsync(stream, items, _options);

        File.Move(tempPath, path, overwrite: true);
    }

    private string GetPath(string fileName)
    {
        if (Path.GetFileName(fileName) != fileName)
            throw new ArgumentException("Only file names are allowed.", nameof(fileName));

        return Path.Combine(_dataDirectory, fileName);
    }
}
