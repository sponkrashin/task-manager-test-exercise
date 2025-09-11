namespace TaskManager.Core.Interfaces;

using TaskManager.Core.Entities;

public interface ITaskRepository
{
    Task<IEnumerable<TaskItem>> GetAllMetadata(CancellationToken cancellationToken = default);
    Task<TaskItem> GetById(Guid id, CancellationToken cancellationToken = default);
    Task<TaskItem> Add(TaskItem task, CancellationToken cancellationToken = default);
    Task<TaskItem> Update(TaskItem task, CancellationToken cancellationToken = default);
    Task Delete(Guid id, CancellationToken cancellationToken = default);
    Task<bool> Exists(Guid id, CancellationToken cancellationToken = default);
}
