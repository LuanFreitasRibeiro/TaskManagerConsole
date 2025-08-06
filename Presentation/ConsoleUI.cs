
using TaskManager.Application.Abstractions;
using TaskManager.Domain.Enums;
using TaskManager.Domain.Task;

namespace TaskManager.Presentation
{
    public class ConsoleUI
    {
        private readonly ITaskService _service;

        public ConsoleUI(ITaskService service)
        {
            _service = service;
        }

        public void Run()
        {
            Console.WriteLine("=== Task Manager ===");
            Console.WriteLine("Type 'help' to see commands.");
            string input;
            do
            {
                Console.Write("\n> ");
                input = Console.ReadLine()?.Trim() ?? string.Empty;
                var parts = input.Split(' ', 2);
                var command = parts[0].ToLower();
                var arg = parts.Length > 1 ? parts[1] : null;
                switch (command)
                {
                    case "add": AddTask(); break;
                    case "list": ListTasks(); break;
                    case "remove": HandleById(arg, _service.RemoveTask, "removed"); break;
                    case "complete": HandleById(arg, _service.MarkTaskCompleted, "completed"); break;
                    case "update": UpdateTask(arg); break;
                    case "filter": FilterByPriority(arg); break;
                    case "help": ShowHelp(); break;
                    case "exit": Console.WriteLine("Exiting..."); break;
                    default: Console.WriteLine("Unknown command."); break;
                }
            } while (input.ToLower() != "exit");
        }

        private void FilterByPriority(string? arg)
        {
            if (!Enum.TryParse<ETaskPriority>(arg, true, out var prio))
            {
                Console.WriteLine("Invalid priority.");
                return;
            }
            var filtered = _service.FilterByPriority(prio);
            if (!filtered.Any())
            {
                Console.WriteLine("No tasks found.");
                return;
            }
            foreach (var task in filtered.OrderBy(t => t.DueDate))
                PrintTask(task);
        }

        private void UpdateTask(string? arg)
        {
            if (!int.TryParse(arg, out var id))
            {
                Console.WriteLine("Invalid ID.");
                return;
            }
            var task = _service.GetTaskById(id);
            if (task == null)
            {
                Console.WriteLine("Task not found.");
                return;
            }
            Console.Write($"New Title ({task.Title}): ");
            var title = Console.ReadLine();
            if (!string.IsNullOrWhiteSpace(title)) task.Title = title;
            Console.Write($"New Description ({task.Description}): ");
            var desc = Console.ReadLine();
            if (!string.IsNullOrWhiteSpace(desc)) task.Description = desc;
            Console.Write($"New Due Date ({task.DueDate:yyyy-MM-dd}): ");
            var dueStr = Console.ReadLine();
            if (DateTime.TryParse(dueStr, out var newDue)) task.DueDate = newDue;
            Console.Write($"New Priority ({task.Priority}): ");
            var prioStr = Console.ReadLine();
            if (Enum.TryParse<ETaskPriority>(prioStr, true, out var newPrio)) task.Priority = newPrio;
            _service.UpdateTask(task);
            Console.WriteLine("Task updated.");
        }

        private void HandleById(string? arg, Action<int> action, string actionName)
        {
            if (!int.TryParse(arg, out var id))
            {
                Console.WriteLine("Invalid or missing ID.");
                return;
            }
            action(id);
            Console.WriteLine($"Task {actionName}.");
        }

        private void ListTasks()
        {
            var tasks = _service.GetAllTasks();
            if (!tasks.Any())
            {
                Console.WriteLine("No tasks.");
                return;
            }
            foreach (var task in tasks.OrderBy(t => t.DueDate))
                PrintTask(task);
        }

        private void PrintTask(TaskItem task)
        {
            Console.WriteLine($"\nID: {task.Id}");
            Console.WriteLine($"Title: {task.Title}");
            Console.WriteLine($"Due: {task.DueDate:yyyy-MM-dd}");
            Console.WriteLine($"Priority: {task.Priority}");
            Console.WriteLine($"Completed: {(task.IsCompleted ? "Yes" : "No")}");
        }

        private void ShowHelp()
        {
            Console.WriteLine("\nCommands:");
            Console.WriteLine(" add               - Add a task");
            Console.WriteLine(" list              - List all tasks");
            Console.WriteLine(" remove <id>       - Remove task by ID");
            Console.WriteLine(" complete <id>     - Mark task completed");
            Console.WriteLine(" update <id>       - Update task fields");
            Console.WriteLine(" filter <priority> - Filter tasks (Low, Medium, High)");
            Console.WriteLine(" exit              - Exit the app");
        }

        private void AddTask()
        {
            Console.Write("Title: ");
            var title = Console.ReadLine();
            Console.Write("Description: ");
            var desc = Console.ReadLine();
            Console.Write("Due Date (yyyy-MM-dd): ");
            if (!DateTime.TryParse(Console.ReadLine(), out var due))
            {
                Console.WriteLine("Invalid date.");
                return;
            }
            Console.Write("Priority (Low, Medium, High): ");
            if (!Enum.TryParse<ETaskPriority>(Console.ReadLine(), true, out var prio))
            {
                Console.WriteLine("Invalid priority.");
                return;
            }
            _service.AddTask(new TaskItem
            {
                Title = title ?? "",
                Description = desc ?? "",
                DueDate = due,
                Priority = prio
            });
            Console.WriteLine("Task added.");
        }
    }
}