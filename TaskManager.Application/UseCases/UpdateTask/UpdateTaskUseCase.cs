using TaskManager.Communication.Requests.Tasks;
using TaskManager.Communication.Responses.Tasks;
using TaskManager.Domain.Repositories;
using TaskEntity = TaskManager.Domain.Entities.Task;

namespace TaskManager.Application.UseCases.UpdateTask;

public class UpdateTaskUseCase(ITaskRepository taskRepository)
{
    private readonly ITaskRepository _taskRepository = taskRepository;
    public ResponseUpdateTaskJson Execute(Guid id, RequestRegisterTaskJson request)
    {
        var newTask = new TaskEntity(
            id,
            request.Name,
            request.Description,
            request.Priority,
            request.DueDate,
            request.Status
        );

        _taskRepository.Update(newTask);

       return new ResponseUpdateTaskJson
       {
            Id = newTask.Id,
            Name = newTask.Name,
            Description = newTask.Description,
            Priority = newTask.Priority,
            DueDate = newTask.DueDate,
            Status = newTask.Status
       };
    }
}
