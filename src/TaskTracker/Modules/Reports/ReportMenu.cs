using TaskTracker.Services;

namespace TaskTracker.Modules.Reports;

public class ReportMenu
{
    private readonly TaskReportService _reportService;
    private readonly CsvReportExporter _exporter;
    private readonly TaskService _taskService;

    // csvFilePath передаётся из Program.cs, чтобы отчёт сохранялся рядом с каталогом data
    public ReportMenu(TaskService taskService, string? csvFilePath = null)
    {
        _taskService = taskService;
        _reportService = new TaskReportService(taskService);
        _exporter = new CsvReportExporter(csvFilePath);
    }

    public void Run()
    {
        Console.Clear();
        Console.WriteLine("=== Отчёты ===");
        Console.WriteLine("1. Сводка");
        Console.WriteLine("2. Просроченные задачи");
        Console.WriteLine("3. Экспорт CSV");
        Console.Write("Выберите действие: ");

        var command = Console.ReadLine();
        Console.WriteLine();

        switch (command)
        {
            case "1":
                Console.WriteLine(_reportService.BuildSummary());
                break;
            case "2":
                ShowOverdueTasks();
                break;
            case "3":
                ExportCsv();
                break;
            default:
                Console.WriteLine("Неизвестная команда.");
                break;
        }
    }

    private void ShowOverdueTasks()
    {
        var tasks = _reportService.GetOverdueTasks();

        Console.WriteLine("=== Просроченные задачи ===");

        if (tasks.Count == 0)
        {
            Console.WriteLine("Просроченных задач нет.");
            return;
        }

        foreach (var task in tasks)
        {
            Console.WriteLine($"{task.Id}. {task.Title} | срок: {task.DueDate:dd.MM.yyyy} | статус: {task.Status}");
        }
    }

    private void ExportCsv()
    {
        try
        {
            var path = _exporter.Export(_taskService.GetAll());
            Console.WriteLine("Отчёт сохранён: " + path);
        }
        catch (Exception ex) when (ex is IOException or UnauthorizedAccessException)
        {
            Console.WriteLine("Ошибка экспорта CSV: " + ex.Message);
        }
    }
}
