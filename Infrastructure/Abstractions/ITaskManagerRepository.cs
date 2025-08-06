using TaskManager.Domain.Task;

namespace TaskManager.Infrastructure.Abstractions;

public interface ITaskManagerRepository
{
    List<TaskItem> LoadTasks();
    void SaveTasks(List<TaskItem> tasks);
}

