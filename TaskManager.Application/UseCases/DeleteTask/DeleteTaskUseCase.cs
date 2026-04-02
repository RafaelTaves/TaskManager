using TaskManager.Domain.Repositories;

namespace TaskManager.Application.UseCases.DeleteTask;

public class DeleteTaskUseCase(ITaskRepository taskRepository)
{
    private readonly ITaskRepository _taskRepository = taskRepository;

    public void Execute(Guid id)
    {
        _taskRepository.DeleteById(id);
    }
}
