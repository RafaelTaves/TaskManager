using TaskManager.Domain.Enums;

namespace TaskManager.Communication.Responses.Tasks;

public class ResponseUpdateTaskJson
{
    public Guid Id { get; set; }
    public string Name { get; set; } = string.Empty;
    public string Description { get; set; } = string.Empty;
    public TaskPriority Priority { get; set; }
    public DateTime DueDate { get; set; }
    public Domain.Enums.TaskStatus Status { get; set; }
}
