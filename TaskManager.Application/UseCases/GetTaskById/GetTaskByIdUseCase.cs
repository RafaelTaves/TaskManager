using TaskManager.Communication.Responses.Tasks;
using TaskManager.Domain.Repositories;

namespace TaskManager.Application.UseCases.GetTaskById;

public class GetTaskByIdUseCase(ITaskRepository taskRepository)
{
    private readonly ITaskRepository _taskRepository = taskRepository;

    public ResponseTaskJson Execute(Guid id)
    {
        var task = _taskRepository.GetById(id)
            ?? throw new KeyNotFoundException("Task not found.");

        return new ResponseTaskJson
        {
            Id = task.Id,
            Name = task.Name,
            Description = task.Description,
            Priority = task.Priority,
            DueDate = task.DueDate,
            Status = task.Status
        };
    }
}
