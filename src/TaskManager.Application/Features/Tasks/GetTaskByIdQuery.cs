namespace TaskManager.Application.Features.Tasks;

using MediatR;

using TaskManager.Application.Exceptions;
using TaskManager.Application.Mapping;
using TaskManager.Application.Models;
using TaskManager.Core.Interfaces;

public record GetTaskByIdQuery(Guid Id) : IRequest<TaskReadModel>;

internal class GetTaskByIdHandler(ITaskRepository repository) : IRequestHandler<GetTaskByIdQuery, TaskReadModel>
{
    public async Task<TaskReadModel> Handle(GetTaskByIdQuery request, CancellationToken cancellationToken)
    {
        var taskExists = await repository.Exists(request.Id, cancellationToken);
        if (!taskExists)
        {
            throw new NotFoundException($"Task with id {request.Id} is not found");
        }

        var task = await repository.GetById(request.Id, cancellationToken);
        return task.ToReadModel(true);
    }
}
