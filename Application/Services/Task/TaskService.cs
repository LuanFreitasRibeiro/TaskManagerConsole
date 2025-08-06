using TaskManager.Application.Abstractions;
using TaskManager.Domain.Enums;
using TaskManager.Domain.Task;
using TaskManager.Infrastructure.Abstractions;

namespace TaskManager.Application.Services.Task;
public class TaskService : ITaskService
{
    private readonly ITaskManagerRepository _repository;
    private List<TaskItem> _tasks;

    public TaskService(ITaskManagerRepository repository)
    {
        _repository = repository;
        _tasks = _repository.LoadTasks();
    }

    public void AddTask(TaskItem task)
    {
        task.Id = _tasks.Any() ? _tasks.Max(product => product.Id) + 1 : 1;
        _tasks.Add(task);
        _repository.SaveTasks(_tasks);
    }

    public List<TaskItem> GetAllTasks()
    {
        return _tasks;
    }
    public void UpdateTask(TaskItem updatedTask)
    {
        var index = _tasks.FindIndex(t => t.Id == updatedTask.Id);
        if (index >= 0)
        {
            _tasks[index] = updatedTask;
            _repository.SaveTasks(_tasks);
        }
    }

    public void MarkTaskCompleted(int id)
    {
        var task = GetTaskById(id);
        if (task != null)
        {
            task.IsCompleted = true;
            _repository.SaveTasks(_tasks);
        }
    }

    public TaskItem GetTaskById(int id)
    {
        return _tasks.FirstOrDefault(task => task.Id == id);
    }

    public void RemoveTask(int id)
    {
        var task = GetTaskById(id);
        if (task != null)
        {
            _tasks.Remove(task);
            _repository.SaveTasks(_tasks);
        }
    }

    public List<TaskItem> FilterByPriority(ETaskPriority priority)
    {
        return _tasks.Where(task => task.Priority == priority).ToList();
    }
}
