namespace TaskManager.Application.Tests.Features.Tasks;

using FluentAssertions;

using Moq;

using TaskManager.Application.Features.Tasks;
using TaskManager.Core.Entities;
using TaskManager.Core.Interfaces;

public class GetAllTasksMetadataHandlerTests
{
    private readonly Mock<ITaskRepository> mockTaskRepository;
    private readonly GetAllTasksMetadataHandler handler;

    public GetAllTasksMetadataHandlerTests()
    {
        this.mockTaskRepository = new Mock<ITaskRepository>();
        this.handler = new GetAllTasksMetadataHandler(this.mockTaskRepository.Object);
    }

    [Fact]
    public async Task GetAllTasksMetadataHandler_ShouldReturnAllMetadata()
    {
        this.mockTaskRepository.Setup(r => r.GetAllMetadata(It.IsAny<CancellationToken>()))
            .ReturnsAsync(new List<TaskItem>
            {
                new TaskItem
                {
                    Id = Guid.NewGuid(),
                    Title = "Test",
                    Author = "A",
                    Assignee = "B",
                    Status = TaskStatus.New,
                    Priority = TaskPriority.Low,
                }
            });

        var query = new GetAllTasksMetadataQuery();
        var result = await this.handler.Handle(query, CancellationToken.None);
        result.Should().NotBeNull();
        result.First().Title.Should().Be("Test");
    }
}
