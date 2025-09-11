namespace TaskManager.Infrastructure.Repositories;

using Microsoft.EntityFrameworkCore;

using TaskManager.Core.Entities;
using TaskManager.Core.Interfaces;
using TaskManager.Infrastructure.Data;

public class TaskRepository : ITaskRepository
{
    private readonly DatabaseContext databaseContext;

    public TaskRepository(DatabaseContext databaseContext)
    {
        this.databaseContext = databaseContext;
    }

    public async Task<List<TaskItem>> GetAllAsync(CancellationToken cancellationToken)
    {
        return await this.databaseContext.Tasks
            .AsNoTracking()
            .ToListAsync(cancellationToken);
    }

    public Task<TaskItem?> GetByIdAsync(Guid id, CancellationToken cancellationToken)
    {
        return this.databaseContext.Tasks
            .AsNoTracking()
            .FirstOrDefaultAsync(x => x.Id == id, cancellationToken);
    }

    public async Task<TaskItem> AddAsync(TaskItem task, CancellationToken cancellationToken)
    {
        await this.databaseContext.Tasks.AddAsync(task, cancellationToken);
        await this.databaseContext.SaveChangesAsync(cancellationToken);
        return task;
    }

    public async Task<TaskItem?> UpdateAsync(TaskItem task, CancellationToken cancellationToken)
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

        this.databaseContext.Tasks.Update(task);
        await this.databaseContext.SaveChangesAsync(cancellationToken);

        return existingTask;
    }

    public async Task<bool> DeleteAsync(Guid id, CancellationToken cancellationToken)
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
}
