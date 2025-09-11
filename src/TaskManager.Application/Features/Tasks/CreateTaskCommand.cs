namespace TaskManager.Application.Features.Tasks;

using FluentValidation;

using MediatR;

using TaskManager.Application.Exceptions;
using TaskManager.Core.Entities;
using TaskManager.Core.Interfaces;

public record CreateTaskCommand : IRequest<Guid>
{
    public string Title { get; init; } = null!;
    public string Author { get; init; } = null!;
    public string Assignee { get; init; } = null!;
    public TaskStatus Status { get; init; }
    public TaskPriority Priority { get; init; }
    public Guid? ParentId { get; init; }
}

public class CreateTaskCommendValidator : AbstractValidator<CreateTaskCommand>
{
    public CreateTaskCommendValidator()
    {
        this.RuleFor(x => x.Title).NotEmpty().MaximumLength(250);
        this.RuleFor(x => x.Author).NotEmpty().MaximumLength(100);
        this.RuleFor(x => x.Assignee).NotEmpty().MaximumLength(100);
        this.RuleFor(x => x.Status).IsInEnum();
        this.RuleFor(x => x.Priority).IsInEnum();
        this.RuleFor(x => x.ParentId).NotNull().NotEqual(Guid.Empty);
    }
}

internal class CreateTaskHandler(ITaskRepository repository) : IRequestHandler<CreateTaskCommand, Guid>
{
    public async Task<Guid> Handle(CreateTaskCommand request, CancellationToken cancellationToken)
    {
        var parentTaskExists = request.ParentId is not null
            ? await repository.Exists(request.ParentId.Value, cancellationToken)
            : true;
        if (!parentTaskExists)
        {
            throw new NotFoundException($"Parent task with id {request.ParentId} is not found");
        }

        var task = new TaskItem
        {
            Title = request.Title,
            Author = request.Author,
            Assignee = request.Assignee,
            Status = request.Status,
            Priority = request.Priority,
            Parent = request.ParentId is not null
                ? new TaskItem
                {
                    Id = request.ParentId!.Value,
                    Title = string.Empty,
                    Author = string.Empty,
                    Assignee = string.Empty,
                }
                : null,
        };

        var createdEntity = await repository.Add(task, cancellationToken);
        return createdEntity.Id;
    }
}
