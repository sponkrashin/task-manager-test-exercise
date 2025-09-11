namespace TaskManager.Application.Features.Tasks;

using FluentValidation;

using MediatR;

using TaskManager.Application.Exceptions;
using TaskManager.Core.Interfaces;

public record DeleteTaskCommand(Guid Id) : IRequest;

public class DeleteTaskCommendValidator : AbstractValidator<DeleteTaskCommand>
{
    public DeleteTaskCommendValidator()
    {
        this.RuleFor(x => x.Id).NotEmpty();
    }
}

internal class DeleteTaskHandler(ITaskRepository repository) : IRequestHandler<DeleteTaskCommand>
{
    public async Task Handle(DeleteTaskCommand request, CancellationToken cancellationToken)
    {
        var success = await repository.DeleteAsync(request.Id, cancellationToken);
        if (!success)
        {
            throw new NotFoundException($"Task with Id {request.Id} is not found");
        }
    }
}
