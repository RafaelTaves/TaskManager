using System.Text.Json.Serialization;
using TaskManager.Domain.Enums;

namespace TaskManager.Domain.Entities;

public class Task
{
    public Guid Id { get; private set; }
    public string Name { get; private set; } = string.Empty;
    public string Description { get; private set; } = string.Empty;
    public TaskPriority Priority { get; private set; }
    public DateTime DueDate { get; private set; }
    public Enums.TaskStatus Status { get; private set; }

    // Construtor Criar Nova Task
    public Task(string name, string description, TaskPriority priority, DateTime dueDate, Enums.TaskStatus status)
    {
        Id = Guid.NewGuid();
        Name = SetName(name);
        Description = SetDescription(description);
        Priority = SetPriority(priority);
        DueDate = SetDueDate(dueDate, validatePastDate: true);
        Status = SetStatus(status);
    }

    // Construtor Reconstruir task salva
    [JsonConstructor]
    public Task(Guid id, string name, string description, TaskPriority priority, DateTime dueDate, Enums.TaskStatus status)
    {
        Id = id;
        Name = SetName(name);
        Description = SetDescription(description);
        Priority = SetPriority(priority);
        DueDate = SetDueDate(dueDate, validatePastDate: false);
        Status = SetStatus(status);
    }

    private static string SetName(string name)
    {
        if (string.IsNullOrWhiteSpace(name))
            throw new ArgumentException("Name is required.");

        var normalizedName = name.Trim();

        if (normalizedName.Length > 100)
            throw new ArgumentException("Name must be no more than 100 characters.");

        return normalizedName;
    }

    private static string SetDescription(string description)
    {
        if (string.IsNullOrWhiteSpace(description))
            return string.Empty;

        var normalizedDescription = description.Trim();

        if (normalizedDescription.Length > 500)
            throw new ArgumentException("Description must be no more than 500 characters.");

        return normalizedDescription;
    }

    private static TaskPriority SetPriority(TaskPriority priority)
    {
        if (!Enum.IsDefined(priority))
            throw new ArgumentException("Priority must be a valid predefined value.");

        return priority;
    }

    private static DateTime SetDueDate(DateTime dueDate, bool validatePastDate)
    {
        if (validatePastDate && dueDate.Date < DateTime.Today)
            throw new ArgumentException("Due date cannot be in the past when creating a task.");

        return dueDate;
    }

    private static Enums.TaskStatus SetStatus(Enums.TaskStatus status)
    {
        if (!Enum.IsDefined(status))
            throw new ArgumentException("Status must be a valid predefined value.");

        return status;
    }
}

