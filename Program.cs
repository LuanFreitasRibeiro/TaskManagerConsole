using Microsoft.Extensions.DependencyInjection;
using TaskManager.Application.Abstractions;
using TaskManager.Application.Services.Task;
using TaskManager.Infrastructure.Abstractions;
using TaskManager.Infrastructure.Repositories;
using TaskManager.Presentation;

class Program
{
    static void Main()
    {
        var services = new ServiceCollection();
        services.AddSingleton<ITaskManagerRepository, TaskRepository>();
        services.AddSingleton<ITaskService, TaskService>();
        services.AddSingleton<ConsoleUI>();
        var serviceProvider = services.BuildServiceProvider();

        var ui = serviceProvider.GetRequiredService<ConsoleUI>();
        ui.Run();
    }
}
