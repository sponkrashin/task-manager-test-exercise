namespace TaskManager.Infrastructure.Repositories;

using Microsoft.EntityFrameworkCore;

using TaskManager.Core.Entities;
using TaskManager.Core.Interfaces;
using TaskManager.Infrastructure.Data;
using TaskManager.Infrastructure.Mapping;

public class TaskRepository : ITaskRepository
{
    private readonly DatabaseContext databaseContext;

    public TaskRepository(DatabaseContext databaseContext)
    {
        this.databaseContext = databaseContext;
    }

    public async Task<IEnumerable<TaskItem>> GetAllMetadata(CancellationToken cancellationToken)
    {
        var entities = await this.databaseContext.Tasks
            .AsNoTracking()
            .ToArrayAsync(cancellationToken);
        return entities.Select(x => x.ToModel());
    }

    public async Task<TaskItem?> GetById(Guid id, CancellationToken cancellationToken)
    {
        var entity = await this.databaseContext.Tasks
            .AsNoTracking()
            .Include(x => x.Parent)
            .Include(x => x.Subtasks)
            .Include(x => x.RelatedTasks!)
            .ThenInclude(x => x.RelatedTo)
            .FirstOrDefaultAsync(x => x.Id == id, cancellationToken);
        return entity?.ToModel(true);
    }

    public async Task<TaskItem> Add(TaskItem task, CancellationToken cancellationToken)
    {
        var entity = task.ToEntity();
        entity.Id = Guid.Empty;

        await this.databaseContext.Tasks.AddAsync(entity, cancellationToken);
        await this.databaseContext.SaveChangesAsync(cancellationToken);

        return entity.ToModel();
    }

    public async Task<TaskItem?> Update(TaskItem task, CancellationToken cancellationToken)
    {
        var existingTask = await this.databaseContext.Tasks
            .FirstOrDefaultAsync(x => x.Id == task.Id, cancellationToken);
        if (existingTask is null)
        {
            return null;
        }

        existingTask.Title = task.Title;
        existingTask.Author = task.Author;
        existingTask.Assignee = task.Assignee;
        existingTask.Status = task.Status;
        existingTask.Priority = task.Priority;

        await this.databaseContext.SaveChangesAsync(cancellationToken);

        return existingTask.ToModel();
    }

    public async Task<bool> Delete(Guid id, CancellationToken cancellationToken)
    {
        var item = await this.databaseContext.Tasks.FirstOrDefaultAsync(x => x.Id == id, cancellationToken);
        if (item is null)
        {
            return false;
        }

        this.databaseContext.Tasks.Remove(item);
        await this.databaseContext.SaveChangesAsync(cancellationToken);

        return true;
    }

    public async Task<TaskRelationship?> AddRelationship(Guid taskId, Guid relatedToId, string relationship, CancellationToken cancellationToken = default)
    {
        var taskExists = await this.databaseContext.TaskRelationships.AnyAsync(x => x.TaskId == taskId, cancellationToken);
        var relatedToExists = await this.databaseContext.TaskRelationships.AnyAsync(x => x.RelatedToId == relatedToId, cancellationToken);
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

        return entity.ToModel();
    }
}
