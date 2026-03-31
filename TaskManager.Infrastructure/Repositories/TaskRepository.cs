using System.Text.Json;
using TaskManager.Domain.Repositories;
using TaskEntity = TaskManager.Domain.Entities.Task;

namespace TaskManager.Infrastructure.Repositories;

public class TaskRepository : ITaskRepository
{
    private static readonly string folderPath = Path.Combine(AppContext.BaseDirectory, "Data");
    private static readonly string filePath = Path.Combine(folderPath, "tasks.json");

    public TaskRepository()
    {
        VerifyDb();
    }

    public void VerifyDb()
    {
        if (!Directory.Exists(folderPath))
        {
            Directory.CreateDirectory(folderPath);
        }

        if (!File.Exists(filePath))
        {
            File.WriteAllText(filePath, "[]");
        }
    }

    public void Add(TaskEntity task)
    {
        var tasks = GetAll();
        tasks.Add(task);
        SaveAll(tasks);
    }

    public List<TaskEntity> GetAll()
    {
        var json = File.ReadAllText(filePath);
        var tasks = JsonSerializer.Deserialize<List<TaskEntity>>(json);

        return tasks ?? [];
    }

    public TaskEntity? GetById(Guid id)
    {
        var tasks = GetAll();

        return tasks.FirstOrDefault(task => task.Id == id) ?? throw new Exception("Id doesn't exist");
    }

    public void Update(TaskEntity task)
    {
        var tasks = GetAll();
        var existingTask = tasks.FirstOrDefault(currentTask => currentTask.Id == task.Id);

        if (existingTask is null)
            throw new Exception("Task not found.");

        tasks.Remove(existingTask);
        tasks.Add(task);

        SaveAll(tasks);
    }

    public void DeleteById(Guid id)
    {
        var tasks = GetAll();
        var task = tasks.FirstOrDefault(currentTask => currentTask.Id == id);

        if (task is null)
            throw new Exception("Task not found.");

        tasks.Remove(task);

        SaveAll(tasks);
    }

    private static void SaveAll(List<TaskEntity> tasks)
    {
        var json = JsonSerializer.Serialize(tasks, new JsonSerializerOptions
        {
            WriteIndented = true
        });

        File.WriteAllText(filePath, json);
    }
}
