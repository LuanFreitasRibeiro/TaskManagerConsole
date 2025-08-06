using System.Text.Json;
using TaskManager.Domain.Task;
using TaskManager.Infrastructure.Abstractions;

namespace TaskManager.Infrastructure.Repositories;

public class TaskRepository : ITaskManagerRepository
{
    private readonly string _filePath;
    private readonly JsonSerializerOptions _jsonSerializerOptions;

    public TaskRepository(string filePath = "task.json")
    {
        _filePath = filePath;
        _jsonSerializerOptions = new JsonSerializerOptions
        {
            WriteIndented = true,
            PropertyNamingPolicy = JsonNamingPolicy.CamelCase
        };
    }

    public List<TaskItem> LoadTasks()
    {
        if (!File.Exists(_filePath))
        {
            return new List<TaskItem>();
        }

        try
        {
            var json = File.ReadAllText(_filePath);
            return JsonSerializer.Deserialize<List<TaskItem>>(json, _jsonSerializerOptions) ?? new List<TaskItem>();
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Error loading tasks: {ex.Message}");
            return new List<TaskItem>();
        }
    }

    public void SaveTasks(List<TaskItem> tasks)
    {
        try
        {
            var json = JsonSerializer.Serialize(tasks, _jsonSerializerOptions);
            File.WriteAllText(_filePath, json);
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Error saving tasks: {ex.Message}");
        }
    }
}


