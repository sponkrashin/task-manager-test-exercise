namespace TaskManager.Core.Interfaces;

using TaskManager.Core.Entities;

public interface ITaskRelationshipRepository
{
    Task<TaskRelationship> Add(Guid taskId, Guid relatedToId, string relationship, CancellationToken cancellationToken = default);
    Task Delete(Guid taskId, Guid relatedToId, CancellationToken cancellationToken = default);
    Task<bool> Exists(Guid taskId, Guid relatedToId, CancellationToken cancellationToken = default);
}
