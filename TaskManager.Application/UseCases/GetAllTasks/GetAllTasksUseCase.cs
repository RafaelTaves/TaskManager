using TaskManager.Communication.Responses.Tasks;
using TaskManager.Domain.Repositories;

namespace TaskManager.Application.UseCases.GetAllTasks;

public class GetAllTasksUseCase(ITaskRepository taskRepository)
{
    private readonly ITaskRepository _taskRepository = taskRepository;

    public List<ResponseTaskJson> Execute()
    {
        var tasks = _taskRepository.GetAll();

        return tasks.Select(task => new ResponseTaskJson
        {
            Id = task.Id,
            Name = task.Name,
            Description = task.Description,
            Priority = task.Priority,
            DueDate = task.DueDate,
            Status = task.Status
        }).ToList();
    }
}
