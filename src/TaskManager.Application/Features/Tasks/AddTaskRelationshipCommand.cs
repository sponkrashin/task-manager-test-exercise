namespace TaskManager.Application.Features.Tasks;

using FluentValidation;

using MediatR;

using TaskManager.Application.Exceptions;
using TaskManager.Application.Mapping;
using TaskManager.Application.Models;
using TaskManager.Core.Interfaces;

public record AddTaskRelationshipCommand : IRequest<TaskRelationshipReadModel>
{
    public Guid TaskId { get; set; }
    public Guid RelatedToId { get; set; }
    public string Relationship { get; set; } = null!;
}

public class AddTaskRelationshipCommandValidator : AbstractValidator<AddTaskRelationshipCommand>
{
    public AddTaskRelationshipCommandValidator()
    {
        this.RuleFor(x => x.TaskId).NotEmpty().NotEqual(Guid.Empty);
        this.RuleFor(x => x.RelatedToId).NotEmpty().NotEqual(Guid.Empty);
        this.RuleFor(x => x.Relationship).NotEmpty().MaximumLength(100);
    }
}

internal class AddTaskRelationshipCommandHandler(ITaskRelationshipRepository repository) : IRequestHandler<AddTaskRelationshipCommand, TaskRelationshipReadModel>
{
    public async Task<TaskRelationshipReadModel> Handle(AddTaskRelationshipCommand request, CancellationToken cancellationToken)
    {
        var result = await repository.AddRelationship(request.TaskId, request.RelatedToId, request.Relationship, cancellationToken);

        return result is null
            ? throw new NotFoundException($"Either Task with Id {request.TaskId} or Task with Id {request.RelatedToId} is not found")
            : result.ToReadModel();

    }
}
