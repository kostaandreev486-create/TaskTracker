using System.Diagnostics;
using System.Globalization;
using System.Text;
using System.Text.Json;
using TaskTracker.Models;
using TaskTracker.Modules.Reports;
using TaskTracker.Services;

CultureInfo.CurrentCulture = CultureInfo.GetCultureInfo("ru-RU");
CultureInfo.CurrentUICulture = CultureInfo.GetCultureInfo("ru-RU");
var mode = args.Length > 0 ? args[0] : "unit";
var output = Path.GetFullPath(args.Length > 1 ? args[1] : "results");
Directory.CreateDirectory(output);
var jsonOptions = new JsonSerializerOptions { WriteIndented = true };

if (mode == "benchmark")
{
    const int size = 200_000;
    const int batch = 20;
    var service = new TaskReportService(new TaskService(CreateTasks(size)));
    string RunBatch()
    {
        var result = string.Empty;
        for (var i = 0; i < batch; i++)
        {
            result = service.BuildSummary();
        }
        return result;
    }

    _ = RunBatch(); // Один прогрев тем же пакетом вызовов.
    var runs = new List<object>();
    var times = new List<double>();
    var allocations = new List<long>();
    var expected = service.BuildSummary();
    for (var run = 1; run <= 5; run++)
    {
        GC.Collect();
        GC.WaitForPendingFinalizers();
        GC.Collect();
        var allocatedBefore = GC.GetAllocatedBytesForCurrentThread();
        var clock = Stopwatch.StartNew();
        var actual = RunBatch();
        clock.Stop();
        var allocated = GC.GetAllocatedBytesForCurrentThread() - allocatedBefore;
        Require(actual == expected, "Результат сводки изменился между прогонами.");
        var milliseconds = clock.Elapsed.TotalMilliseconds / batch;
        var bytes = allocated / batch;
        times.Add(milliseconds);
        allocations.Add(bytes);
        runs.Add(new { run, millisecondsPerCall = milliseconds, bytesPerCall = bytes });
    }
    times.Sort();
    allocations.Sort();
    var result = new
    {
        runtime = Environment.Version.ToString(),
        size,
        callsPerRun = batch,
        warmupRuns = 1,
        runs,
        medianMilliseconds = times[2],
        medianBytes = allocations[2],
        summary = expected
    };
    File.WriteAllText(Path.Combine(output, "benchmark.json"), JsonSerializer.Serialize(result, jsonOptions));
    Console.WriteLine(JsonSerializer.Serialize(result, jsonOptions));
    return;
}

