namespace TaskManager.Core.Interfaces;

using TaskManager.Core.Entities;

public interface ITaskRepository
{
    Task<IEnumerable<TaskItem>> GetAllMetadata(CancellationToken cancellationToken = default);
    Task<TaskItem?> GetById(Guid id, CancellationToken cancellationToken = default);
    Task<TaskItem> Add(TaskItem task, CancellationToken cancellationToken = default);
    Task<TaskItem?> Update(TaskItem task, CancellationToken cancellationToken = default);
    Task<bool> Delete(Guid id, CancellationToken cancellationToken = default);
    Task<TaskRelationship?> AddRelationship(Guid taskId, Guid relatedToId, string relationship, CancellationToken cancellationToken = default);
    Task<bool> DeleteRelationship(Guid taskId, Guid relatedToId, CancellationToken cancellationToken = default);
}
