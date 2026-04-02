using System.Text.Json;
using TaskManager.Domain.Repositories;
using TaskManager.Infrastructure;
using TaskEntity = TaskManager.Domain.Entities.Task;

namespace TaskManager.Infrastructure.Repositories;

public class TaskRepository(JsonDatabaseSettings settings) : ITaskRepository
{
    private readonly string _filePath = settings.FilePath;

    public void Add(TaskEntity task)
    {
        var tasks = GetAll();
        tasks.Add(task);
        SaveAll(tasks);
    }

    public List<TaskEntity> GetAll()
    {
        var json = File.ReadAllText(_filePath);
        var tasks = JsonSerializer.Deserialize<List<TaskEntity>>(json);

        return tasks ?? [];
    }

    public TaskEntity? GetById(Guid id)
    {
        var tasks = GetAll();

        return tasks.FirstOrDefault(task => task.Id == id);
    }

    public void Update(TaskEntity task)
    {
        var tasks = GetAll();
        var existingTask = tasks.FirstOrDefault(currentTask => currentTask.Id == task.Id);

        if (existingTask is null)
            throw new KeyNotFoundException("Task not found.");

        tasks.Remove(existingTask);
        tasks.Add(task);

        SaveAll(tasks);
    }

    public void DeleteById(Guid id)
    {
        var tasks = GetAll();
        var task = tasks.FirstOrDefault(currentTask => currentTask.Id == id);

        if (task is null)
            throw new KeyNotFoundException("Task not found.");

        tasks.Remove(task);

        SaveAll(tasks);
    }

    private void SaveAll(List<TaskEntity> tasks)
    {
        var json = JsonSerializer.Serialize(tasks, new JsonSerializerOptions
        {
            WriteIndented = true
        });

        File.WriteAllText(_filePath, json);
    }
}
