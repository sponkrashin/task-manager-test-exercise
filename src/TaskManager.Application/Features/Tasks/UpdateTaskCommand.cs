namespace TaskManager.Application.Features.Tasks;

using FluentValidation;

using MediatR;

using TaskManager.Application.Exceptions;
using TaskManager.Core.Entities;
using TaskManager.Core.Interfaces;

public record UpdateTaskCommand : IRequest
{
    public Guid Id { get; init; }
    public string Title { get; init; } = null!;
    public string Author { get; init; } = null!;
    public string Assignee { get; init; } = null!;
    public TaskStatus Status { get; init; }
    public TaskPriority Priority { get; init; }
}

public class UpdateTaskCommendValidator : AbstractValidator<UpdateTaskCommand>
{
    public UpdateTaskCommendValidator()
    {
        this.RuleFor(x => x.Id).NotEmpty();
        this.RuleFor(x => x.Title).NotEmpty().MaximumLength(250);
        this.RuleFor(x => x.Author).NotEmpty().MaximumLength(100);
        this.RuleFor(x => x.Assignee).NotEmpty().MaximumLength(100);
        this.RuleFor(x => x.Status).IsInEnum();
        this.RuleFor(x => x.Priority).IsInEnum();
    }
}

internal class UpdateTaskHandler(ITaskRepository repository) : IRequestHandler<UpdateTaskCommand>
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
