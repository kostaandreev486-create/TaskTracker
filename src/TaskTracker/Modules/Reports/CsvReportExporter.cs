using System.Globalization;
using System.Text;
using TaskTracker.Models;

namespace TaskTracker.Modules.Reports;

public class CsvReportExporter
{
    private readonly string _filePath;

    // Путь передаётся из Program.cs (каталог reports рядом с data).
    // Значение по умолчанию reports/tasks.csv используется только при создании экспортёра без пути.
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
        {
            Directory.CreateDirectory(directory);
        }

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

    // Подготовка однострочного текстового поля для Excel и экранирование CSV.
    private static string Escape(string? value)
    {
        value ??= string.Empty;

        if (value.Any(char.IsControl))
        {
            // Управляющие символы не должны менять структуру строк при импорте CSV.
            value = new string(value.Select(character => char.IsControl(character) ? ' ' : character).ToArray());
        }

        var significant = value.AsSpan().TrimStart();
        if (!significant.IsEmpty && significant[0] is '=' or '+' or '-' or '@' or '＝' or '＋' or '－' or '＠')
        {
            // Табуляция внутри кавычек сохраняет формулоподобный ввод как текст в Excel.
            value = "\t" + value;
        }

        if (value.IndexOfAny([',', '"', ';', '\r', '\n', '\t']) < 0)
        {
            return value;
        }

        return "\"" + value.Replace("\"", "\"\"") + "\"";
    }
}
