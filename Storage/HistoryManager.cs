using System.Text.Json;
using pst.Core;

namespace pst.Storage;

public class HistoryManager
{
    private readonly string _filePath;

    public HistoryManager()
    {

        var configFolder = Path.Combine(
            Environment.GetFolderPath(Environment.SpecialFolder.UserProfile),
            ".config",
            "pst"
        );

        Directory.CreateDirectory(configFolder);

        _filePath = Path.Combine(configFolder, "history.json");
    }

    public async Task SaveAsync(RequestModel request)
    {
        var history = await LoadAsync();
        history.Insert(0, request);

        if (history.Count > 50) history = history.Take(50).ToList();

        var json = JsonSerializer.Serialize(history, new JsonSerializerOptions { WriteIndented = true });
        await File.WriteAllTextAsync(_filePath, json);
    }

    public async Task<List<RequestModel>> LoadAsync()
    {
        if (!File.Exists(_filePath)) return new List<RequestModel>();

        try
        {
            var json = await File.ReadAllTextAsync(_filePath);
            return JsonSerializer.Deserialize<List<RequestModel>>(json) ?? new List<RequestModel>();
        }
        catch
        {
            return new List<RequestModel>();
        }
    }
}
