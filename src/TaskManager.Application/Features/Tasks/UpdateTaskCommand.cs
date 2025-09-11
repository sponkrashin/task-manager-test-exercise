namespace TaskManager.Application.Features.Tasks;

using MediatR;

using TaskManager.Core.Entities;
using TaskManager.Core.Interfaces;
using TaskManager.Core.Exceptions;

public record UpdateTaskCommand : IRequest
{
    public Guid Id { get; init; }
    public string Title { get; init; } = null!;
    public string Author { get; init; } = null!;
    public string Assignee { get; init; } = null!;
    public TaskStatus Status { get; init; }
    public TaskPriority Priority { get; init; }
}

public class UpdateTaskHandler(ITaskRepository repository) : IRequestHandler<UpdateTaskCommand>
{
    public async Task Handle(UpdateTaskCommand request, CancellationToken cancellationToken)
    {
        var task = await repository.GetByIdAsync(request.Id, cancellationToken);
        if (task is null)
        {
            throw new NotFoundException($"Task with Id {request.Id} is not found");
        }

        task.Title = request.Title;
        task.Author = request.Author;
        task.Assignee = request.Assignee;
        task.Status = request.Status;
        task.Priority = request.Priority;
        await repository.UpdateAsync(task, cancellationToken);
    }
}
