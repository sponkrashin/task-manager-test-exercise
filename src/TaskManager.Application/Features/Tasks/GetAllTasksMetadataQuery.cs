namespace TaskManager.Application.Features.Tasks;

using MediatR;

using TaskManager.Application.Mapping;
using TaskManager.Application.Models;
using TaskManager.Core.Interfaces;

public record GetAllTasksMetadataQuery : IRequest<IEnumerable<TaskReadModel>>;

internal class GetAllTasksMetadataHandler(ITaskRepository repository) : IRequestHandler<GetAllTasksMetadataQuery, IEnumerable<TaskReadModel>>
{
    public async Task<IEnumerable<TaskReadModel>> Handle(GetAllTasksMetadataQuery request, CancellationToken cancellationToken)
    {
        var tasks = await repository.GetAllMetadata(cancellationToken);

        return tasks
            .Select(x => x.ToReadModel())
            .ToList();
    }
}
