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

public class AddTaskRelationshipCommandHandler(ITaskRelationshipRepository taskRelationshipRepository, ITaskRepository taskRepository) : IRequestHandler<AddTaskRelationshipCommand, TaskRelationshipReadModel>
{
    public async Task<TaskRelationshipReadModel> Handle(AddTaskRelationshipCommand request, CancellationToken cancellationToken)
    {
        var taskExists = await taskRepository.Exists(request.TaskId, cancellationToken);
        var relatedToTaskExists = await taskRepository.Exists(request.RelatedToId, cancellationToken);
        if (!taskExists || !relatedToTaskExists)
        {
            throw new NotFoundException($"Task with id {request.TaskId} or task with id {request.RelatedToId} does not exist");
        }

        var relationshipExists = await taskRelationshipRepository.Exists(request.TaskId, request.RelatedToId, cancellationToken);
        if (relationshipExists)
        {
            throw new ValidationException($"Relationship between task with id {request.TaskId} and task with id {request.RelatedToId} already exists");
        }

        var result = await taskRelationshipRepository.Add(request.TaskId, request.RelatedToId, request.Relationship, cancellationToken);
        return result.ToReadModel();

    }
}
