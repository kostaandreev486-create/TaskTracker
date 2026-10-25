using System.Globalization;
using System.Text;
using TaskTracker.Models;

namespace TaskTracker.Modules.Reports;

public class CsvReportExporter
{
    private readonly string _filePath;

    // По умолчанию отчёт сохраняется в каталог reports рядом с data (каталог запуска программы)
    public CsvReportExporter(string? filePath = null)
    {
        _filePath = filePath ?? Path.Combine("reports", "tasks.csv");
    }

    // Возвращает полный путь к файлу; ошибки ввода-вывода не скрываются, а передаются вызывающему коду
    public string Export(IEnumerable<TaskItem> tasks)
    {
        var fullPath = Path.GetFullPath(_filePath);
        var directory = Path.GetDirectoryName(fullPath);

        if (!string.IsNullOrEmpty(directory))
            Directory.CreateDirectory(directory);

        var lines = new List<string>
        {
            "Id,Title,Status,Priority,Assignee,DueDate"
        };

        foreach (var task in tasks)
        {
            lines.Add(string.Join(",",
                task.Id.ToString(CultureInfo.InvariantCulture),
                Escape(task.Title),
                task.Status.ToString(),
                task.Priority.ToString(),
                Escape(task.Assignee),
                task.DueDate?.ToString("yyyy-MM-dd", CultureInfo.InvariantCulture) ?? string.Empty));
        }

        // UTF-8 с BOM, чтобы кириллица корректно открывалась в Excel
        File.WriteAllLines(fullPath, lines, new UTF8Encoding(true));
        return fullPath;
    }

    // Экранирование по RFC 4180: значение с запятой, кавычкой или переводом строки берётся в кавычки
    private static string Escape(string? value)
    {
        value ??= string.Empty;

        if (value.IndexOfAny(new[] { ',', '"', ';', '\r', '\n' }) < 0)
            return value;

        return "\"" + value.Replace("\"", "\"\"") + "\"";
    }
}
