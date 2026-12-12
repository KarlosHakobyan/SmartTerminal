namespace SmartTerminal.Services;

public interface IJsonStorageService
{
    Task<List<T>> LoadAsync<T>(string fileName);
    Task SaveAsync<T>(string fileName, IEnumerable<T> items);
}
