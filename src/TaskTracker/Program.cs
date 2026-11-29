using System.Globalization;
using TaskTracker.Models;
using TaskTracker.Modules.Reports;
using TaskTracker.Services;

const string DataFile = "data/tasks.json";

var storage = new TaskStorage(DataFile);
var tasks = storage.Load();
var taskService = new TaskService(tasks);

// Данные и отчёты лежат в одном базовом каталоге: <base>/data/tasks.json и <base>/reports/tasks.csv
var baseDirectory = Path.GetDirectoryName(Path.GetDirectoryName(Path.GetFullPath(DataFile)))!;
var reportFile = Path.Combine(baseDirectory, "reports", "tasks.csv");

while (true)
{
    ShowMainMenu();

    var choice = Console.ReadLine();

    if (choice == null || choice == "0") // конец ввода (Ctrl+Z) или «0» — сохранить и выйти
    {
        if (TrySave(storage, taskService))
        {
            break;
        }

        if (choice == null)
        {
            Environment.ExitCode = 1;
            break;
        }

        Pause();
        continue;
    }

    HandleMenuChoice(storage, taskService, reportFile, choice);
}

static void ShowTasks(List<TaskItem> tasks)
{
    Console.Clear();

    if (tasks.Count == 0)
    {
        Console.WriteLine("Задачи отсутствуют.");
        Pause();
        return;
    }

    foreach (var task in tasks)
    {
        Console.WriteLine("--------------------------------");
        Console.WriteLine($"ID: {task.Id}");
        Console.WriteLine($"Название: {task.Title}");
        Console.WriteLine($"Исполнитель: {(string.IsNullOrWhiteSpace(task.Assignee) ? "не назначен" : task.Assignee)}");
        Console.WriteLine($"Приоритет: {task.Priority}");
        Console.WriteLine($"Статус: {task.Status}");
        Console.WriteLine(
            $"Срок: {(task.DueDate.HasValue ? task.DueDate.Value.ToShortDateString() : "не указан")}");
    }

    Pause();
}

static void AddTask(TaskStorage storage, TaskService service)
{
    Console.Clear();

    Console.Write("Название: ");
    var title = Console.ReadLine();

    Console.Write("Описание: ");
    var description = Console.ReadLine();

    Console.Write("Исполнитель: ");
    var assignee = Console.ReadLine();

    var createdTask = new TaskItem
    {
        Title = title ?? string.Empty,
        Description = description ?? string.Empty,
        Assignee = assignee ?? string.Empty,
        Priority = ReadPriority(TaskPriority.Medium),
        Status = ReadStatus(TaskState.New),
        DueDate = ReadDueDate(null)
    };

    try
    {
        service.Add(createdTask);
        if (TrySave(storage, service))
        {
            Console.WriteLine($"Задача сохранена. ID: {createdTask.Id}");
        }
        else
        {
            Console.WriteLine($"Задача осталась в памяти. ID: {createdTask.Id}");
        }
    }
    catch (Exception ex)
    {
        Console.WriteLine($"Ошибка: {ex.Message}");
    }

    Pause();
}

static void EditTask(TaskService service)
{
    Console.Clear();
    Console.Write("Введите ID задачи: ");

    if (!int.TryParse(Console.ReadLine(), out var id))
    {
        Console.WriteLine("Некорректный ID.");
        Pause();
        return;
    }

    var task = service.GetById(id);

    if (task == null)
    {
        Console.WriteLine("Задача не найдена.");
        Pause();
        return;
    }

    Console.WriteLine("(Enter — оставить текущее значение)");

    Console.Write($"Название ({task.Title}): ");
    var title = Console.ReadLine();
    if (!string.IsNullOrWhiteSpace(title))
    {
        task.Title = title;
    }

    Console.Write($"Исполнитель ({task.Assignee}): ");
    var assignee = Console.ReadLine();
    if (!string.IsNullOrWhiteSpace(assignee))
    {
        task.Assignee = assignee;
    }

    task.Priority = ReadPriority(task.Priority);
    task.Status = ReadStatus(task.Status);
    task.DueDate = ReadDueDate(task.DueDate);

    Console.WriteLine("Задача изменена.");
    Pause();
}

static void DeleteTask(TaskService service)
{
    Console.Clear();
    Console.Write("Введите ID задачи: ");

    if (!int.TryParse(Console.ReadLine(), out var id))
    {
        Console.WriteLine("Некорректный ID.");
        Pause();
        return;
    }

    if (service.Delete(id))
    {
        Console.WriteLine("Задача удалена.");
    }
    else
    {
        Console.WriteLine("Задача не найдена.");
    }

    Pause();
}

