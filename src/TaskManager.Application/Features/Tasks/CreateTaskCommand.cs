namespace TaskManager.Application.Features.Tasks;

using MediatR;

using TaskManager.Core.Entities;
using TaskManager.Core.Interfaces;

public record CreateTaskCommand : IRequest<Guid>
{
    public string Title { get; init; } = null!;
    public string Author { get; init; } = null!;
    public string Assignee { get; init; } = null!;
    public TaskStatus Status { get; init; }
    public TaskPriority Priority { get; init; }
}

public class CreateTaskHandler(ITaskRepository repository) : IRequestHandler<CreateTaskCommand, Guid>
{
    public async Task<Guid> Handle(CreateTaskCommand request, CancellationToken cancellationToken)
    {
        var task = new TaskItem
        {
            Title = request.Title,
            Author = request.Author,
            Assignee = request.Assignee,
            Status = request.Status,
            Priority = request.Priority,
        };

        await repository.AddAsync(task, cancellationToken);
        return task.Id;
    }
}