if (mode == "unit")
{
    var passed = new List<string>();
    var golden = new Dictionary<string, string>();
    var cases = new Dictionary<string, List<TaskItem>>
    {
        ["empty"] = [],
        ["single"] = CreateTasks(1),
        ["mixed"] = CreateTasks(70),
        ["large"] = CreateTasks(15_000),
        ["ties"] =
        [
            new() { Id = 1, Title = "Один", Assignee = "  Борис ", Status = TaskState.New },
            new() { Id = 2, Title = "Два", Assignee = "Анна", Status = TaskState.Completed },
            new() { Id = 3, Title = "Три", Assignee = "борис", Status = TaskState.InProgress },
            new() { Id = 4, Title = "Четыре", Assignee = " АННА ", Status = TaskState.New }
        ],
        ["unknown-enum"] =
        [
            new() { Id = 1, Title = "Нестандартный статус", Status = (TaskState)99, Priority = (TaskPriority)99, Assignee = "" },
            new() { Id = 2, Title = "Пробелы", Status = TaskState.New, Assignee = "  ", DueDate = DateTime.Today }
        ]
    };
    foreach (var (name, tasks) in cases)
    {
        var original = JsonSerializer.Serialize(tasks);
        var summary = new TaskReportService(new TaskService(tasks)).BuildSummary();
        Require(JsonSerializer.Serialize(tasks) == original, name + ": сводка изменила задачи.");
        Require(summary == new TaskReportService(new TaskService(tasks)).BuildSummary(), name + ": нестабильная сводка.");
        golden[name] = summary;
        passed.Add("summary/" + name);
    }
    Require(golden["empty"].Contains("Задачи отсутствуют"), "Не обработан пустой список.");
    Require(golden["ties"].Contains("Анна (2)"), "Нарушен выбор исполнителя при равной нагрузке.");
    Require(golden["mixed"].Contains("Всего задач: 70"), "Неверное число задач.");
    var initial = CreateTasks(3);
    var taskService = new TaskService(initial);
    var count = initial.Count;
    try
    {
        taskService.Add(null!);
        throw new InvalidOperationException("Не отклонён null.");
    }
    catch (ArgumentNullException ex)
    {
        Require(ex.ParamName == "task" && initial.Count == count, "Изменился контракт null.");
    }
    passed.Add("service/null");
    foreach (var title in new[] { "", "   " })
    {
        try
        {
            taskService.Add(new TaskItem { Title = title });
            throw new InvalidOperationException("Принято пустое название.");
        }
        catch (ArgumentException)
        {
            Require(initial.Count == count, "Отказ изменил список.");
        }
    }
    passed.Add("service/empty-title");
    var storage = new TaskStorage(Path.Combine(output, "roundtrip", "tasks.json"));
    storage.Save(initial);
    Require(JsonSerializer.Serialize(storage.Load()) == JsonSerializer.Serialize(initial), "JSON потерял поля.");
    passed.Add("storage/roundtrip");
    File.WriteAllText(Path.Combine(output, "summaries.json"), JsonSerializer.Serialize(golden, jsonOptions));
    File.WriteAllText(Path.Combine(output, "unit.json"), JsonSerializer.Serialize(new { passed = passed.Count, cases = passed, runtime = Environment.Version.ToString() }, jsonOptions));
    Console.WriteLine("PASS " + passed.Count + " checks");
    return;
}

if (mode == "csv")
{
    var values = new[]
    {
        "Обычная задача", "=1+2", "+1+2", "-1+2", "@SUM(1;2)",
        "  =1+2", "\t=1+2", "\r=1+2", "\n=1+2",
        "Запятая, точка; кавычка\"", "Первая строка\nВторая строка", "", "  текст  "
    };
    var tasks = values.Select((value, i) => new TaskItem
    {
        Id = i + 1,
        Title = value,
        Assignee = value,
        Status = TaskState.New,
        Priority = TaskPriority.Medium
    }).ToList();
    var before = JsonSerializer.Serialize(tasks);
    var path = new CsvReportExporter(Path.Combine(output, "tasks.csv")).Export(tasks);
    Require(before == JsonSerializer.Serialize(tasks), "CSV изменил исходные задачи.");
    var bytes = File.ReadAllBytes(path);
    Require(bytes.Take(3).SequenceEqual(new byte[] { 0xEF, 0xBB, 0xBF }), "Отсутствует BOM UTF-8.");
    File.WriteAllText(Path.Combine(output, "csv-inputs.json"), JsonSerializer.Serialize(values, jsonOptions));
    Console.WriteLine("CSV " + values.Length + " cases");
    return;
}

throw new ArgumentException("Неизвестный режим проверки.");

static List<TaskItem> CreateTasks(int count)
{
    var tasks = new List<TaskItem>(count);
    for (var i = 0; i < count; i++)
    {
        tasks.Add(new TaskItem
        {
            Id = i + 1,
            Title = "Учебная задача " + i.ToString(CultureInfo.InvariantCulture),
            Description = "Данные замера",
            Assignee = i % 9 == 0 ? "  " : "Исполнитель " + (i % 97).ToString(CultureInfo.InvariantCulture),
            Status = (TaskState)(i % 3),
            Priority = (TaskPriority)(i % 3),
            DueDate = i % 4 == 0 ? null : DateTime.Today.AddDays((i % 7) - 3),
            CreatedAt = new DateTime(2026, 11, 1)
        });
    }
    return tasks;
}

static void Require(bool condition, string message)
{
    if (!condition)
    {
        throw new InvalidOperationException(message);
    }
}
