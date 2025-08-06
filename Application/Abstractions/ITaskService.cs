using TaskManager.Domain.Enums;
using TaskManager.Domain.Task;

namespace TaskManager.Application.Abstractions;
public interface ITaskService
{
    void AddTask(TaskItem task);
    List<TaskItem> GetAllTasks();
    void UpdateTask(TaskItem updatedTask);
    void MarkTaskCompleted(int id);
    TaskItem GetTaskById(int id);
    void RemoveTask(int id);
    List<TaskItem> FilterByPriority(ETaskPriority priority);
}
