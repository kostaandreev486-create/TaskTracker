using System.Text.Json;
using TaskTracker.Models;
using TaskTracker.Services;

var tasks = new List<TaskItem>();
var service = new TaskService(tasks);
try
{
    service.Add(null!);
    Console.WriteLine(JsonSerializer.Serialize(new { id = "C11", passed = false, exception = "none", count = tasks.Count }));
    return 1;
}
catch (ArgumentNullException ex)
{
    Console.WriteLine(JsonSerializer.Serialize(new { id = "C11", passed = tasks.Count == 0, exception = ex.GetType().Name, parameter = ex.ParamName, count = tasks.Count, runtime = Environment.Version.ToString() }));
    return tasks.Count == 0 ? 0 : 1;
}
