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

    public async Task<TaskRelationship?> AddRelationship(Guid taskId, Guid relatedToId, string relationship, CancellationToken cancellationToken = default)
    {
        var taskExists = await this.databaseContext.Tasks.AnyAsync(x => x.Id == taskId, cancellationToken);
        var relatedToExists = await this.databaseContext.Tasks.AnyAsync(x => x.Id == relatedToId, cancellationToken);
        if (!taskExists || !relatedToExists)
        {
            return null;
        }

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

    public async Task<bool> DeleteRelationship(Guid taskId, Guid relatedToId, CancellationToken cancellationToken = default)
    {
        var relationship = await this.databaseContext.TaskRelationships
            .FirstOrDefaultAsync(x => x.TaskId == taskId && x.RelatedToId == relatedToId, cancellationToken);
        if (relationship is null)
        {
            return false;
        }

        this.databaseContext.TaskRelationships.Remove(relationship);
        await this.databaseContext.SaveChangesAsync(cancellationToken);

        return true;
    }
}
