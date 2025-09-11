namespace TaskManager.Application.Features.Tasks;

using FluentValidation;

using MediatR;

using TaskManager.Application.Exceptions;
using TaskManager.Core.Interfaces;

public record DeleteTaskRelationshipCommand : IRequest
{
    public Guid TaskId { get; set; }
    public Guid RelatedToId { get; set; }
}

public class DeleteTaskRelationshipCommandValidator : AbstractValidator<DeleteTaskRelationshipCommand>
{
    public DeleteTaskRelationshipCommandValidator()
    {
        this.RuleFor(x => x.TaskId).NotEmpty().NotEqual(Guid.Empty);
        this.RuleFor(x => x.RelatedToId).NotEmpty().NotEqual(Guid.Empty);
    }
}

internal class DeleteTaskRelationshipCommandHandler(ITaskRelationshipRepository repository) : IRequestHandler<DeleteTaskRelationshipCommand>
{
    public async Task Handle(DeleteTaskRelationshipCommand request, CancellationToken cancellationToken)
    {
        var relationshipExists = await repository.Exists(request.TaskId, request.RelatedToId, cancellationToken);
        if (!relationshipExists)
        {
            throw new NotFoundException($"Relationship between task with id {request.TaskId} and task with id {request.RelatedToId} is not found");
        }

        await repository.Delete(request.TaskId, request.RelatedToId, cancellationToken);
    }
}
