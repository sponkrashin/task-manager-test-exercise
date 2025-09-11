namespace TaskManager.Core.Interfaces;

using TaskManager.Core.Entities;

public interface ITaskRelationshipRepository
{
    Task<TaskRelationship?> AddRelationship(Guid taskId, Guid relatedToId, string relationship, CancellationToken cancellationToken = default);
    Task<bool> DeleteRelationship(Guid taskId, Guid relatedToId, CancellationToken cancellationToken = default);
}
