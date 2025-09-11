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
        var task = await repository.GetById(request.Id, cancellationToken);

        return task is null
            ? throw new NotFoundException($"Task with Id {request.Id} is not found")
            : task.ToReadModel(true);

    }
}