static void SearchTasks(TaskService service)
{
    Console.Clear();
    Console.Write("Введите текст поиска: ");
    var query = Console.ReadLine() ?? string.Empty;
    var result = service.Search(query);
    ShowTasks(result);
}

static void FilterByStatus(TaskService service)
{
    Console.Clear();
    Console.WriteLine("1. New");
    Console.WriteLine("2. InProgress");
    Console.WriteLine("3. Completed");
    Console.Write("Выберите статус: ");

    var input = Console.ReadLine();

    var status = input switch
    {
        "1" => TaskState.New,
        "2" => TaskState.InProgress,
        "3" => TaskState.Completed,
        _ => TaskState.New
    };

    ShowTasks(service.FilterByStatus(status));
}

static void FilterByPriority(TaskService service)
{
    Console.Clear();
    Console.WriteLine("1. Low");
    Console.WriteLine("2. Medium");
    Console.WriteLine("3. High");
    Console.Write("Выберите приоритет: ");

    var input = Console.ReadLine();

    var priority = input switch
    {
        "1" => TaskPriority.Low,
        "2" => TaskPriority.Medium,
        "3" => TaskPriority.High,
        _ => TaskPriority.Medium
    };

    ShowTasks(service.FilterByPriority(priority));
}

static TaskPriority ReadPriority(TaskPriority current)
{
    Console.Write($"Приоритет 1-Low, 2-Medium, 3-High ({current}): ");

    return Console.ReadLine() switch
    {
        "1" => TaskPriority.Low,
        "2" => TaskPriority.Medium,
        "3" => TaskPriority.High,
        _ => current
    };
}

static TaskState ReadStatus(TaskState current)
{
    Console.Write($"Статус 1-New, 2-InProgress, 3-Completed ({current}): ");

    return Console.ReadLine() switch
    {
        "1" => TaskState.New,
        "2" => TaskState.InProgress,
        "3" => TaskState.Completed,
        _ => current
    };
}

static DateTime? ReadDueDate(DateTime? current)
{
    var shown = current.HasValue ? current.Value.ToString("dd.MM.yyyy") : "не указан";
    Console.Write($"Срок дд.мм.гггг, '-' — без срока ({shown}): ");

    var input = Console.ReadLine()?.Trim();

    if (string.IsNullOrEmpty(input))
    {
        return current;
    }

    if (input == "-")
    {
        return null;
    }

    if (DateTime.TryParseExact(input, "dd.MM.yyyy", CultureInfo.InvariantCulture,
            DateTimeStyles.None, out var date))
    {
        return date;
    }

    Console.WriteLine("Неверный формат даты, срок не изменён.");
    return current;
}

static void Pause()
{
    Console.WriteLine();
    Console.WriteLine("Нажмите Enter для продолжения...");
    Console.ReadLine();
}

static bool TrySave(TaskStorage storage, TaskService service)
{
    try
    {
        storage.Save(service.GetAll());
        return true;
    }
    catch (Exception ex) when (ex is IOException or UnauthorizedAccessException)
    {
        Console.WriteLine("Не удалось сохранить задачи. Проверьте доступ к файлу данных.");
        return false;
    }
}

static void ShowMainMenu()
{
    Console.Clear();
    Console.WriteLine("==============================");
    Console.WriteLine(" TASKTRACKER 2.1.1");
    Console.WriteLine("==============================");
    Console.WriteLine("1. Показать задачи");
    Console.WriteLine("2. Создать задачу");
    Console.WriteLine("3. Изменить задачу");
    Console.WriteLine("4. Удалить задачу");
    Console.WriteLine("5. Поиск");
    Console.WriteLine("6. Фильтр по статусу");
    Console.WriteLine("7. Фильтр по приоритету");
    Console.WriteLine("8. Отчёты и экспорт");
    Console.WriteLine("0. Выход");
    Console.Write("\nВыберите действие: ");
}

static void HandleMenuChoice(TaskStorage storage, TaskService taskService, string reportFile, string choice)
{
    switch (choice)
    {
        case "1":
            ShowTasks(taskService.GetAll());
            break;
        case "2":
            AddTask(storage, taskService);
            break;
        case "3":
            EditTask(taskService);
            if (!TrySave(storage, taskService))
            {
                Pause();
            }
            break;
        case "4":
            DeleteTask(taskService);
            if (!TrySave(storage, taskService))
            {
                Pause();
            }
            break;
        case "5":
            SearchTasks(taskService);
            break;
        case "6":
            FilterByStatus(taskService);
            break;
        case "7":
            FilterByPriority(taskService);
            break;
        case "8":
            new ReportMenu(taskService, reportFile).Run();
            Pause();
            break;
        default:
            Console.WriteLine("Неизвестная команда.");
            Pause();
            break;
    }
}
