namespace TaskManager.Application.Tests.Features.Tasks;

using Moq;

using TaskManager.Application.Exceptions;
using TaskManager.Application.Features.Tasks;
using TaskManager.Core.Interfaces;

public class DeleteTaskHandlerTests
{
    private readonly Mock<ITaskRepository> mockTaskRepository;
    private readonly DeleteTaskHandler handler;

    public DeleteTaskHandlerTests()
    {
        this.mockTaskRepository = new Mock<ITaskRepository>();
        this.handler = new DeleteTaskHandler(this.mockTaskRepository.Object);
    }

    [Fact]
    public async Task DeleteTaskHandler_WhenTaskExists_ShouldCallDelete()
    {
        this.mockTaskRepository.Setup(r => r.Exists(It.IsAny<Guid>(), It.IsAny<CancellationToken>())).ReturnsAsync(true);
        this.mockTaskRepository.Setup(r => r.Delete(It.IsAny<Guid>(), It.IsAny<CancellationToken>())).Returns(Task.CompletedTask);

        var command = new DeleteTaskCommand(Guid.NewGuid());
        await this.handler.Handle(command, CancellationToken.None);

        this.mockTaskRepository.Verify(r => r.Delete(It.IsAny<Guid>(), It.IsAny<CancellationToken>()), Times.Once);
    }

    [Fact]
    public async Task DeleteTaskHandler_WhenTaskDoesNotExist_ShouldThrowNotFoundException()
    {
        this.mockTaskRepository.Setup(r => r.Exists(It.IsAny<Guid>(), It.IsAny<CancellationToken>())).ReturnsAsync(false);

        var command = new DeleteTaskCommand(Guid.NewGuid());
        await Assert.ThrowsAsync<NotFoundException>(() => this.handler.Handle(command, CancellationToken.None));
    }
}
