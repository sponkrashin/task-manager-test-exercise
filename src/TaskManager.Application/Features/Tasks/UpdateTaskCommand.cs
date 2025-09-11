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
    public Guid? ParentId { get;  init; }
}

public class UpdateTaskCommendValidator : AbstractValidator<UpdateTaskCommand>
{
    public UpdateTaskCommendValidator()
    {
        this.RuleFor(x => x.Id).NotNull().NotEqual(Guid.Empty);
        this.RuleFor(x => x.Title).NotEmpty().MaximumLength(250);
        this.RuleFor(x => x.Author).NotEmpty().MaximumLength(100);
        this.RuleFor(x => x.Assignee).NotEmpty().MaximumLength(100);
        this.RuleFor(x => x.Status).IsInEnum();
        this.RuleFor(x => x.Priority).IsInEnum();
        this.RuleFor(x => x.ParentId).NotNull().NotEqual(Guid.Empty);
    }
}

internal class UpdateTaskHandler(ITaskRepository repository) : IRequestHandler<UpdateTaskCommand>
{
    public async Task Handle(UpdateTaskCommand request, CancellationToken cancellationToken)
    {
        var taskExists = await repository.Exists(request.Id, cancellationToken);
        if (!taskExists)
        {
            throw new NotFoundException($"Task with Id {request.Id} is not found");
        }

        var taskItem = new TaskItem
        {
            Id = request.Id,
            Title = request.Title,
            Author = request.Author,
            Assignee = request.Assignee,
            Status = request.Status,
            Priority = request.Priority,
        };

        if (request.ParentId is not null)
        {
            taskItem.Parent = new TaskItem
            {
                Id = request.ParentId!.Value,
                Title = string.Empty,
                Author = string.Empty,
                Assignee = string.Empty,
            };
        }

        await repository.Update(taskItem, cancellationToken);
    }
}
