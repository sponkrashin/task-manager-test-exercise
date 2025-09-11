namespace TaskManager.Application.Features.Tasks;

using MediatR;

using TaskManager.Core.Exceptions;
using TaskManager.Core.Interfaces;

public record DeleteTaskCommand(Guid Id) : IRequest;

public class DeleteTaskHandler(ITaskRepository repository) : IRequestHandler<DeleteTaskCommand>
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
