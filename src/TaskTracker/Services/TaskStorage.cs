using System.Text.Encodings.Web;
using System.Text.Json;
using System.Text.Unicode;
using TaskTracker.Models;

namespace TaskTracker.Services;

public class TaskStorage
{
    private readonly string filePath;

    public TaskStorage(string filePath)
    {
        this.filePath = filePath;
    }

    public List<TaskItem> Load()
    {
        if (!File.Exists(filePath))
        {
            return [];
        }

        var json = File.ReadAllText(filePath);

        if (string.IsNullOrWhiteSpace(json))
        {
            return [];
        }

        return JsonSerializer.Deserialize<List<TaskItem>>(json)
            ?? [];
    }

    public void Save(List<TaskItem> tasks)
    {
        var directory = Path.GetDirectoryName(filePath);

        if (!string.IsNullOrWhiteSpace(directory))
        {
            Directory.CreateDirectory(directory);
        }

        var json = JsonSerializer.Serialize(
            tasks,
            new JsonSerializerOptions
            {
                WriteIndented = true,
                // кириллица сохраняется в файле читаемой, а не в виде \uXXXX
                Encoder = JavaScriptEncoder.Create(UnicodeRanges.All)
            });

        File.WriteAllText(filePath, json);
    }
}
