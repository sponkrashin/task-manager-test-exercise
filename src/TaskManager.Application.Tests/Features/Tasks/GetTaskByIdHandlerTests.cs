namespace TaskManager.Application.Tests.Features.Tasks;

using FluentAssertions;

using Moq;

using TaskManager.Application.Exceptions;
using TaskManager.Application.Features.Tasks;
using TaskManager.Core.Entities;
using TaskManager.Core.Interfaces;

public class GetTaskByIdHandlerTests
{
    private readonly Mock<ITaskRepository> mockTaskRepository;
    private readonly GetTaskByIdHandler handler;

    public GetTaskByIdHandlerTests()
    {
        this.mockTaskRepository = new Mock<ITaskRepository>();
        this.handler = new GetTaskByIdHandler(this.mockTaskRepository.Object);
    }

    [Fact]
    public async Task GetTaskByIdHandler_WhenTaskExists_ShouldReturnReadModel()
    {
        this.mockTaskRepository.Setup(r => r.Exists(It.IsAny<Guid>(), It.IsAny<CancellationToken>())).ReturnsAsync(true);
        this.mockTaskRepository.Setup(r => r.GetById(It.IsAny<Guid>(), It.IsAny<CancellationToken>()))
            .ReturnsAsync(new TaskItem
            {
                Id = Guid.NewGuid(),
                Title = "Test",
                Author = "A",
                Assignee = "B",
                Status = TaskStatus.New,
                Priority = TaskPriority.Low,
            });

        var query = new GetTaskByIdQuery(Guid.NewGuid());
        var result = await this.handler.Handle(query, CancellationToken.None);
        result.Title.Should().Be("Test");
    }

    [Fact]
    public async Task GetTaskByIdHandler_WhenTaskDoesNotExist_ShouldThrowNotFoundException()
    {
        this.mockTaskRepository.Setup(r => r.Exists(It.IsAny<Guid>(), It.IsAny<CancellationToken>())).ReturnsAsync(false);
        var query = new GetTaskByIdQuery(Guid.NewGuid());
        await Assert.ThrowsAsync<NotFoundException>(() => this.handler.Handle(query, CancellationToken.None));
    }
}
