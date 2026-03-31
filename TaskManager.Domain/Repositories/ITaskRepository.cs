using TaskEntity = TaskManager.Domain.Entities.Task;

namespace TaskManager.Domain.Repositories;

public interface ITaskRepository
{
    void Add(TaskEntity task);
    List<TaskEntity> GetAll();
    TaskEntity? GetById(Guid id);
    void Update(TaskEntity task);
    void DeleteById(Guid id);
}
