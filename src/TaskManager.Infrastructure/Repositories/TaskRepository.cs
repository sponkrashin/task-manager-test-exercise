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

    public async Task<TaskItem> GetById(Guid id, CancellationToken cancellationToken)
    {
        var entity = await this.databaseContext.Tasks
            .AsNoTracking()
            .Include(x => x.Parent)
            .Include(x => x.Subtasks)
            .Include(x => x.RelatedTasks!)
            .ThenInclude(x => x.RelatedTo)
            .FirstAsync(x => x.Id == id, cancellationToken);
        return entity.ToModel(true);
    }

    public async Task<TaskItem> Add(TaskItem task, CancellationToken cancellationToken)
    {
        var entity = task.ToEntity();
        entity.Id = Guid.Empty;

        await this.databaseContext.Tasks.AddAsync(entity, cancellationToken);
        await this.databaseContext.SaveChangesAsync(cancellationToken);

        return entity.ToModel();
    }

    public async Task<TaskItem> Update(TaskItem task, CancellationToken cancellationToken)
    {
        var existingTask = await this.databaseContext.Tasks
            .FirstAsync(x => x.Id == task.Id, cancellationToken);

        existingTask.Title = task.Title;
        existingTask.Author = task.Author;
        existingTask.Assignee = task.Assignee;
        existingTask.Status = task.Status;
        existingTask.Priority = task.Priority;
        existingTask.ParentId = task.Parent?.Id;

        await this.databaseContext.SaveChangesAsync(cancellationToken);

        return existingTask.ToModel();
    }

    public async Task Delete(Guid id, CancellationToken cancellationToken)
    {
        var task = await this.databaseContext.Tasks.FirstAsync(x => x.Id == id, cancellationToken);
        this.databaseContext.Tasks.Remove(task);
        await this.databaseContext.SaveChangesAsync(cancellationToken);
    }

    public Task<bool> Exists(Guid id, CancellationToken cancellationToken = default)
    {
        return this.databaseContext.Tasks.AnyAsync(x => x.Id == id, cancellationToken);
    }
}
