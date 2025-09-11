namespace TaskManager.Infrastructure.Repositories;

using Microsoft.EntityFrameworkCore;

using TaskManager.Core.Entities;
using TaskManager.Core.Interfaces;
using TaskManager.Infrastructure.Data;
using TaskManager.Infrastructure.Mapping;

public class TaskRelationshipRepository : ITaskRelationshipRepository
{
    private readonly DatabaseContext databaseContext;

    public TaskRelationshipRepository(DatabaseContext databaseContext)
    {
        this.databaseContext = databaseContext;
    }

    public async Task<TaskRelationship> Add(Guid taskId, Guid relatedToId, string relationship, CancellationToken cancellationToken)
    {
        var entity = new Entities.TaskRelationship
        {
            TaskId = taskId,
            RelatedToId = relatedToId,
            Relationship = relationship,
        };

        await this.databaseContext.TaskRelationships.AddAsync(entity, cancellationToken);
        await this.databaseContext.SaveChangesAsync(cancellationToken);

        entity = await this.databaseContext.TaskRelationships
            .AsNoTracking()
            .Include(x => x.Task)
            .Include(x => x.RelatedTo)
            .FirstAsync(x => x.TaskId == taskId && x.RelatedToId == relatedToId, cancellationToken);
        return entity.ToModel();
    }

    public async Task Delete(Guid taskId, Guid relatedToId, CancellationToken cancellationToken = default)
    {
        var relationship = await this.databaseContext.TaskRelationships
            .FirstAsync(x => x.TaskId == taskId && x.RelatedToId == relatedToId, cancellationToken);

        this.databaseContext.TaskRelationships.Remove(relationship);
        await this.databaseContext.SaveChangesAsync(cancellationToken);
    }

    public Task<bool> Exists(Guid taskId, Guid relatedToId, CancellationToken cancellationToken = default)
    {
        return this.databaseContext.TaskRelationships
            .AnyAsync(x => x.TaskId == taskId && x.RelatedToId == relatedToId, cancellationToken);
    }
}
