using System.Text.Json;
using BookApp.Interfaces;

namespace BookApp.Services;

public class JsonFileService<T> : IFileService<T>
{
    private readonly string filePath;

    private readonly JsonSerializerOptions options = new JsonSerializerOptions
    {
        WriteIndented = true,
        PropertyNamingPolicy = JsonNamingPolicy.CamelCase,
        PropertyNameCaseInsensitive = true
    };

    public JsonFileService(string fileName)
    {
        string folder = Path.Combine(AppContext.BaseDirectory, "Data");
        Directory.CreateDirectory(folder);
        filePath = Path.Combine(folder, fileName);
    }

    public List<T> Load()
    {
        if (!File.Exists(filePath))
        {
            return new List<T>();
        }

        string json = File.ReadAllText(filePath);

        if (string.IsNullOrWhiteSpace(json))
        {
            return new List<T>();
        }

        return JsonSerializer.Deserialize<List<T>>(json, options) ?? new List<T>();
    }

    public void Save(List<T> items)
    {
        string json = JsonSerializer.Serialize(items, options);
        File.WriteAllText(filePath, json);
    }

    public void Delete()
    {
        if (File.Exists(filePath))
        {
            File.Delete(filePath);
        }
    }
}
