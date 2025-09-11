namespace TaskManager.Application.Tests.Features.Tasks;

using Moq;

using TaskManager.Application.Exceptions;
using TaskManager.Application.Features.Tasks;
using TaskManager.Core.Interfaces;

public class DeleteTaskRelationshipCommandHandlerTests
{
    private readonly Mock<ITaskRelationshipRepository> mockTaskRelationshipRepository;
    private readonly DeleteTaskRelationshipCommandHandler handler;

    public DeleteTaskRelationshipCommandHandlerTests()
    {
        this.mockTaskRelationshipRepository = new Mock<ITaskRelationshipRepository>();
        this.handler = new DeleteTaskRelationshipCommandHandler(this.mockTaskRelationshipRepository.Object);
    }

    [Fact]
    public async Task DeleteTaskRelationshipCommandHandler_WhenRelationshipDoesNotExist_ShouldThrowNotFoundException()
    {
        this.mockTaskRelationshipRepository.Setup(r => r.Exists(It.IsAny<Guid>(), It.IsAny<Guid>(), It.IsAny<CancellationToken>())).ReturnsAsync(false);
        var command = new DeleteTaskRelationshipCommand { TaskId = Guid.NewGuid(), RelatedToId = Guid.NewGuid() };
        await Assert.ThrowsAsync<NotFoundException>(() => this.handler.Handle(command, CancellationToken.None));
    }

    [Fact]
    public async Task DeleteTaskRelationshipCommandHandler_WhenRelationshipExists_ShouldCallDelete()
    {
        this.mockTaskRelationshipRepository.Setup(r => r.Exists(It.IsAny<Guid>(), It.IsAny<Guid>(), It.IsAny<CancellationToken>())).ReturnsAsync(true);
        this.mockTaskRelationshipRepository.Setup(r => r.Delete(It.IsAny<Guid>(), It.IsAny<Guid>(), It.IsAny<CancellationToken>())).Returns(Task.CompletedTask);
        var command = new DeleteTaskRelationshipCommand { TaskId = Guid.NewGuid(), RelatedToId = Guid.NewGuid() };
        await this.handler.Handle(command, CancellationToken.None);
        this.mockTaskRelationshipRepository.Verify(r => r.Delete(It.IsAny<Guid>(), It.IsAny<Guid>(), It.IsAny<CancellationToken>()), Times.Once);
    }
}
