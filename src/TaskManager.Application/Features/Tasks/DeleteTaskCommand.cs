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
        var taskExists = await repository.Exists(request.Id, cancellationToken);
        if (!taskExists)
        {
            throw new NotFoundException($"Task with id {request.Id} is not found");
        }

        await repository.Delete(request.Id, cancellationToken);
    }
}
