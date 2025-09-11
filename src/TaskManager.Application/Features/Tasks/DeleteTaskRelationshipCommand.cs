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
        var success = await repository.DeleteRelationship(request.TaskId, request.RelatedToId, cancellationToken);
        if (!success)
        {
            throw new NotFoundException($"Task relationship with TaskId {request.TaskId} and RelatedToId {request.RelatedToId} is not found");
        }
    }
}
