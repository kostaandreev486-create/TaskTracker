using System.Text;
using TaskTracker.Models;
using TaskTracker.Services;

namespace TaskTracker.Modules.Reports;

public class TaskReportService
{
    private readonly TaskService _taskService;

    public TaskReportService(TaskService taskService)
    {
        _taskService = taskService;
    }

    // Просроченной считается только незавершённая задача, у которой указан срок и он уже прошёл
    public static bool IsOverdue(TaskItem task, DateTime today)
    {
        return task.Status != TaskState.Completed
            && task.DueDate.HasValue
            && task.DueDate.Value.Date < today;
    }

    public string BuildSummary()
    {
        var tasks = _taskService.GetAll().ToList();
        var builder = new StringBuilder();
        builder.AppendLine("=== Отчёт по задачам ===");

        // Пустой список: статистику не считаем, деления на ноль нет
        if (tasks.Count == 0)
        {
            builder.AppendLine("Задачи отсутствуют, статистика не рассчитывается.");
            return builder.ToString();
        }

        var newTasks = tasks.Count(t => t.Status == TaskState.New);
        var inProgress = tasks.Count(t => t.Status == TaskState.InProgress);
        var completed = tasks.Count(t => t.Status == TaskState.Completed);
        var completionPercent = Math.Round(completed * 100.0 / tasks.Count, 1);
        var today = DateTime.Today;
        var overdue = tasks.Count(t => IsOverdue(t, today));
        var withoutDueDate = tasks.Count(t => !t.DueDate.HasValue);
        var highPriority = tasks.Count(t => t.Priority == TaskPriority.High);
        var withoutAssignee = tasks.Count(t => string.IsNullOrWhiteSpace(t.Assignee));

        var mostLoadedAssignee = tasks
            .Where(t => !string.IsNullOrWhiteSpace(t.Assignee))
            .GroupBy(t => t.Assignee.Trim(), StringComparer.OrdinalIgnoreCase)
            .OrderByDescending(group => group.Count())
            .ThenBy(group => group.Key)
            .Select(group => $"{group.Key} ({group.Count()})")
            .FirstOrDefault() ?? "нет назначенных задач";

        builder.AppendLine("Всего задач: " + tasks.Count);
        builder.AppendLine("Новых: " + newTasks);
        builder.AppendLine("В работе: " + inProgress);
        builder.AppendLine("Выполнено: " + completed);
        builder.AppendLine($"Процент выполнения: {completionPercent:0.#}%");
        builder.AppendLine("Просрочено (незавершённые): " + overdue);
        builder.AppendLine("Без срока: " + withoutDueDate);
        builder.AppendLine("Высокий приоритет: " + highPriority);
        builder.AppendLine("Без исполнителя: " + withoutAssignee);
        builder.AppendLine("Самый загруженный исполнитель: " + mostLoadedAssignee);
        return builder.ToString();
    }

    public List<TaskItem> GetOverdueTasks()
    {
        var today = DateTime.Today;

        return _taskService.GetAll()
            .Where(t => IsOverdue(t, today))
            .OrderBy(t => t.DueDate)
            .ToList();
    }
}
