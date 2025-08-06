using TaskManager.Domain.Enums;

namespace TaskManager.Domain.Task;

public class TaskItem
{
    public int Id { get; set; }
    public string Title { get; set; } = string.Empty;
    public string Description { get; set; } = string.Empty;
    public DateTime DueDate { get; set; }
    public ETaskPriority Priority { get; set; }
    public bool IsCompleted { get; set; }

}
