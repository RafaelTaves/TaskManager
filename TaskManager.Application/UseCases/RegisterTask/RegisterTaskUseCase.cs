using TaskManager.Communication.Requests.Tasks;
using TaskManager.Communication.Responses.Tasks;
using TaskManager.Domain.Repositories;
using TaskEntity = TaskManager.Domain.Entities.Task;

namespace TaskManager.Application.UseCases.RegisterTask;

public class RegisterTaskUseCase(ITaskRepository taskRepository)
{
    private readonly ITaskRepository _taskRepository = taskRepository;

    public ResponseRegisterTaskJson Execute(RequestRegisterTaskJson request)
    {
        var newTask = new TaskEntity(
            request.Name,
            request.Description,
            request.Priority,
            request.DueDate,
            request.Status
        );

        _taskRepository.Add(newTask);

        return new ResponseRegisterTaskJson
        {
            Id = newTask.Id,
            Name = newTask.Name,
            Description = newTask.Description
        };
    }
}
